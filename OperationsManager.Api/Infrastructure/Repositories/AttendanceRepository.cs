using Microsoft.EntityFrameworkCore;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Persistence;

namespace OperationsManager.Api.Infrastructure.Repositories;

public class AttendanceRepository : IAttendanceRepository
{
    private readonly AppDbContext _context;

    public AttendanceRepository(AppDbContext context)
    {
        _context = context;
    }

    #region CRUD

    public async Task<List<Attendance>> GetAllAsync()
    {
        return await _context.Attendances
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Attendance?> GetByIdAsync(int id)
    {
        return await _context.Attendances
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task AddAsync(Attendance attendance)
    {
        try
        {
            await _context.Attendances.AddAsync(attendance);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ثبت اطلاعات حضور.", ex);
        }
    }

    public async Task UpdateAsync(Attendance attendance)
    {
        try
        {
            _context.Attendances.Update(attendance);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ویرایش اطلاعات حضور.", ex);
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var attendance = await _context.Attendances.FindAsync(id);

            if (attendance == null)
                return;

            _context.Attendances.Remove(attendance);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در حذف اطلاعات حضور.", ex);
        }
    }

    #endregion

    #region Search

    public async Task<List<Attendance>> SearchByEmployeeIdAsync(int employeeId)
    {
        return await _context.Attendances
            .AsNoTracking()
            .Where(a => a.EmployeeId == employeeId)
            .ToListAsync();
    }

    #endregion

    #region Filter

    public async Task<List<Attendance>> FilterByDateAsync(DateOnly date)
    {
        return await _context.Attendances
            .AsNoTracking()
            .Where(a => a.Date == date)
            .ToListAsync();
    }

    public async Task<List<Attendance>> FilterByCreatedAtAsync(
        DateTime fromDate,
        DateTime toDate)
    {
        return await _context.Attendances
            .AsNoTracking()
            .Where(a => a.CreatedAt >= fromDate && a.CreatedAt <= toDate)
            .ToListAsync();
    }

    public async Task<List<Attendance>> FilterByUpdatedAtAsync(
        DateTime fromDate,
        DateTime toDate)
    {
        return await _context.Attendances
            .AsNoTracking()
            .Where(a => a.UpdatedAt >= fromDate && a.UpdatedAt <= toDate)
            .ToListAsync();
    }

    #endregion

    #region Validation

    public async Task<bool> IsEmployeeActiveAsync(int employeeId)
    {
        return await _context.Employees
            .AnyAsync(e => e.Id == employeeId && e.IsActive);
    }

    public async Task<bool> IsAttendanceDuplicateAsync(
        int employeeId,
        DateOnly date,
        int? excludedId = null)
    {
        return await _context.Attendances.AnyAsync(a =>
            a.EmployeeId == employeeId &&
            a.Date == date &&
            (!excludedId.HasValue || a.Id != excludedId.Value));
    }
    public async Task<bool> HasApprovedLeaveAsync(int employeeId, DateOnly date)
    {
        return await _context.LeaveRequests.AnyAsync(l =>
            l.EmployeeId == employeeId &&
            l.LeaveStatus == LeaveStatus.Approved &&
            l.StartDate <= date &&
            l.EndDate >= date);
    }
    #endregion
}