using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Interfaces;

namespace OperationsManager.Api.Domain.Entities;

public class CompanyAsset : IAuditableEntity
{
    public int Id { get; set; }
    public string AssetCode { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }

    public int? AssignedToId { get; set; }
    public Employee? AssignedTo { get; set; }

    public CompanyAssetStatus CompanyAssetStatus { get; set; }
    public DateOnly? AssignedDate { get; set; }
    public DateOnly? ReturnedDate { get; set; }

    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}