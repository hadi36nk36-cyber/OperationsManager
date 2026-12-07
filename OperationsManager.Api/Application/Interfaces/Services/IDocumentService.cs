
using OperationsManager.Api.Application.DTOs.Document;
using OperationsManager.Api.Domain.Enums;

namespace OperationsManager.Api.Application.Interfaces.Services;

public interface IDocumentService
{
    #region CRUD

    Task<IEnumerable<DocumentDto>> GetAllAsync(bool isActive);
    Task<DocumentDto> GetByIdAsync(int id);
    Task CreateAsync(DocumentDto dto);
    Task UpdateAsync(DocumentDto dto);
    Task DeleteAsync(int id);
    Task ActivateAsync(int id);
    Task DeactivateAsync(int id);

    #endregion

    #region Search

    Task<IEnumerable<DocumentDto>> SearchByDocumentCodeAsync(string documentCode);
    Task<IEnumerable<DocumentDto>> SearchByTitleAsync(string title);
    Task<IEnumerable<DocumentDto>> SearchByFilePathAsync(string filePath);

    #endregion

    #region Filter

    Task<IEnumerable<DocumentDto>> FilterByDepartmentIdAsync(int? departmentId);
    Task<IEnumerable<DocumentDto>> FilterByFileTypeAsync(string fileType);
    Task<IEnumerable<DocumentDto>> FilterByAccessLevelAsync(AccessLevel accessLevel);
    Task<IEnumerable<DocumentDto>> FilterByCreatedAtAsync(DateTime startDate, DateTime endDate);
    Task<IEnumerable<DocumentDto>> FilterByUpdatedAtAsync(DateTime startDate, DateTime endDate);

    #endregion
}
