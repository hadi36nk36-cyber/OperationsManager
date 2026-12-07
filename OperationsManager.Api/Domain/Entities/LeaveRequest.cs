using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Interfaces;
using OperationsManager.Api.Domain.ValueObjects;

namespace OperationsManager.Api.Domain.Entities;

public class LeaveRequest : IAuditableEntity
{
    public int Id { get; set; }
    public string RequestCode { get; set; }

    public int EmployeeId { get; set; }
    public Employee Employee { get; set; }

    public int? ReviewerId { get; set; }
    public Employee? Reviewer { get; set; }

    public LeaveType LeaveType { get; set; }
    public  DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public string? Reason { get; set; }
    public LeaveStatus LeaveStatus { get; set; }
    public string? RejectionReason { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}