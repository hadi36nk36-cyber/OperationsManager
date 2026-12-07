using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;

namespace OperationsManager.Api.Application.Interfaces.Repositoreis;

public interface ILeaveRequestRepository
{
    #region CRUD

    Task<List<LeaveRequest>> GetAllAsync();
    Task<LeaveRequest?> GetByIdAsync(int id);
    Task AddAsync(LeaveRequest leaveRequest);
    Task UpdateAsync(LeaveRequest leaveRequest);
    Task DeleteAsync(int id);

    #endregion

    #region Search

    Task<LeaveRequest?> SearchByRequestCodeAsync(string requestCode);
    Task<List<LeaveRequest>> SearchByEmployeeIdAsync(int employeeId);

    #endregion

    #region Filter

    Task<List<LeaveRequest>> FilterByStatusAsync(LeaveStatus status);
    Task<List<LeaveRequest>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate);
    Task<List<LeaveRequest>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate);

    #endregion

    #region Validation

    Task<bool> IsRequestCodeDuplicateAsync(string requestCode, int? excludedLeaveRequestId = null);
    Task<bool> IsEmployeeActiveAsync(int employeeId);
    Task<decimal?> GetEmployeeLeaveBalanceAsync(int employeeId);

    Task<bool> IsLeavePeriodOverlappingAsync(
    int employeeId,
    DateOnly startDate,
    DateOnly endDate,
    List<LeaveStatus> activeStatuses,
    int? excludedLeaveRequestId = null);
    #endregion
}