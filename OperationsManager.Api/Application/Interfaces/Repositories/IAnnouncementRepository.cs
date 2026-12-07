
using OperationsManager.Api.Domain.Entities;

namespace OperationsManager.Api.Application.Interfaces.Repositoreis;

public interface IAnnouncementRepository
{
    #region CRUD

    Task<IEnumerable<Announcement>> GetAllAsync(bool isActive);
    Task<Announcement?> GetByIdAsync(int id);
    Task AddAsync(Announcement announcement);
    Task UpdateAsync(Announcement announcement);
    Task DeleteAsync(Announcement announcement);

    #endregion

    #region Search

    Task<IEnumerable<Announcement>> SearchByAnnouncementCodeAsync(string announcementCode);
    Task<IEnumerable<Announcement>> SearchByTitleAsync(string title);

    #endregion

    #region Filter

    Task<IEnumerable<Announcement>> FilterByTargetDepartmentIdAsync(int? departmentId);
    Task<IEnumerable<Announcement>> FilterByDepartmentIdAsync(int departmentId);
    Task<IEnumerable<Announcement>> FilterByCreatedAtAsync(DateTime startDate, DateTime endDate);
    Task<IEnumerable<Announcement>> FilterByUpdatedAtAsync(DateTime startDate, DateTime endDate);

    #endregion

    #region Validation

    Task<bool> IsAnnouncementCodeDuplicateAsync(string announcementCode, int? excludedId = null);
    Task<bool> IsEmployeeActiveAsync(int employeeId);
    Task<bool> IsDepartmentActiveAsync(int departmentId);

    #endregion
}
