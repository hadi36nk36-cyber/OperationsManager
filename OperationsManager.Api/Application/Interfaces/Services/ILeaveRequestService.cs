using OperationsManager.Api.Application.DTOs.LeaveRequest;

namespace OperationsManager.Api.Application.Interfaces.Services;

public interface ILeaveRequestService
{
    #region CRUD

    Task<List<LeaveRequestDto>> GetAllAsync();
    Task<LeaveRequestDto> GetByIdAsync(int id);
    Task CreateAsync(LeaveRequestDto dto, int currentUserId);

    #endregion

    #region Search

    Task<LeaveRequestDto?> SearchByRequestCodeAsync(string requestCode);
    Task<List<LeaveRequestDto>> SearchByEmployeeIdAsync(int employeeId);

    #endregion

    #region Filter

    Task<List<LeaveRequestDto>> FilterByStatusAsync(int status);
    Task<List<LeaveRequestDto>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate);
    Task<List<LeaveRequestDto>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate);

    #endregion

    #region Validation

    Task<bool> IsRequestCodeDuplicateAsync(string requestCode);

    #endregion

    #region Rules

    Task AcceptAsync(int id, int currentUserId);
    Task RejectAsync(int id, int currentUserId, string? rejectionReason);
    Task CancelAsync(int id, int currentUserId);

    #endregion
}