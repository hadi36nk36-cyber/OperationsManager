using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Interfaces;
using OperationsManager.Api.Domain.ValueObjects;

namespace OperationsManager.Api.Domain.Entities;

public class Employee : IAuditableEntity
{
    public int Id { get; set; }
    public string PersonnelCode { get; set;} 
    public NationalCode NationalCode { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }

    public DateOnly HireDate { get; set; }
    public EmploymentType EmploymentType { get; set; }
    public decimal LeaveBalance { get; set; }

    public int DepartmentId { get; set; }
    public Department Department { get; set; }

    public int PositionId { get; set; }
    public Position Position { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    public ICollection<MeetingAttendee> MeetingAttendees { get; set; } = new List<MeetingAttendee>();
}