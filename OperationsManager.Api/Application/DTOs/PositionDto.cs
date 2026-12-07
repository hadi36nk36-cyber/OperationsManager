namespace OperationsManager.Api.Application.DTOs.Position;

public class PositionDto
{
    public int Id { get; set; }
    public string Title { get; set; } 
    public string? Description { get; set; }
    public int DepartmentId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}