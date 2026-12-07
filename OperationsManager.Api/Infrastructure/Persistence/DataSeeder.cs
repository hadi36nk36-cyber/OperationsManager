using Microsoft.EntityFrameworkCore;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Infrastructure.Services;

namespace OperationsManager.Api.Persistence;

public static class DataSeeder
{
    public static async Task SeedAsync(
        AppDbContext context,
        PasswordHasher passwordHasher,
        IConfiguration configuration)
    {
        bool adminExists = await context.Users
            .AnyAsync(u => u.Role == "Admin");

        if (adminExists)
            return;

        var username = configuration["Admin:Username"];
        var password = configuration["Admin:Password"];

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Initial Admin credentials are not configured.");
        }

        var admin = new User
        {
            Username = username,
            PasswordHash = passwordHasher.Hash(password),
            Role = "Admin",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(admin);

        await context.SaveChangesAsync();
    }
}