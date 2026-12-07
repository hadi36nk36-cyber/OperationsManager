
using OperationsManager.Api.Application.DTOs.Announcement;

namespace OperationsManager.Api.Application.Interfaces.Services;

public interface IAnnouncementService
{
    #region CRUD

    Task<IEnumerable<AnnouncementDto>> GetAllAsync(bool isActive);
    Task<AnnouncementDto> GetByIdAsync(int id);
    Task CreateAsync(AnnouncementDto dto);
    Task UpdateAsync(AnnouncementDto dto);
    Task DeleteAsync(int id);
    Task ActivateAsync(int id);
    Task DeactivateAsync(int id);

    #endregion

    #region Search

    Task<IEnumerable<AnnouncementDto>> SearchByAnnouncementCodeAsync(string announcementCode);
    Task<IEnumerable<AnnouncementDto>> SearchByTitleAsync(string title);

    #endregion

    #region Filter

    Task<IEnumerable<AnnouncementDto>> FilterByTargetDepartmentIdAsync(int? departmentId);
    Task<IEnumerable<AnnouncementDto>> FilterByDepartmentIdAsync(int departmentId);
    Task<IEnumerable<AnnouncementDto>> FilterByCreatedAtAsync(DateTime startDate, DateTime endDate);
    Task<IEnumerable<AnnouncementDto>> FilterByUpdatedAtAsync(DateTime startDate, DateTime endDate);

    #endregion
}
