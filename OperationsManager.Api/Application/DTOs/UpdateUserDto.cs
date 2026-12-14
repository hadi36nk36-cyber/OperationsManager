
using OperationsManager.Api.Domain.Enums;

namespace OperationsManager.Api.Application.DTOs.User;

public class UpdateUserDto
{
    public Role Role { get; set; }
    public bool IsActive { get; set; }
}
