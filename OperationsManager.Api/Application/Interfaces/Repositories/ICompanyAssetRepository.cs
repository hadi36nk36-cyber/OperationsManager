using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;

namespace OperationsManager.Api.Application.Interfaces.Repositoreis;

public interface ICompanyAssetRepository
{
    #region CRUD
    Task<List<CompanyAsset>> GetAllAsync(bool isActive);
    Task<CompanyAsset?> GetByIdAsync(int id);
    Task AddAsync(CompanyAsset asset);
    Task UpdateAsync(CompanyAsset asset);
    Task DeleteAsync(int id);
    #endregion

    #region Search
    Task<List<CompanyAsset>> SearchByAssetCodeAsync(string assetCode);
    Task<List<CompanyAsset>> SearchByNameAsync(string name);
    Task<List<CompanyAsset>> SearchByAssignedToIdAsync(int employeeId);
    #endregion

    #region Filter
    Task<List<CompanyAsset>> FilterByStatusAsync(CompanyAssetStatus status);
    Task<List<CompanyAsset>> FilterByAssignedDateAsync(DateOnly date);
    Task<List<CompanyAsset>> FilterByReturnedDateAsync(DateOnly date);
    Task<List<CompanyAsset>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate);
    Task<List<CompanyAsset>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate);
    #endregion

    #region Validation
    Task<bool> IsAssetCodeDuplicateAsync(string assetCode, int? excludedId = null);
    Task<bool> IsEmployeeActiveAsync(int employeeId);
    #endregion
}