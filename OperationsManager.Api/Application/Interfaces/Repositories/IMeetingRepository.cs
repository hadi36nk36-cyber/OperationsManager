using OperationsManager.Api.Domain.Entities;

namespace OperationsManager.Api.Application.Interfaces.Repositoreis;

public interface IMeetingRepository
{
    #region CRUD

    Task AddAsync(Meeting meeting);
    Task UpdateAsync(Meeting meeting);
    Task DeleteAsync(Meeting meeting);
    Task<Meeting?> GetByIdAsync(int id);
    Task<IEnumerable<Meeting>> GetAllAsync(bool isActive);

    #endregion

    #region Search

    Task<IEnumerable<Meeting>> SearchByTitleAsync(string title);

    #endregion

    #region Filter

    Task<IEnumerable<Meeting>> FilterByScheduledAtAsync(DateTime scheduledAt);
    Task<IEnumerable<Meeting>> FilterByCreatedAtAsync(DateTime createdAt);
    Task<IEnumerable<Meeting>> FilterByUpdatedAtAsync(DateTime updatedAt);

    #endregion

    #region Validation

    Task<bool> IsMeetingTimeDuplicateAsync(DateTime scheduledAt, int? excludedId = null);
    Task<bool> IsOrganizerActiveAsync(int organizerId);

    #endregion
}