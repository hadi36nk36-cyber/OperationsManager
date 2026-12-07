using OperationsManager.Api.Domain.Interfaces;

namespace OperationsManager.Api.Domain.Entities;

public class Department : IAuditableEntity
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }

    public int? DepartmentManagerId { get; set; }
    public Employee? DepartmentManager { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}