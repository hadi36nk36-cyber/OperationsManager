namespace OperationsManager.Api.Application.DTOs.Announcement;

public class AnnouncementDto
{
    public int Id { get; set; }
    public string AnnouncementCode {get;set;}
    public string Title { get; set; }
    public string Content { get; set; }
    public int PublishedById { get; set; }
    public int? TargetDepartmentId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}