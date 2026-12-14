using Microsoft.EntityFrameworkCore;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Persistence;

namespace OperationsManager.Api.Infrastructure.Repositories;

public class MeetingAttendeeRepository : IMeetingAttendeeRepository
{
    private readonly AppDbContext _context;

    public MeetingAttendeeRepository(AppDbContext context)
    {
        _context = context;
    }

    #region CRUD

    public async Task<List<MeetingAttendee>> GetAllAsync()
    {
        return await _context.MeetingAttendees
            .Include(a => a.Meeting)
            .Include(a => a.Employee)
            .ToListAsync();
    }

    public async Task<MeetingAttendee?> GetByIdAsync(int id)
    {
        return await _context.MeetingAttendees
            .Include(a => a.Meeting)
            .Include(a => a.Employee)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task AddAsync(MeetingAttendee attendee)
    {
        try
        {
            await _context.MeetingAttendees.AddAsync(attendee);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ذخیره اطلاعات شرکت‌کننده جلسه.", ex);
        }
    }

    public async Task UpdateAsync(MeetingAttendee attendee)
    {
        try
        {
            _context.MeetingAttendees.Update(attendee);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ویرایش اطلاعات شرکت‌کننده جلسه.", ex);
        }
    }

    public async Task DeleteAsync(MeetingAttendee attendee)
    {
        try
        {
            _context.MeetingAttendees.Remove(attendee);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در حذف شرکت‌کننده جلسه.", ex);
        }
    }

    #endregion

    #region Filter

    public async Task<List<MeetingAttendee>> GetByMeetingIdAsync(int meetingId)
    {
        return await _context.MeetingAttendees
            .Where(a => a.MeetingId == meetingId)
            .Include(a => a.Employee)
            .ToListAsync();
    }

    #endregion

    #region Validation

    public async Task<bool> IsEmployeeActiveAsync(int employeeId)
    {
        return await _context.Employees
            .AnyAsync(e => e.Id == employeeId && e.IsActive);
    }

    public async Task<bool> IsMeetingActiveAsync(int meetingId)
    {
        return await _context.Meetings
            .AnyAsync(m => m.Id == meetingId && m.IsActive);
    }

    public async Task<bool> IsAttendeeDuplicateAsync(int meetingId, int employeeId)
    {
        return await _context.MeetingAttendees
            .AnyAsync(a =>
                a.MeetingId == meetingId &&
                a.EmployeeId == employeeId);
    }

    public async Task<bool> HasEmployeeAnotherMeetingTodayAsync(
        int employeeId,
        int meetingId,
        DateTime scheduledAt)
    {
        return await _context.MeetingAttendees
            .AnyAsync(a =>
                a.EmployeeId == employeeId &&
                a.MeetingId != meetingId &&
                (a.Status == AttendeeStatus.Accepted ||
                 a.Status == AttendeeStatus.Attended) &&
                a.Meeting.IsActive &&
                a.Meeting.MeetingStatus != MeetingStatus.Cancelled &&
                a.Meeting.ScheduledAt.Date == scheduledAt.Date);
    }
    public async Task<int?> GetEmployeeIdByUserIdAsync(int userId)
    {
        return await _context.Users
            .Where(x => x.Id == userId)
            .Select(x => (int?)x.EmployeeId)
            .FirstOrDefaultAsync();
    }
    #endregion
}