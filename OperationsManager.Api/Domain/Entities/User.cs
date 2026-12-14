
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Interfaces;

namespace OperationsManager.Api.Domain.Entities;

public class User : IAuditableEntity
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public Role Role { get; set; } = Role.Employee;

    public bool IsActive { get; set; } = true;

    public string? RefreshToken { get; set; }

    public DateTime? RefreshTokenExpiryTime { get; set; }

    public DateTime? LastLoginAt { get; set; }

    public int EmployeeId { get; set; }

    public Employee Employee { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
