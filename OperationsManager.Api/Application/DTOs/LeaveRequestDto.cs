namespace OperationsManager.Api.Application.DTOs.LeaveRequest;

public class LeaveRequestDto
{
    public int Id { get; set; }
    public string RequestCode { get; set; }
    public int EmployeeId { get; set; }
    public int? ReviewerId { get; set; }
    public int LeaveType { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string? Reason { get; set; }
    public int Status { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}