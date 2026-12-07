
using Microsoft.EntityFrameworkCore;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Persistence;

namespace OperationsManager.Api.Persistence.Repositories;

public class AnnouncementRepository : IAnnouncementRepository
{
    private readonly AppDbContext _context;

    public AnnouncementRepository(AppDbContext context)
    {
        _context = context;
    }

    #region CRUD

    public async Task<IEnumerable<Announcement>> GetAllAsync(bool isActive)
    {
        return await _context.Announcements
            .Where(a => a.IsActive == isActive)
            .ToListAsync();
    }

    public async Task<Announcement?> GetByIdAsync(int id)
    {
        return await _context.Announcements
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task AddAsync(Announcement announcement)
    {
        try
        {
            await _context.Announcements.AddAsync(announcement);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ذخیره اطلاعیه.", ex);
        }
    }

    public async Task UpdateAsync(Announcement announcement)
    {
        try
        {
            _context.Announcements.Update(announcement);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ویرایش اطلاعیه.", ex);
        }
    }

    public async Task DeleteAsync(Announcement announcement)
    {
        try
        {
            _context.Announcements.Remove(announcement);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در حذف اطلاعیه.", ex);
        }
    }

    #endregion

    #region Search

    public async Task<IEnumerable<Announcement>> SearchByAnnouncementCodeAsync(string announcementCode)
    {
        return await _context.Announcements
            .Where(a => a.AnnouncementCode.Contains(announcementCode))
            .ToListAsync();
    }

    public async Task<IEnumerable<Announcement>> SearchByTitleAsync(string title)
    {
        return await _context.Announcements
            .Where(a => a.Title.Contains(title))
            .ToListAsync();
    }

    #endregion

    #region Filter

    public async Task<IEnumerable<Announcement>> FilterByTargetDepartmentIdAsync(int? departmentId)
    {
        return await _context.Announcements
            .Where(a => a.TargetDepartmentId == departmentId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Announcement>> FilterByDepartmentIdAsync(int departmentId)
    {
        return await _context.Announcements
            .Where(a => a.PublishedBy.DepartmentId == departmentId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Announcement>> FilterByCreatedAtAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.Announcements
            .Where(a => a.CreatedAt >= startDate && a.CreatedAt <= endDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Announcement>> FilterByUpdatedAtAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.Announcements
            .Where(a => a.UpdatedAt >= startDate && a.UpdatedAt <= endDate)
            .ToListAsync();
    }

    #endregion

    #region Validation

    public async Task<bool> IsAnnouncementCodeDuplicateAsync(string announcementCode, int? excludedId = null)
    {
        return await _context.Announcements.AnyAsync(a =>
            a.AnnouncementCode == announcementCode &&
            (!excludedId.HasValue || a.Id != excludedId.Value));
    }

    public async Task<bool> IsEmployeeActiveAsync(int employeeId)
    {
        return await _context.Employees
            .AnyAsync(e => e.Id == employeeId && e.IsActive);
    }

    public async Task<bool> IsDepartmentActiveAsync(int departmentId)
    {
        return await _context.Departments
            .AnyAsync(d => d.Id == departmentId && d.IsActive);
    }

    #endregion
}
