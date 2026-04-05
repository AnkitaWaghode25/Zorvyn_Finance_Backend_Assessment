using AuthService.Data;
using AuthService.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Seeds;

public static class DataSeeder
{
    public static async Task SeedAsync(AuthDbContext db, ILogger logger)
    {
        if (await db.Users.AnyAsync()) return;

        var admin = new User
        {
            FullName = "System Admin",
            Email = "admin@finance.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@1234"),
            Role = "Admin",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await db.Users.AddAsync(admin);
        await db.SaveChangesAsync();

        logger.LogInformation("Default admin seeded. Email: admin@finance.com | Password: Admin@1234");
    }
}
