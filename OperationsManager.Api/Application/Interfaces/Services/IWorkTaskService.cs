using OperationsManager.Api.Application.DTOs.WorkTask;
using OperationsManager.Api.Domain.Enums;

namespace OperationsManager.Api.Application.Interfaces.Services;

public interface IWorkTaskService
{
    #region CRUD
    Task<List<WorkTaskDto>> GetAllAsync(bool isActive);
    Task<int> CreateAsync(WorkTaskDto dto);
    Task UpdateAsync(WorkTaskDto dto, int currentUserId);
    Task DeleteAsync(int id);
    Task ActivateAsync(int id);
    Task DeactivateAsync(int id);
    #endregion

    #region Search
    Task<WorkTaskDto?> SearchByTaskCodeAsync(string taskCode, bool isActive);
    Task<List<WorkTaskDto>> SearchByTitleAsync(string title, bool isActive);
    Task<List<WorkTaskDto>> SearchByAssigneeIdAsync(int assigneeId, bool isActive);
    Task<List<WorkTaskDto>> SearchByCreatedByIdAsync(int createdById, bool isActive);
    #endregion

    #region Filter
    Task<List<WorkTaskDto>> FilterByPriorityAsync(TaskPriority priority, bool isActive);
    Task<List<WorkTaskDto>> FilterByStatusAsync(TaskStatuss status, bool isActive);
    Task<List<WorkTaskDto>> FilterByCompletedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);
    Task<List<WorkTaskDto>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);
    Task<List<WorkTaskDto>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);
    #endregion
}