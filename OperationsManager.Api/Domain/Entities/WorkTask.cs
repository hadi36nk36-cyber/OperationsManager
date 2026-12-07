using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Interfaces;

namespace OperationsManager.Api.Domain.Entities;

public class WorkTask : IAuditableEntity
{
    public int Id { get; set; }
    public string TaskCode { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }

    public int? AssigneeId { get; set; }
    public Employee? Assignee { get; set; }

    public int CreatedById { get; set; }
    public Employee CreatedBy { get; set; }

    public TaskPriority Priority { get; set; }
    public TaskStatuss TaskStatus { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}