using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Interfaces;

namespace OperationsManager.Api.Domain.Entities;

public class MeetingAttendee : IAuditableEntity
{
    public int Id { get; set; }

    public int MeetingId { get; set; }
    public Meeting Meeting { get; set; }

    public int EmployeeId { get; set; }
    public Employee Employee { get; set; }

    public bool IsMandatory { get; set; } = true;
    public AttendeeStatus Status { get; set; } = AttendeeStatus.Invited;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}