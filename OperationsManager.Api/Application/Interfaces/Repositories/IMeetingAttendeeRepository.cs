using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;

namespace OperationsManager.Api.Application.Interfaces.Repositoreis;

public interface IMeetingAttendeeRepository
{
    #region CRUD

    Task<List<MeetingAttendee>> GetAllAsync();
    Task<MeetingAttendee?> GetByIdAsync(int id);
    Task AddAsync(MeetingAttendee attendee);
    Task UpdateAsync(MeetingAttendee attendee);
    Task DeleteAsync(MeetingAttendee attendee);

    #endregion

    #region Filter

    Task<List<MeetingAttendee>> GetByMeetingIdAsync(int meetingId);

    #endregion

    #region Validation

    Task<bool> IsEmployeeActiveAsync(int employeeId);
    Task<bool> IsMeetingActiveAsync(int meetingId);
    Task<bool> IsAttendeeDuplicateAsync(int meetingId, int employeeId);
    Task<bool> HasEmployeeAnotherMeetingTodayAsync(
        int employeeId,
        int meetingId,
        DateTime scheduledAt);
    Task<int?> GetEmployeeIdByUserIdAsync(int userId);
    #endregion
}