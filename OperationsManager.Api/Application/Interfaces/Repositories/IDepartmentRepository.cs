using OperationsManager.Api.Domain.Entities;

namespace OperationsManager.Api.Application.Interfaces.Repositoreis;

public interface IDepartmentRepository
{
    #region CRUD

    Task<List<Department>> GetAllAsync(bool isActive);
    Task<Department?> GetByIdAsync(int id);
    Task AddAsync(Department department);
    Task UpdateAsync(Department department);
    Task DeleteAsync(int id);

    #endregion

    #region Search

    Task<List<Department>> SearchByNameAsync(string name, bool isActive);

    #endregion

    #region Filter

    Task<List<Department>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);
    Task<List<Department>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);

    #endregion

    #region Validation

    Task<bool> IsNameDuplicateAsync(string name, int? excludedDepartmentId = null);
    Task<bool> IsDepartmentManagerValidAsync(int managerId);

    #endregion
}