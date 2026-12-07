using Microsoft.EntityFrameworkCore;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Persistence;

namespace OperationsManager.Api.Persistence.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly AppDbContext _context;

    public DepartmentRepository(AppDbContext context)
    {
        _context = context;
    }

    #region CRUD

    public async Task<List<Department>> GetAllAsync(bool isActive)
    {
        return await _context.Departments.AsNoTracking().Where(d => d.IsActive == isActive).ToListAsync();
    }

    public async Task<Department?> GetByIdAsync(int id)
    {
        return await _context.Departments.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task AddAsync(Department department)
    {
        try
        {
            await _context.Departments.AddAsync(department);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ثبت دپارتمان.", ex);
        }
    }

    public async Task UpdateAsync(Department department)
    {
        try
        {
            var existing = await _context.Departments.FirstOrDefaultAsync(d => d.Id == department.Id);

            if (existing == null)
                return;

            _context.Entry(existing).CurrentValues.SetValues(department);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ویرایش اطلاعات دپارتمان.", ex);
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var department = await _context.Departments.FirstOrDefaultAsync(d => d.Id == id);

            if (department == null)
                return;

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در حذف دپارتمان.", ex);
        }
    }

    #endregion

    #region Search

    public async Task<List<Department>> SearchByNameAsync(string name, bool isActive)
    {
        return await _context.Departments.AsNoTracking().Where(d => d.Name.Contains(name) && d.IsActive == isActive).ToListAsync();
    }

    #endregion

    #region Filter

    public async Task<List<Department>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        return await _context.Departments.AsNoTracking().Where(d => d.CreatedAt >= fromDate && d.CreatedAt <= toDate && d.IsActive == isActive).ToListAsync();
    }

    public async Task<List<Department>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        return await _context.Departments.AsNoTracking().Where(d => d.UpdatedAt >= fromDate && d.UpdatedAt <= toDate && d.IsActive == isActive).ToListAsync();
    }

    #endregion

    #region Validation

    public async Task<bool> IsNameDuplicateAsync(string name, int? excludedDepartmentId = null)
    {
        return await _context.Departments.AnyAsync(d => d.Name == name && (!excludedDepartmentId.HasValue || d.Id != excludedDepartmentId.Value));
    }

    public async Task<bool> IsDepartmentManagerValidAsync(int managerId)
    {
        return await _context.Employees.AnyAsync(e => e.Id == managerId && e.IsActive);
    }

    #endregion
}