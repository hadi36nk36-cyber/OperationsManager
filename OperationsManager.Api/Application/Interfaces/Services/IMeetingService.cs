using OperationsManager.Api.Application.DTOs.Meeting;

namespace OperationsManager.Api.Application.Interfaces.Services;

public interface IMeetingService
{
    #region CRUD

    Task<IEnumerable<MeetingDto>> GetAllAsync(bool isActive);
    Task<MeetingDto> GetByIdAsync(int id);
    Task CreateAsync(MeetingDto dto);
    Task UpdateAsync(MeetingDto dto);
    Task DeleteAsync(int id);
    Task ActivateAsync(int id);
    Task DeactivateAsync(int id);

    #endregion

    #region Search

    Task<IEnumerable<MeetingDto>> SearchByTitleAsync(string title);

    #endregion

    #region Filter

    Task<IEnumerable<MeetingDto>> FilterByScheduledAtAsync(DateTime scheduledAt);
    Task<IEnumerable<MeetingDto>> FilterByCreatedAtAsync(DateTime createdAt);
    Task<IEnumerable<MeetingDto>> FilterByUpdatedAtAsync(DateTime updatedAt);

    #endregion
}