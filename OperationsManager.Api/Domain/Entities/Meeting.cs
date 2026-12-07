using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Interfaces;

namespace OperationsManager.Api.Domain.Entities;

public class Meeting : IAuditableEntity
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }

    public int OrganizerId { get; set; }
    public Employee Organizer { get; set; }

    public DateTime ScheduledAt { get; set; }
    public string? Location { get; set; }
    public MeetingStatus MeetingStatus { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<MeetingAttendee> Attendees { get; set; } = new List<MeetingAttendee>();
}