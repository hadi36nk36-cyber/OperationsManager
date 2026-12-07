using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.ValueObjects;

namespace OperationsManager.Api.Application.Interfaces.Repositoreis;

public interface IEmployeeRepository
{
    #region CRUD

    Task<List<Employee>> GetAllAsync(bool isActive);
    Task<Employee?> GetByIdAsync(int id);
    Task AddAsync(Employee employee);
    Task UpdateAsync(Employee employee);
    Task DeleteAsync(int id);

    #endregion

    #region Search

    Task<Employee?> SearchByPersonnelCodeAsync(string personnelCode, bool isActive);
    Task<Employee?> SearchByNationalCodeAsync(NationalCode nationalCode, bool isActive);
    Task<List<Employee>> SearchByLastNameAsync(string lastName, bool isActive);

    #endregion

    #region Filter

    Task<List<Employee>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);
    Task<List<Employee>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);

    #endregion

    #region Validation

    Task<bool> IsPersonnelCodeDuplicateAsync(string personnelCode, int? excludedEmployeeId = null);
    Task<bool> IsNationalCodeDuplicateAsync(NationalCode nationalCode, int? excludedEmployeeId = null);
    Task<bool> IsDepartmentActiveAsync(int departmentId);
    Task<bool> IsPositionActiveAsync(int positionId);
    Task<bool> HasUserAccountAsync(int employeeId);
    #endregion
}