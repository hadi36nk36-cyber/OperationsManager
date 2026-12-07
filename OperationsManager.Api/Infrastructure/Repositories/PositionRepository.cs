using Microsoft.EntityFrameworkCore;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Persistence;

namespace OperationsManager.Api.Persistence.Repositories;

public class PositionRepository : IPositionRepository
{
    private readonly AppDbContext _context;

    public PositionRepository(AppDbContext context)
    {
        _context = context;
    }

    #region CRUD

    public async Task<List<Position>> GetAllAsync(bool isActive)
    {
        return await _context.Positions.AsNoTracking()
            .Where(p => p.IsActive == isActive)
            .ToListAsync();
    }

    public async Task<Position?> GetByIdAsync(int id)
    {
        return await _context.Positions.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AddAsync(Position position)
    {
        try
        {
            await _context.Positions.AddAsync(position);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ثبت سمت شغلی.", ex);
        }
    }

    public async Task UpdateAsync(Position position)
    {
        try
        {
            var existing = await _context.Positions
                .FirstOrDefaultAsync(p => p.Id == position.Id);

            if (existing == null)
                return;

            _context.Entry(existing).CurrentValues.SetValues(position);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ویرایش اطلاعات سمت شغلی.", ex);
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var position = await _context.Positions
                .FirstOrDefaultAsync(p => p.Id == id);

            if (position == null)
                return;

            _context.Positions.Remove(position);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در حذف سمت شغلی.", ex);
        }
    }

    #endregion

    #region Search

    public async Task<List<Position>> SearchByTitleAsync(string title, bool isActive)
    {
        return await _context.Positions.AsNoTracking()
            .Where(p => p.Title.Contains(title) && p.IsActive == isActive)
            .ToListAsync();
    }

    #endregion

    #region Filter

    public async Task<List<Position>> FilterByDepartmentIdAsync(int departmentId, bool isActive)
    {
        return await _context.Positions.AsNoTracking()
            .Where(p => p.DepartmentId == departmentId && p.IsActive == isActive)
            .ToListAsync();
    }

    public async Task<List<Position>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        return await _context.Positions.AsNoTracking()
            .Where(p => p.CreatedAt >= fromDate && p.CreatedAt <= toDate && p.IsActive == isActive)
            .ToListAsync();
    }

    public async Task<List<Position>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        return await _context.Positions.AsNoTracking()
            .Where(p => p.UpdatedAt >= fromDate && p.UpdatedAt <= toDate && p.IsActive == isActive)
            .ToListAsync();
    }

    #endregion

    #region Validation

    public async Task<bool> IsTitleDuplicateAsync(string title, int? excludedPositionId = null)
    {
        return await _context.Positions.AnyAsync(p =>
            p.Title == title &&
            (!excludedPositionId.HasValue || p.Id != excludedPositionId.Value));
    }

    public async Task<bool> IsDepartmentActiveAsync(int departmentId)
    {
        return await _context.Departments.AnyAsync(d =>
            d.Id == departmentId && d.IsActive);
    }

    #endregion
}