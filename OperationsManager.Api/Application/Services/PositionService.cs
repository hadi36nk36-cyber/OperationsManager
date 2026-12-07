using AutoMapper;
using OperationsManager.Api.Application.DTOs.Position;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Api.Application.Services;

public class PositionService : IPositionService
{
    private readonly IPositionRepository _positionRepo;
    private readonly IMapper _mapper;

    public PositionService(IPositionRepository positionRepo, IMapper mapper)
    {
        _positionRepo = positionRepo;
        _mapper = mapper;
    }

    #region CRUD

    public async Task<List<PositionDto>> GetAllAsync(bool isActive)
    {
        var positions = await _positionRepo.GetAllAsync(isActive);

        return _mapper.Map<List<PositionDto>>(positions);
    }

    public async Task<PositionDto> GetByIdAsync(int id)
    {
        var position = await _positionRepo.GetByIdAsync(id);

        if (position == null)
            throw new NotFoundException("سمت شغلی مورد نظر پیدا نشد.");

        return _mapper.Map<PositionDto>(position);
    }

    public async Task<int> CreateAsync(PositionDto dto)
    {
        await ValidateAsync(dto);

        var position = new Position
        {
            Title = dto.Title,
            Description = dto.Description,
            DepartmentId = dto.DepartmentId,
            IsActive = true
        };

        await _positionRepo.AddAsync(position);

        return position.Id;
    }

    public async Task UpdateAsync(PositionDto dto)
    {
        var position = await _positionRepo.GetByIdAsync(dto.Id);

        if (position == null)
            throw new NotFoundException("سمت شغلی مورد نظر پیدا نشد.");

        await ValidateAsync(dto, dto.Id);

        position.Title = dto.Title;
        position.Description = dto.Description;
        position.DepartmentId = dto.DepartmentId;

        await _positionRepo.UpdateAsync(position);
    }

    public async Task DeleteAsync(int id)
    {
        var position = await _positionRepo.GetByIdAsync(id);

        if (position == null)
            throw new NotFoundException("سمت شغلی مورد نظر پیدا نشد.");

        await _positionRepo.DeleteAsync(id);
    }

    public async Task ActivateAsync(int id)
    {
        var position = await _positionRepo.GetByIdAsync(id);

        if (position == null)
            throw new NotFoundException("سمت شغلی مورد نظر پیدا نشد.");

        position.IsActive = true;

        await _positionRepo.UpdateAsync(position);
    }

    public async Task DeactivateAsync(int id)
    {
        var position = await _positionRepo.GetByIdAsync(id);

        if (position == null)
            throw new NotFoundException("سمت شغلی مورد نظر پیدا نشد.");

        position.IsActive = false;

        await _positionRepo.UpdateAsync(position);
    }

    #endregion

    #region Search

    public async Task<List<PositionDto>> SearchByTitleAsync(string title, bool isActive)
    {
        var positions = await _positionRepo.SearchByTitleAsync(title, isActive);

        return _mapper.Map<List<PositionDto>>(positions);
    }

    #endregion

    #region Filter

    public async Task<List<PositionDto>> FilterByDepartmentIdAsync(int departmentId, bool isActive)
    {
        var positions = await _positionRepo.FilterByDepartmentIdAsync(departmentId, isActive);

        return _mapper.Map<List<PositionDto>>(positions);
    }

    public async Task<List<PositionDto>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        var positions = await _positionRepo.FilterByCreatedAtAsync(fromDate, toDate, isActive);

        return _mapper.Map<List<PositionDto>>(positions);
    }

    public async Task<List<PositionDto>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        var positions = await _positionRepo.FilterByUpdatedAtAsync(fromDate, toDate, isActive);

        return _mapper.Map<List<PositionDto>>(positions);
    }

    #endregion

    #region Validation

    private async Task ValidateAsync(PositionDto dto, int? excludedPositionId = null)
    {
        if (await _positionRepo.IsTitleDuplicateAsync(dto.Title, excludedPositionId))
            throw new DuplicateException("عنوان سمت شغلی وارد شده از قبل وجود دارد.");

        if (!await _positionRepo.IsDepartmentActiveAsync(dto.DepartmentId))
            throw new BusinessException("دپارتمان انتخاب شده معتبر یا فعال نیست.");
    }

    #endregion

    #region Rules

    #endregion
}