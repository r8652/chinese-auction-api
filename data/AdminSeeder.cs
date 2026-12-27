using exe1.models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace exe1.data
{
    // יוצר מנהל ראשון, רק אם הוגדרו AdminUser:UserName ו-AdminUser:Password ב-user-secrets
    public static class AdminSeeder
    {
        public static async Task CreateAdminIfConfigured(WebApplication app)
        {
            var userName = app.Configuration["AdminUser:UserName"];
            var password = app.Configuration["AdminUser:Password"];
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password)) return;

            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApiContext>();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

            if (await context.User.AnyAsync(u => u.userName == userName)) return;

            var admin = new User
            {
                name = userName,
                userName = userName,
                Email = app.Configuration["AdminUser:Email"] ?? "admin@example.com",
                Phone = string.Empty,
                Role = Roles.Admin
            };
            admin.PasswordHash = hasher.HashPassword(admin, password);

            context.User.Add(admin);
            await context.SaveChangesAsync();
        }
    }
}
