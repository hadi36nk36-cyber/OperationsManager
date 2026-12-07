namespace OperationsManager.Api.Application.DTOs.Meeting;

public class MeetingDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }
    public int OrganizerId { get; set; }
    public DateTime ScheduledAt { get; set; }
    public string? Location { get; set; }
    public int MeetingStatus { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}