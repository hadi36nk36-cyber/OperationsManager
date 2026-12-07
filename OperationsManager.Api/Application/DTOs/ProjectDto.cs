namespace OperationsManager.Api.Application.DTOs.Project;

public class ProjectDto
{
    public int Id { get; set; }
    public string ProjectCode { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public int ProjectManagerId { get; set; }
    public int Status { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}