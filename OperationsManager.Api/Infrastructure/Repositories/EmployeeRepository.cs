using Microsoft.EntityFrameworkCore;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Domain.ValueObjects;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Persistence;

namespace OperationsManager.Api.Persistence.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _context;

    public EmployeeRepository(AppDbContext context)
    {
        _context = context;
    }

    #region CRUD

    public async Task<List<Employee>> GetAllAsync(bool isActive)
    {
        return await _context.Employees.AsNoTracking().Where(e => e.IsActive == isActive).ToListAsync();
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task AddAsync(Employee employee)
    {
        try
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ثبت کارمند.", ex);
        }
    }

    public async Task UpdateAsync(Employee employee)
    {
        try
        {
            var existing = await _context.Employees.FirstOrDefaultAsync(e => e.Id == employee.Id);

            if (existing == null)
                return;

            _context.Entry(existing).CurrentValues.SetValues(employee);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ویرایش اطلاعات کارمند.", ex);
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null)
                return;

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در حذف کارمند.", ex);
        }
    }

    #endregion

    #region Search

    public async Task<Employee?> SearchByPersonnelCodeAsync(string personnelCode, bool isActive)
    {
        return await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.PersonnelCode == personnelCode && e.IsActive == isActive);
    }

    public async Task<Employee?> SearchByNationalCodeAsync(NationalCode nationalCode, bool isActive)
    {
        return await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.NationalCode == nationalCode && e.IsActive == isActive);
    }

    public async Task<List<Employee>> SearchByLastNameAsync(string lastName, bool isActive)
    {
        return await _context.Employees.AsNoTracking().Where(e => e.LastName.Contains(lastName) && e.IsActive == isActive).ToListAsync();
    }

    #endregion

    #region Filter

    public async Task<List<Employee>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        return await _context.Employees.AsNoTracking().Where(e => e.CreatedAt >= fromDate && e.CreatedAt <= toDate && e.IsActive == isActive).ToListAsync();
    }

    public async Task<List<Employee>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        return await _context.Employees.AsNoTracking().Where(e => e.UpdatedAt >= fromDate && e.UpdatedAt <= toDate && e.IsActive == isActive).ToListAsync();
    }

    #endregion

    #region Validation

    public async Task<bool> IsPersonnelCodeDuplicateAsync(string personnelCode, int? excludedEmployeeId = null)
    {
        return await _context.Employees.AnyAsync(e => e.PersonnelCode == personnelCode && (!excludedEmployeeId.HasValue || e.Id != excludedEmployeeId.Value));
    }

    public async Task<bool> IsNationalCodeDuplicateAsync(NationalCode nationalCode, int? excludedEmployeeId = null)
    {
        return await _context.Employees.AnyAsync(e => e.NationalCode == nationalCode && (!excludedEmployeeId.HasValue || e.Id != excludedEmployeeId.Value));
    }

    public async Task<bool> IsDepartmentActiveAsync(int departmentId)
    {
        return await _context.Departments.AnyAsync(d => d.Id == departmentId && d.IsActive);
    }

    public async Task<bool> IsPositionActiveAsync(int positionId)
    {
        return await _context.Positions.AnyAsync(p => p.Id == positionId && p.IsActive);
    }

    public async Task<bool> HasUserAccountAsync(int employeeId)
    {
        return await _context.Users
            .AnyAsync(u => u.EmployeeId == employeeId);
    }
    #endregion
}