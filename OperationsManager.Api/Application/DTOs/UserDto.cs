
using OperationsManager.Api.Domain.Enums;

namespace OperationsManager.Api.Application.DTOs.User;

public class UserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public Role Role { get; set; }
    public int EmployeeId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
}
