using OperationsManager.Api.Application.DTOs.Attendance;

namespace OperationsManager.Api.Application.Interfaces.Services;

public interface IAttendanceService
{
    #region CRUD

    Task<List<AttendanceDto>> GetAllAsync();
    Task<AttendanceDto> GetByIdAsync(int id);
    Task CreateAsync(AttendanceDto dto);
    Task UpdateAsync(AttendanceDto dto);
    Task DeleteAsync(int id);

    #endregion

    #region Search

    Task<List<AttendanceDto>> SearchByEmployeeIdAsync(int employeeId);

    #endregion

    #region Filter

    Task<List<AttendanceDto>> FilterByDateAsync(DateOnly date);
    Task<List<AttendanceDto>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate);
    Task<List<AttendanceDto>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate);

    #endregion

    #region Validation

    Task<bool> IsAttendanceDuplicateAsync(int employeeId, DateOnly date, int? excludedId = null);

    #endregion
}