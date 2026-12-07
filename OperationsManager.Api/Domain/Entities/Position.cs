using OperationsManager.Api.Domain.Interfaces;

namespace OperationsManager.Api.Domain.Entities;

public class Position : IAuditableEntity
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }

    public int DepartmentId { get; set; }
    public Department Department { get; set; } 

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}