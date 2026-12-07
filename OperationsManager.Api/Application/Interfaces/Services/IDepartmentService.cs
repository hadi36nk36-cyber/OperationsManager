using OperationsManager.Api.Application.DTOs.Department;

namespace OperationsManager.Api.Application.Interfaces.Services;

public interface IDepartmentService
{
    #region CRUD

    Task<List<DepartmentDto>> GetAllAsync(bool isActive);
    Task<DepartmentDto> GetByIdAsync(int id);
    Task<int> CreateAsync(DepartmentDto dto);
    Task UpdateAsync(DepartmentDto dto);
    Task DeleteAsync(int id);
    Task ActivateAsync(int id);
    Task DeactivateAsync(int id);

    #endregion

    #region Search

    Task<List<DepartmentDto>> SearchByNameAsync(string name, bool isActive);

    #endregion

    #region Filter

    Task<List<DepartmentDto>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);
    Task<List<DepartmentDto>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);

    #endregion
}