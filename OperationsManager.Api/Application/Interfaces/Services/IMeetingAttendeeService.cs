using OperationsManager.Api.Application.DTOs.MeetingAttendee;

namespace OperationsManager.Api.Application.Interfaces.Services;

public interface IMeetingAttendeeService
{
    #region CRUD

    Task<List<MeetingAttendeeDto>> GetAllAsync();
    Task<MeetingAttendeeDto> GetByIdAsync(int id);
    Task CreateAsync(MeetingAttendeeDto dto);
    Task DeleteAsync(int id);

    #endregion

    #region Filter

    Task<List<MeetingAttendeeDto>> GetByMeetingIdAsync(int meetingId);

    #endregion

    #region Rules

    Task AcceptAsync(int id, int currentUserId);
    Task DeclineAsync(int id, int currentUserId);

    #endregion
}