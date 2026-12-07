using OperationsManager.Api.Application.DTOs.Project;
using OperationsManager.Api.Domain.Enums;

namespace OperationsManager.Api.Application.Interfaces.Services;

public interface IProjectService
{
    #region CRUD

    Task<List<ProjectDto>> GetAllAsync(bool isActive);
    Task<ProjectDto> GetByIdAsync(int id);
    Task<int> CreateAsync(ProjectDto dto);
    Task UpdateAsync(ProjectDto dto);
    Task DeleteAsync(int id);
    Task ActivateAsync(int id);
    Task DeactivateAsync(int id);

    #endregion

    #region Search

    Task<ProjectDto?> SearchByProjectCodeAsync(string projectCode, bool isActive);
    Task<List<ProjectDto>> SearchByNameAsync(string name, bool isActive);
    Task<List<ProjectDto>> SearchByProjectManagerIdAsync(int projectManagerId, bool isActive);

    #endregion

    #region Filter

    Task<List<ProjectDto>> FilterByStatusAsync(ProjectStatus status, bool isActive);
    Task<List<ProjectDto>> FilterByStartDateAsync(DateOnly fromDate, DateOnly toDate, bool isActive);
    Task<List<ProjectDto>> FilterByEndDateAsync(DateOnly fromDate, DateOnly toDate, bool isActive);
    Task<List<ProjectDto>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);
    Task<List<ProjectDto>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);

    #endregion
}