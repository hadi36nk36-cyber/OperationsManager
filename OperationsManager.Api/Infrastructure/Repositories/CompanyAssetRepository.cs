using Microsoft.EntityFrameworkCore;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Persistence;

namespace OperationsManager.Api.Infrastructure.Repositories;

public class CompanyAssetRepository : ICompanyAssetRepository
{
    private readonly AppDbContext _context;

    public CompanyAssetRepository(AppDbContext context)
    {
        _context = context;
    }

    #region CRUD
    public async Task<List<CompanyAsset>> GetAllAsync(bool isActive)
    {
        return await _context.CompanyAssets
            .AsNoTracking()
            .Where(a => a.IsActive == isActive)
            .ToListAsync();
    }

    public async Task<CompanyAsset?> GetByIdAsync(int id)
    {
        return await _context.CompanyAssets
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task AddAsync(CompanyAsset asset)
    {
        try
        {
            await _context.CompanyAssets.AddAsync(asset);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ثبت تجهیزات شرکت.", ex);
        }
    }

    public async Task UpdateAsync(CompanyAsset asset)
    {
        try
        {
            _context.CompanyAssets.Update(asset);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ویرایش تجهیزات شرکت.", ex);
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var asset = await _context.CompanyAssets.FindAsync(id);

            if (asset != null)
            {
                _context.CompanyAssets.Remove(asset);
                await _context.SaveChangesAsync();
            }
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در حذف تجهیزات شرکت.", ex);
        }
    }
    #endregion

    #region Search
    public async Task<List<CompanyAsset>> SearchByAssetCodeAsync(string assetCode)
    {
        return await _context.CompanyAssets
            .AsNoTracking()
            .Where(a => a.AssetCode.Contains(assetCode))
            .ToListAsync();
    }

    public async Task<List<CompanyAsset>> SearchByNameAsync(string name)
    {
        return await _context.CompanyAssets
            .AsNoTracking()
            .Where(a => a.Name.Contains(name))
            .ToListAsync();
    }

    public async Task<List<CompanyAsset>> SearchByAssignedToIdAsync(int employeeId)
    {
        return await _context.CompanyAssets
            .AsNoTracking()
            .Where(a => a.AssignedToId == employeeId)
            .ToListAsync();
    }
    #endregion

    #region Filter
    public async Task<List<CompanyAsset>> FilterByStatusAsync(CompanyAssetStatus status)
    {
        return await _context.CompanyAssets
            .AsNoTracking()
            .Where(a => a.CompanyAssetStatus == status)
            .ToListAsync();
    }

    public async Task<List<CompanyAsset>> FilterByAssignedDateAsync(DateOnly date)
    {
        return await _context.CompanyAssets
            .AsNoTracking()
            .Where(a => a.AssignedDate == date)
            .ToListAsync();
    }

    public async Task<List<CompanyAsset>> FilterByReturnedDateAsync(DateOnly date)
    {
        return await _context.CompanyAssets
            .AsNoTracking()
            .Where(a => a.ReturnedDate == date)
            .ToListAsync();
    }

    public async Task<List<CompanyAsset>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate)
    {
        return await _context.CompanyAssets
            .AsNoTracking()
            .Where(a => a.CreatedAt >= fromDate && a.CreatedAt <= toDate)
            .ToListAsync();
    }

    public async Task<List<CompanyAsset>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate)
    {
        return await _context.CompanyAssets
            .AsNoTracking()
            .Where(a => a.UpdatedAt >= fromDate && a.UpdatedAt <= toDate)
            .ToListAsync();
    }
    #endregion

    #region Validation
    public async Task<bool> IsAssetCodeDuplicateAsync(string assetCode, int? excludedId = null)
    {
        return await _context.CompanyAssets.AnyAsync(a =>
        a.AssetCode == assetCode &&
        (!excludedId.HasValue || a.Id != excludedId.Value));
    }

    public async Task<bool> IsEmployeeActiveAsync(int employeeId)
    {
        return await _context.Employees
            .AnyAsync(e => e.Id == employeeId && e.IsActive);
    }
    #endregion
}