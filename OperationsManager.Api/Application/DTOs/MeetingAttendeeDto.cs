namespace OperationsManager.Api.Application.DTOs.MeetingAttendee;

public class MeetingAttendeeDto
{
    public int Id { get; set; }
    public int MeetingId { get; set; }
    public int EmployeeId { get; set; }
    public bool IsMandatory { get; set; }
    public int AttendeeStatus { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}