
using ECommerce.Api.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(
        ECommerceDbContext context)
    {
        // Ensure database is created and migrations are applied.
        await context.Database.MigrateAsync();

        // Check whether Admin already exists.
        const string adminEmail = "admin@ecommerce.com";

        bool adminExists = await context.Users
            .AnyAsync(u => u.Email == adminEmail);

        if (adminExists)
        {
            return;
        }

        var admin = new User
        {
            FullName = "System Admin",
            Email = adminEmail,
            Role = "Admin",
            CreatedAt = DateTime.UtcNow
        };

        // Hash the password before saving it.
        var passwordHasher = new PasswordHasher<User>();

        admin.PasswordHash = passwordHasher.HashPassword(
            admin,
            "Admin@123"
        );

        context.Users.Add(admin);

        await context.SaveChangesAsync();
    }
}
