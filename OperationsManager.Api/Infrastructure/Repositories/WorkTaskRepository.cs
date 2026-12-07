using Microsoft.EntityFrameworkCore;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Persistence;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Api.Infrastructure.Repositories;

public class WorkTaskRepository : IWorkTaskRepository
{
    private readonly AppDbContext _context;

    public WorkTaskRepository(AppDbContext context)
    {
        _context = context;
    }

    #region CRUD
    public async Task<List<WorkTask>> GetAllAsync(bool isActive)
    {
        return await _context.WorkTasks.Where(t => t.IsActive == isActive).ToListAsync();
    }

    public async Task<WorkTask?> GetByIdAsync(int id)
    {
        return await _context.WorkTasks.FindAsync(id);
    }

    public async Task AddAsync(WorkTask workTask)
    {
        try
        {
            await _context.WorkTasks.AddAsync(workTask);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ثبت وظیفه.", ex);
        }
    }

    public async Task UpdateAsync(WorkTask workTask)
    {
        var existing = await _context.WorkTasks.FindAsync(workTask.Id);

        _context.Entry(existing).CurrentValues.SetValues(workTask);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ویرایش وظیفه.", ex);
        }
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _context.WorkTasks.FindAsync(id);

        if (existing == null)
            throw new NotFoundException("وظیفه مورد نظر یافت نشد.");

        _context.WorkTasks.Remove(existing);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در حذف وظیفه.", ex);
        }
    }
    #endregion

    #region Search
    public async Task<WorkTask?> SearchByTaskCodeAsync(string taskCode, bool isActive)
    {
        return await _context.WorkTasks.FirstOrDefaultAsync(t => t.TaskCode == taskCode && t.IsActive == isActive);
    }

    public async Task<List<WorkTask>> SearchByTitleAsync(string title, bool isActive)
    {
        return await _context.WorkTasks.Where(t => t.Title.Contains(title) && t.IsActive == isActive).ToListAsync();
    }

    public async Task<List<WorkTask>> SearchByAssigneeIdAsync(int assigneeId, bool isActive)
    {
        return await _context.WorkTasks.Where(t => t.AssigneeId == assigneeId && t.IsActive == isActive).ToListAsync();
    }

    public async Task<List<WorkTask>> SearchByCreatedByIdAsync(int createdById, bool isActive)
    {
        return await _context.WorkTasks.Where(t => t.CreatedById == createdById && t.IsActive == isActive).ToListAsync();
    }
    #endregion

    #region Filter
    public async Task<List<WorkTask>> FilterByPriorityAsync(TaskPriority priority, bool isActive)
    {
        return await _context.WorkTasks.Where(t => t.Priority == priority && t.IsActive == isActive).ToListAsync();
    }

    public async Task<List<WorkTask>> FilterByStatusAsync(TaskStatuss status, bool isActive)
    {
        return await _context.WorkTasks.Where(t => t.TaskStatus == status && t.IsActive == isActive).ToListAsync();
    }

    public async Task<List<WorkTask>> FilterByCompletedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        return await _context.WorkTasks.Where(t => t.CompletedAt >= fromDate && t.CompletedAt <= toDate && t.IsActive == isActive).ToListAsync();
    }

    public async Task<List<WorkTask>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        return await _context.WorkTasks.Where(t => t.CreatedAt >= fromDate && t.CreatedAt <= toDate && t.IsActive == isActive).ToListAsync();
    }

    public async Task<List<WorkTask>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        return await _context.WorkTasks.Where(t => t.UpdatedAt >= fromDate && t.UpdatedAt <= toDate && t.IsActive == isActive).ToListAsync();
    }
    #endregion

    #region Validation
    public async Task<bool> IsTaskCodeDuplicateAsync(string taskCode, int? excludedWorkTaskId = null)
    {
        return await _context.WorkTasks.AnyAsync(t => t.TaskCode == taskCode && (!excludedWorkTaskId.HasValue || t.Id != excludedWorkTaskId.Value));
    }

    public async Task<bool> IsAssigneeActiveAsync(int assigneeId)
    {
        return await _context.Employees.AnyAsync(e => e.Id == assigneeId && e.IsActive);
    }

    public async Task<bool> IsCreatedByActiveAsync(int createdById)
    {
        return await _context.Employees.AnyAsync(e => e.Id == createdById && e.IsActive);
    }

    public async Task<bool> IsProjectActiveAsync(int projectId)
    {
        return await _context.Projects.AnyAsync(p => p.Id == projectId && p.IsActive);
    }
    #endregion
}