using Microsoft.EntityFrameworkCore;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Persistence;

namespace OperationsManager.Api.Persistence.Repositories;

public class MeetingRepository : IMeetingRepository
{
    private readonly AppDbContext _context;

    public MeetingRepository(AppDbContext context)
    {
        _context = context;
    }

    #region CRUD

    public async Task AddAsync(Meeting meeting)
    {
        try
        {
            await _context.Meetings.AddAsync(meeting);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ثبت جلسه.", ex);
        }
    }

    public async Task UpdateAsync(Meeting meeting)
    {
        try
        {
            _context.Meetings.Update(meeting);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ویرایش جلسه.", ex);
        }
    }

    public async Task DeleteAsync(Meeting meeting)
    {
        try
        {
            _context.Meetings.Remove(meeting);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در حذف جلسه.", ex);
        }
    }

    public async Task<Meeting?> GetByIdAsync(int id)
    {
        return await _context.Meetings
            .Include(m => m.Attendees)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<IEnumerable<Meeting>> GetAllAsync(bool isActive)
    {
        return await _context.Meetings
            .Where(m => m.IsActive == isActive)
            .ToListAsync();
    }

    #endregion

    #region Search

    public async Task<IEnumerable<Meeting>> SearchByTitleAsync(string title)
    {
        return await _context.Meetings
            .Where(m => m.Title.Contains(title))
            .ToListAsync();
    }

    #endregion

    #region Filter

    public async Task<IEnumerable<Meeting>> FilterByScheduledAtAsync(DateTime scheduledAt)
    {
        return await _context.Meetings
            .Where(m => m.ScheduledAt == scheduledAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Meeting>> FilterByCreatedAtAsync(DateTime createdAt)
    {
        return await _context.Meetings
            .Where(m => m.CreatedAt.Date == createdAt.Date)
            .ToListAsync();
    }

    public async Task<IEnumerable<Meeting>> FilterByUpdatedAtAsync(DateTime updatedAt)
    {
        return await _context.Meetings
            .Where(m => m.UpdatedAt.HasValue &&
                        m.UpdatedAt.Value.Date == updatedAt.Date)
            .ToListAsync();
    }

    #endregion

    #region Validation

    public async Task<bool> IsMeetingTimeDuplicateAsync(DateTime scheduledAt, int? excludedId = null)
    {
        return await _context.Meetings.AnyAsync(m =>
            m.ScheduledAt == scheduledAt &&
            (!excludedId.HasValue || m.Id != excludedId.Value));
    }

    public async Task<bool> IsOrganizerActiveAsync(int organizerId)
    {
        return await _context.Employees.AnyAsync(e =>
            e.Id == organizerId && e.IsActive);
    }

    #endregion
}