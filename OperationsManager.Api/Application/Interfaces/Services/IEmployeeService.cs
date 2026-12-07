using OperationsManager.Api.Application.DTOs.Employee;
using OperationsManager.Api.Domain.ValueObjects;

namespace OperationsManager.Api.Application.Interfaces.Services;

public interface IEmployeeService
{
    #region CRUD

    Task<List<EmployeeDto>> GetAllAsync(bool isActive);
    Task<EmployeeDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(EmployeeDto dto);
    Task UpdateAsync(EmployeeDto dto);
    Task DeleteAsync(int id);
    Task ActivateAsync(int id);
    Task DeactivateAsync(int id);

    #endregion

    #region Search

    Task<EmployeeDto?> SearchByPersonnelCodeAsync(string personnelCode, bool isActive);
    Task<EmployeeDto?> SearchByNationalCodeAsync(NationalCode nationalCode, bool isActive);
    Task<List<EmployeeDto>> SearchByLastNameAsync(string lastName, bool isActive);

    #endregion

    #region Filter

    Task<List<EmployeeDto>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);
    Task<List<EmployeeDto>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);

    #endregion
}