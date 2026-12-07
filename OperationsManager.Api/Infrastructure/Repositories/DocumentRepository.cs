
using Microsoft.EntityFrameworkCore;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Persistence;

namespace OperationsManager.Api.Persistence.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly AppDbContext _context;

    public DocumentRepository(AppDbContext context)
    {
        _context = context;
    }

    #region CRUD

    public async Task<IEnumerable<Document>> GetAllAsync(bool isActive)
    {
        return await _context.Documents
            .Where(d => d.IsActive == isActive)
            .ToListAsync();
    }

    public async Task<Document?> GetByIdAsync(int id)
    {
        return await _context.Documents
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task AddAsync(Document document)
    {
        try
        {
            await _context.Documents.AddAsync(document);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ذخیره سند.", ex);
        }
    }

    public async Task UpdateAsync(Document document)
    {
        try
        {
            _context.Documents.Update(document);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در ویرایش سند.", ex);
        }
    }

    public async Task DeleteAsync(Document document)
    {
        try
        {
            _context.Documents.Remove(document);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new DatabaseException("خطا در حذف سند.", ex);
        }
    }

    #endregion

    #region Search

    public async Task<IEnumerable<Document>> SearchByDocumentCodeAsync(string documentCode)
    {
        return await _context.Documents
            .Where(d => d.DocumentCode.Contains(documentCode))
            .ToListAsync();
    }

    public async Task<IEnumerable<Document>> SearchByTitleAsync(string title)
    {
        return await _context.Documents
            .Where(d => d.Title.Contains(title))
            .ToListAsync();
    }

    public async Task<IEnumerable<Document>> SearchByFilePathAsync(string filePath)
    {
        return await _context.Documents
            .Where(d => d.FilePath.Contains(filePath))
            .ToListAsync();
    }

    #endregion

    #region Filter

    public async Task<IEnumerable<Document>> FilterByDepartmentIdAsync(int? departmentId)
    {
        return await _context.Documents
            .Where(d => d.DepartmentId == departmentId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Document>> FilterByFileTypeAsync(string fileType)
    {
        return await _context.Documents
            .Where(d => d.FileType == fileType)
            .ToListAsync();
    }

    public async Task<IEnumerable<Document>> FilterByAccessLevelAsync(AccessLevel accessLevel)
    {
        return await _context.Documents
            .Where(d => d.AccessLevel == accessLevel)
            .ToListAsync();
    }

    public async Task<IEnumerable<Document>> FilterByCreatedAtAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.Documents
            .Where(d => d.CreatedAt >= startDate && d.CreatedAt <= endDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Document>> FilterByUpdatedAtAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.Documents
            .Where(d => d.UpdatedAt >= startDate && d.UpdatedAt <= endDate)
            .ToListAsync();
    }

    #endregion

    #region Validation

    public async Task<bool> IsDocumentCodeDuplicateAsync(string documentCode, int? excludedId = null)
    {
        return await _context.Documents.AnyAsync(d =>
            d.DocumentCode == documentCode &&
            (!excludedId.HasValue || d.Id != excludedId.Value));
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
