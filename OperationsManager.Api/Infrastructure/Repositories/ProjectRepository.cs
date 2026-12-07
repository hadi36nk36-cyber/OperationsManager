using Microsoft.EntityFrameworkCore;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Persistence;

namespace OperationsManager.Api.Persistence.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly AppDbContext _context;

    public ProjectRepository(AppDbContext context)
    {
        _context = context;
    }

    #region CRUD

    public async Task<List<Project>> GetAllAsync(bool isActive)
    {
        return await _context.Projects.AsNoTracking().Where(p => p.IsActive == isActive).ToListAsync();
    }

    public async Task<Project?> GetByIdAsync(int id)
    {
        return await _context.Projects.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AddAsync(Project project)
    {
        try
        {
            await _context.Projects.AddAsync(project);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ثبت پروژه.", ex);
        }
    }

    public async Task UpdateAsync(Project project)
    {
        try
        {
            var existing = await _context.Projects.FirstOrDefaultAsync(p => p.Id == project.Id);

            if (existing == null)
                return;

            _context.Entry(existing).CurrentValues.SetValues(project);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ویرایش اطلاعات پروژه.", ex);
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == id);

            if (project == null)
                return;

            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در حذف پروژه.", ex);
        }
    }

    #endregion

    #region Search

    public async Task<Project?> SearchByProjectCodeAsync(string projectCode, bool isActive)
    {
        return await _context.Projects.AsNoTracking().FirstOrDefaultAsync(p => p.ProjectCode == projectCode && p.IsActive == isActive);
    }

    public async Task<List<Project>> SearchByNameAsync(string name, bool isActive)
    {
        return await _context.Projects.AsNoTracking().Where(p => p.Name.Contains(name) && p.IsActive == isActive).ToListAsync();
    }

    public async Task<List<Project>> SearchByProjectManagerIdAsync(int projectManagerId, bool isActive)
    {
        return await _context.Projects.AsNoTracking().Where(p => p.ProjectManagerId == projectManagerId && p.IsActive == isActive).ToListAsync();
    }

    #endregion

    #region Filter

    public async Task<List<Project>> FilterByStatusAsync(ProjectStatus status, bool isActive)
    {
        return await _context.Projects.AsNoTracking().Where(p => p.ProjectStatus == status && p.IsActive == isActive).ToListAsync();
    }

    public async Task<List<Project>> FilterByStartDateAsync(DateOnly fromDate, DateOnly toDate, bool isActive)
    {
        return await _context.Projects.AsNoTracking().Where(p => p.StartDate >= fromDate && p.StartDate <= toDate && p.IsActive == isActive).ToListAsync();
    }

    public async Task<List<Project>> FilterByEndDateAsync(DateOnly fromDate, DateOnly toDate, bool isActive)
    {
        return await _context.Projects.AsNoTracking().Where(p => p.EndDate.HasValue && p.EndDate.Value >= fromDate && p.EndDate.Value <= toDate && p.IsActive == isActive).ToListAsync();
    }

    public async Task<List<Project>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        return await _context.Projects.AsNoTracking().Where(p => p.CreatedAt >= fromDate && p.CreatedAt <= toDate && p.IsActive == isActive).ToListAsync();
    }

    public async Task<List<Project>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        return await _context.Projects.AsNoTracking().Where(p => p.UpdatedAt >= fromDate && p.UpdatedAt <= toDate && p.IsActive == isActive).ToListAsync();
    }

    #endregion

    #region Validation

    public async Task<bool> IsProjectCodeDuplicateAsync(string projectCode, int? excludedProjectId = null)
    {
        return await _context.Projects.AnyAsync(p => p.ProjectCode == projectCode && (!excludedProjectId.HasValue || p.Id != excludedProjectId.Value));
    }

    public async Task<bool> IsProjectManagerActiveAsync(int projectManagerId)
    {
        return await _context.Employees.AnyAsync(e => e.Id == projectManagerId && e.IsActive);
    }

    #endregion
}