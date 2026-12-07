using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Interfaces;

namespace OperationsManager.Api.Domain.Entities;

public class Document : IAuditableEntity
{
    public int Id { get; set; }
    public string DocumentCode { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }

    public string FilePath { get; set; }
    public long FileSize { get; set; }
    public string FileType { get; set; }

    public int UploadedById { get; set; }
    public Employee UploadedBy { get; set; }

    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }

    public AccessLevel AccessLevel { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}