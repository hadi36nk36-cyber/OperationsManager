using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Interfaces;

namespace OperationsManager.Api.Domain.Entities;

public class Attendance : IAuditableEntity
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }
    public Employee Employee { get; set; }

    public DateOnly Date { get; set; }
    public TimeOnly? CheckInTime { get; set; }
    public TimeOnly? CheckOutTime { get; set; }
    public AttendanceStatus AttendanceStatus { get; set; }
    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}