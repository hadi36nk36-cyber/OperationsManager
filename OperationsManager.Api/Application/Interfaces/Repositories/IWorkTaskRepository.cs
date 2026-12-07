using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;

namespace OperationsManager.Api.Application.Interfaces.Repositoreis;

public interface IWorkTaskRepository
{
    #region CRUD
    Task<List<WorkTask>> GetAllAsync(bool isActive);
    Task<WorkTask?> GetByIdAsync(int id);
    Task AddAsync(WorkTask workTask);
    Task UpdateAsync(WorkTask workTask);
    Task DeleteAsync(int id);
    #endregion

    #region Search
    Task<WorkTask?> SearchByTaskCodeAsync(string taskCode, bool isActive);
    Task<List<WorkTask>> SearchByTitleAsync(string title, bool isActive);
    Task<List<WorkTask>> SearchByAssigneeIdAsync(int assigneeId, bool isActive);
    Task<List<WorkTask>> SearchByCreatedByIdAsync(int createdById, bool isActive);
    #endregion

    #region Filter
    Task<List<WorkTask>> FilterByPriorityAsync(TaskPriority priority, bool isActive);
    Task<List<WorkTask>> FilterByStatusAsync(TaskStatuss status, bool isActive);
    Task<List<WorkTask>> FilterByCompletedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);
    Task<List<WorkTask>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);
    Task<List<WorkTask>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);
    #endregion

    #region Validation
    Task<bool> IsTaskCodeDuplicateAsync(string taskCode, int? excludedWorkTaskId = null);
    Task<bool> IsAssigneeActiveAsync(int assigneeId);
    Task<bool> IsCreatedByActiveAsync(int createdById);
    Task<bool> IsProjectActiveAsync(int projectId);
    #endregion
}
