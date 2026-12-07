using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;

namespace OperationsManager.Api.Application.Interfaces.Repositoreis;

public interface IProjectRepository
{
    #region CRUD

    Task<List<Project>> GetAllAsync(bool isActive);
    Task<Project?> GetByIdAsync(int id);
    Task AddAsync(Project project);
    Task UpdateAsync(Project project);
    Task DeleteAsync(int id);

    #endregion

    #region Search

    Task<Project?> SearchByProjectCodeAsync(string projectCode, bool isActive);
    Task<List<Project>> SearchByNameAsync(string name, bool isActive);
    Task<List<Project>> SearchByProjectManagerIdAsync(int projectManagerId, bool isActive);

    #endregion

    #region Filter

    Task<List<Project>> FilterByStatusAsync(ProjectStatus status, bool isActive);
    Task<List<Project>> FilterByStartDateAsync(DateOnly fromDate, DateOnly toDate, bool isActive);
    Task<List<Project>> FilterByEndDateAsync(DateOnly fromDate, DateOnly toDate, bool isActive);
    Task<List<Project>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);
    Task<List<Project>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);

    #endregion

    #region Validation

    Task<bool> IsProjectCodeDuplicateAsync(string projectCode, int? excludedProjectId = null);
    Task<bool> IsProjectManagerActiveAsync(int projectManagerId);

    #endregion
}