using OperationsManager.Api.Domain.Interfaces;

namespace OperationsManager.Api.Domain.Entities;

public class Announcement : IAuditableEntity
{
    public int Id { get; set; }
    public string AnnouncementCode { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }

    public int PublishedById { get; set; }
    public Employee PublishedBy { get; set; } 

    public int? TargetDepartmentId { get; set; }
    public Department? TargetDepartment { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}