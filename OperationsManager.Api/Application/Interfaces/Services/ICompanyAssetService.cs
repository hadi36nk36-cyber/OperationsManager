using OperationsManager.Api.Application.DTOs.CompanyAsset;
using OperationsManager.Api.Domain.Enums;

namespace OperationsManager.Api.Application.Interfaces.Services;

public interface ICompanyAssetService
{
    #region CRUD
    Task<List<CompanyAssetDto>> GetAllAsync(bool isActive);
    Task<CompanyAssetDto> GetByIdAsync(int id);
    Task CreateAsync(CompanyAssetDto dto);
    Task UpdateAsync(CompanyAssetDto dto);
    Task DeleteAsync(int id);
    Task ActivateAsync(int id);
    Task DeactivateAsync(int id);
    #endregion

    #region Search
    Task<List<CompanyAssetDto>> SearchByAssetCodeAsync(string assetCode);
    Task<List<CompanyAssetDto>> SearchByNameAsync(string name);
    Task<List<CompanyAssetDto>> SearchByAssignedToIdAsync(int employeeId);
    #endregion

    #region Filter
    Task<List<CompanyAssetDto>> FilterByStatusAsync(CompanyAssetStatus status);
    Task<List<CompanyAssetDto>> FilterByAssignedDateAsync(DateOnly date);
    Task<List<CompanyAssetDto>> FilterByReturnedDateAsync(DateOnly date);
    Task<List<CompanyAssetDto>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate);
    Task<List<CompanyAssetDto>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate);
    #endregion

    #region Validation
    Task<bool> IsAssetCodeDuplicateAsync(string assetCode);
    #endregion

    #region Rules
    Task AssignAsync(int assetId, int employeeId);
    Task ReturnAsync(int assetId, CompanyAssetStatus returnStatus);
    #endregion
}