using OperationsManager.Api.Domain.Entities;

namespace OperationsManager.Api.Application.Interfaces.Repositoreis;

public interface IPositionRepository
{
    #region CRUD

    Task<List<Position>> GetAllAsync(bool isActive);
    Task<Position?> GetByIdAsync(int id);
    Task AddAsync(Position position);
    Task UpdateAsync(Position position);
    Task DeleteAsync(int id);

    #endregion

    #region Search

    Task<List<Position>> SearchByTitleAsync(string title, bool isActive);

    #endregion

    #region Filter

    Task<List<Position>> FilterByDepartmentIdAsync(int departmentId, bool isActive);
    Task<List<Position>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);
    Task<List<Position>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);

    #endregion

    #region Validation

    Task<bool> IsTitleDuplicateAsync(string title, int? excludedPositionId = null);
    Task<bool> IsDepartmentActiveAsync(int departmentId);

    #endregion
}