using exe1.models;
using System.ComponentModel.DataAnnotations;

namespace exe1.Dto
{
    public class UserResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        public static UserResponseDto From(User user) => new UserResponseDto
        {
            Id = user.Id,
            Name = user.name ?? string.Empty,
            UserName = user.userName ?? string.Empty,
            Email = user.Email,
            Phone = user.Phone
        };
    }

    public class RegisterDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string userName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; } = string.Empty;

        [Phone]
        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        // אין כאן Role בכוונה: משתמש לא בוחר לעצמו תפקיד
    }

    public class LoginRequestDto
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string TokenType { get; set; } = "Bearer";
        public int ExpiresIn { get; set; }

        public string Role { get; set; } = string.Empty;
        public UserResponseDto User { get; set; } = null!;
    }

}