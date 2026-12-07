using OperationsManager.Api.Domain.Entities;

namespace OperationsManager.Api.Application.Interfaces.Repositoreis;

public interface IAttendanceRepository
{
    #region CRUD

    Task<List<Attendance>> GetAllAsync();
    Task<Attendance?> GetByIdAsync(int id);
    Task AddAsync(Attendance attendance);
    Task UpdateAsync(Attendance attendance);
    Task DeleteAsync(int id);

    #endregion

    #region Search

    Task<List<Attendance>> SearchByEmployeeIdAsync(int employeeId);

    #endregion

    #region Filter

    Task<List<Attendance>> FilterByDateAsync(DateOnly date);
    Task<List<Attendance>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate);
    Task<List<Attendance>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate);

    #endregion

    #region Validation

    Task<bool> IsEmployeeActiveAsync(int employeeId);
    Task<bool> IsAttendanceDuplicateAsync(int employeeId, DateOnly date, int? excludedId = null);
    Task<bool> HasApprovedLeaveAsync(int employeeId, DateOnly date);
    #endregion
}