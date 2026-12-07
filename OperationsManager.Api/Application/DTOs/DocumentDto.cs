namespace OperationsManager.Api.Application.DTOs.Document;

public class DocumentDto
{
    public int Id { get; set; }
    public string DocumentCode { get; set; }
    public string Title { get; set; } 
    public string? Description { get; set; }
    public string FilePath { get; set; } 
    public long FileSize { get; set; }
    public string FileType { get; set; }
    public int UploadedById { get; set; }
    public int? DepartmentId { get; set; }
    public int AccessLevel { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}