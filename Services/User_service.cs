using exe1.Dto;
using exe1.Interfaces;
using exe1.models;
using exe1.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;

namespace exe1.Services
{
    public class User_service : IUserService
    {
        private readonly IUserRepository repository;
        private readonly ITokenService tokenService;
        private readonly IConfiguration _configuration;
        private readonly IPasswordHasher<User> passwordHasher;

        public User_service(IUserRepository repository, ITokenService tokenService, IConfiguration configuration, IPasswordHasher<User> passwordHasher)
        {
            this.repository = repository;
            this.tokenService = tokenService;
            this._configuration = configuration;
            this.passwordHasher = passwordHasher;
        }

        // --- Register ---
        public async Task<UserResponseDto?> Register(RegisterDto registerDto)
        {
            if (await repository.GetByUserNameAsync(registerDto.userName) != null)
            {
                return null;
            }

            var user = new User();
            user.name = registerDto.Name;
            user.userName = registerDto.userName;
            user.Phone = registerDto.Phone;
            user.Email = registerDto.Email;
            user.PasswordHash = passwordHasher.HashPassword(user, registerDto.Password);

            // הרשמה רגילה יוצרת תמיד משתמש רגיל
            user.Role = Roles.User;

            await repository.CreatUser(user);

            return UserResponseDto.From(user);
        }

        // --- Authenticate (Login) - מעודכן ללא Throw ---
        public async Task<LoginResponseDto?> AuthenticateAsync(string UserName, string password)
        {
            var user = await repository.GetByUserNameAsync(UserName);

            // אם המשתמש לא נמצא, מחזירים null במקום לזרוק שגיאה
            if (user == null)
            {
                return null;
            }

            // אם הסיסמה לא תואמת, מחזירים null
            var check = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if (check == PasswordVerificationResult.Failed)
            {
                return null;
            }

            // יצירת טוקן
            var token = tokenService.GenerateToken(user);

            var expiryMinutesString = _configuration["JwtSettings:ExpiryMinutes"];
            if (!int.TryParse(expiryMinutesString, out int expiryMinutes))
            {
                expiryMinutes = 60;
            }

            var userResponseDto = UserResponseDto.From(user);

            return new LoginResponseDto
            {
                Token = token,
                TokenType = "Bearer",
                ExpiresIn = expiryMinutes * 60,
                User = userResponseDto,
                Role = user.Role ?? Roles.User
            };
        }
    }
}
