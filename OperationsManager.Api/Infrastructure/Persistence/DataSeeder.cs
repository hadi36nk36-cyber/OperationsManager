using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.ValueObjects;

namespace OperationsManager.Api.Persistence;

public static class DataSeeder
{
    public static async Task SeedAsync(
        AppDbContext context,
        IPasswordHasher passwordHasher,
        IConfiguration configuration)
    {
        bool adminExists = await context.Users
            .AnyAsync(u => u.Role == Role.Admin);

        if (adminExists)
            return;

        await using var transaction =
            await context.Database.BeginTransactionAsync();

        try
        {
            #region Department

            var department = new Department
            {
                Name = "System",
                Description = "System Administration",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await context.Departments.AddAsync(department);
            await context.SaveChangesAsync();

            #endregion

            #region Position

            var position = new Position
            {
                Title = "System Administrator",
                Description = "System Administration",
                DepartmentId = department.Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await context.Positions.AddAsync(position);
            await context.SaveChangesAsync();

            #endregion

            #region Employee

            var employee = new Employee
            {
                PersonnelCode = "SYS-001",
                NationalCode = new NationalCode("1234567891"),
                FirstName = "System",
                LastName = "Admin",
                PhoneNumber = "09120000000",
                HireDate = DateOnly.FromDateTime(DateTime.UtcNow),
                EmploymentType = EmploymentType.FullTime,
                LeaveBalance = 0,

                DepartmentId = department.Id,
                PositionId = position.Id,

                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await context.Employees.AddAsync(employee);
            await context.SaveChangesAsync();

            #endregion

            #region Admin User

            var admin = new User
            {
                Username = employee.NationalCode.Value,

                PasswordHash = passwordHasher.Hash(
                    configuration["Admin:Password"]
                    ?? throw new InvalidOperationException(
                        "Admin password is not configured.")),

                Role = Role.Admin,
                IsActive = true,
                EmployeeId = employee.Id,
                CreatedAt = DateTime.UtcNow
            };

            await context.Users.AddAsync(admin);
            await context.SaveChangesAsync();

            #endregion

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}