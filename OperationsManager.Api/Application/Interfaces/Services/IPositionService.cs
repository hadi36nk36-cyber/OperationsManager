using OperationsManager.Api.Application.DTOs.Position;

namespace OperationsManager.Api.Application.Interfaces.Services;

public interface IPositionService
{
    #region CRUD

    Task<List<PositionDto>> GetAllAsync(bool isActive);
    Task<PositionDto> GetByIdAsync(int id);
    Task<int> CreateAsync(PositionDto dto);
    Task UpdateAsync(PositionDto dto);
    Task DeleteAsync(int id);
    Task ActivateAsync(int id);
    Task DeactivateAsync(int id);

    #endregion

    #region Search

    Task<List<PositionDto>> SearchByTitleAsync(string title, bool isActive);

    #endregion

    #region Filter

    Task<List<PositionDto>> FilterByDepartmentIdAsync(int departmentId, bool isActive);
    Task<List<PositionDto>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);
    Task<List<PositionDto>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive);

    #endregion
}