
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;

namespace OperationsManager.Api.Application.Interfaces.Repositoreis;

public interface IDocumentRepository
{
    #region CRUD

    Task<IEnumerable<Document>> GetAllAsync(bool isActive);
    Task<Document?> GetByIdAsync(int id);
    Task AddAsync(Document document);
    Task UpdateAsync(Document document);
    Task DeleteAsync(Document document);

    #endregion

    #region Search

    Task<IEnumerable<Document>> SearchByDocumentCodeAsync(string documentCode);
    Task<IEnumerable<Document>> SearchByTitleAsync(string title);
    Task<IEnumerable<Document>> SearchByFilePathAsync(string filePath);

    #endregion

    #region Filter

    Task<IEnumerable<Document>> FilterByDepartmentIdAsync(int? departmentId);
    Task<IEnumerable<Document>> FilterByFileTypeAsync(string fileType);
    Task<IEnumerable<Document>> FilterByAccessLevelAsync(AccessLevel accessLevel);
    Task<IEnumerable<Document>> FilterByCreatedAtAsync(DateTime startDate, DateTime endDate);
    Task<IEnumerable<Document>> FilterByUpdatedAtAsync(DateTime startDate, DateTime endDate);

    #endregion

    #region Validation

    Task<bool> IsDocumentCodeDuplicateAsync(string documentCode, int? excludedId = null);
    Task<bool> IsEmployeeActiveAsync(int employeeId);
    Task<bool> IsDepartmentActiveAsync(int departmentId);

    #endregion
}
