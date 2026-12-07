namespace OperationsManager.Api.Application.DTOs.WorkTask;

public class WorkTaskDto
{
    public int Id { get; set; }
    public string TaskCode { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }
    public int? ProjectId { get; set; }
    public int? AssigneeId { get; set; }
    public int CreatedById { get; set; }
    public int Priority { get; set; }
    public int Status { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}