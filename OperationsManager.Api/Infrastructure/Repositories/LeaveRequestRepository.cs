using Microsoft.EntityFrameworkCore;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Persistence;

namespace OperationsManager.Api.Persistence.Repositories;

public class LeaveRequestRepository : ILeaveRequestRepository
{
    private readonly AppDbContext _context;

    public LeaveRequestRepository(AppDbContext context)
    {
        _context = context;
    }

    #region CRUD

    public async Task<List<LeaveRequest>> GetAllAsync()
    {
        return await _context.LeaveRequests.AsNoTracking().ToListAsync();
    }

    public async Task<LeaveRequest?> GetByIdAsync(int id)
    {
        return await _context.LeaveRequests.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task AddAsync(LeaveRequest leaveRequest)
    {
        try
        {
            await _context.LeaveRequests.AddAsync(leaveRequest);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ثبت درخواست مرخصی.", ex);
        }
    }

    public async Task UpdateAsync(LeaveRequest leaveRequest)
    {
        try
        {
            var existing = await _context.LeaveRequests.FirstOrDefaultAsync(l => l.Id == leaveRequest.Id);

            if (existing == null)
                return;

            _context.Entry(existing).CurrentValues.SetValues(leaveRequest);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ویرایش درخواست مرخصی.", ex);
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var leaveRequest = await _context.LeaveRequests.FirstOrDefaultAsync(l => l.Id == id);

            if (leaveRequest == null)
                return;

            _context.LeaveRequests.Remove(leaveRequest);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در حذف درخواست مرخصی.", ex);
        }
    }

    #endregion

    #region Search

    public async Task<LeaveRequest?> SearchByRequestCodeAsync(string requestCode)
    {
        return await _context.LeaveRequests.AsNoTracking().FirstOrDefaultAsync(l => l.RequestCode == requestCode);
    }

    public async Task<List<LeaveRequest>> SearchByEmployeeIdAsync(int employeeId)
    {
        return await _context.LeaveRequests.AsNoTracking().Where(l => l.EmployeeId == employeeId).ToListAsync();
    }

    #endregion

    #region Filter

    public async Task<List<LeaveRequest>> FilterByStatusAsync(LeaveStatus status)
    {
        return await _context.LeaveRequests.AsNoTracking().Where(l => l.LeaveStatus == status).ToListAsync();
    }

    public async Task<List<LeaveRequest>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate)
    {
        return await _context.LeaveRequests.AsNoTracking().Where(l => l.CreatedAt >= fromDate && l.CreatedAt <= toDate).ToListAsync();
    }

    public async Task<List<LeaveRequest>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate)
    {
        return await _context.LeaveRequests.AsNoTracking().Where(l => l.UpdatedAt >= fromDate && l.UpdatedAt <= toDate).ToListAsync();
    }

    #endregion

    #region Validation

    public async Task<bool> IsRequestCodeDuplicateAsync(string requestCode, int? excludedLeaveRequestId = null)
    {
        return await _context.LeaveRequests.AnyAsync(l => l.RequestCode == requestCode && (!excludedLeaveRequestId.HasValue || l.Id != excludedLeaveRequestId.Value));
    }

    public async Task<bool> IsEmployeeActiveAsync(int employeeId)
    {
        return await _context.Employees.AnyAsync(e => e.Id == employeeId && e.IsActive);
    }

    public async Task<decimal?> GetEmployeeLeaveBalanceAsync(int employeeId)
    {
        return await _context.Employees.Where(e => e.Id == employeeId && e.IsActive).Select(e => (decimal?)e.LeaveBalance).FirstOrDefaultAsync();
    }

    public async Task<bool> IsLeavePeriodOverlappingAsync(
        int employeeId,
        DateOnly startDate,
        DateOnly endDate,
        List<LeaveStatus> activeStatuses,
        int? excludedLeaveRequestId = null)
    {
        return await _context.LeaveRequests.AnyAsync(l =>
            l.EmployeeId == employeeId &&
            activeStatuses.Contains(l.LeaveStatus) &&
            l.StartDate <= endDate &&
            l.EndDate >= startDate &&
            (!excludedLeaveRequestId.HasValue || l.Id != excludedLeaveRequestId.Value));
    }

    #endregion
}