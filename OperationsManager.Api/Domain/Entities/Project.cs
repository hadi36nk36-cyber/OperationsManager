using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Interfaces;

namespace OperationsManager.Api.Domain.Entities;

public class Project : IAuditableEntity
{
    public int Id { get; set; }
    public string ProjectCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public int ProjectManagerId { get; set; }
    public Employee ProjectManager { get; set; } = null!;

    public ProjectStatus ProjectStatus { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<WorkTask> Tasks { get; set; } = new List<WorkTask>();
}