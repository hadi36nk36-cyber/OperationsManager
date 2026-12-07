using AutoMapper;
using OperationsManager.Api.Application.DTOs.Department;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Api.Application.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _departmentRepo;
    private readonly IMapper _mapper;

    public DepartmentService(IDepartmentRepository departmentRepo, IMapper mapper)
    {
        _departmentRepo = departmentRepo;
        _mapper = mapper;
    }

    #region CRUD

    public async Task<List<DepartmentDto>> GetAllAsync(bool isActive)
    {
        var departments = await _departmentRepo.GetAllAsync(isActive);

        return _mapper.Map<List<DepartmentDto>>(departments);
    }

    public async Task<DepartmentDto> GetByIdAsync(int id)
    {
        var department = await _departmentRepo.GetByIdAsync(id);

        if (department == null)
            throw new NotFoundException("دپارتمان مورد نظر پیدا نشد.");

        return _mapper.Map<DepartmentDto>(department);
    }

    public async Task<int> CreateAsync(DepartmentDto dto)
    {
        await ValidateAsync(dto);

        var department = new Department
        {
            Name = dto.Name,
            Description = dto.Description,
            DepartmentManagerId = dto.DepartmentManagerId,
            IsActive = true
        };

        await _departmentRepo.AddAsync(department);

        return department.Id;
    }

    public async Task UpdateAsync(DepartmentDto dto)
    {
        var department = await _departmentRepo.GetByIdAsync(dto.Id);

        if (department == null)
            throw new NotFoundException("دپارتمان مورد نظر پیدا نشد.");

        await ValidateAsync(dto, dto.Id);

        department.Name = dto.Name;
        department.Description = dto.Description;
        department.DepartmentManagerId = dto.DepartmentManagerId;

        await _departmentRepo.UpdateAsync(department);
    }

    public async Task DeleteAsync(int id)
    {
        var department = await _departmentRepo.GetByIdAsync(id);

        if (department == null)
            throw new NotFoundException("دپارتمان مورد نظر پیدا نشد.");

        await _departmentRepo.DeleteAsync(id);
    }

    public async Task ActivateAsync(int id)
    {
        var department = await _departmentRepo.GetByIdAsync(id);

        if (department == null)
            throw new NotFoundException("دپارتمان مورد نظر پیدا نشد.");

        department.IsActive = true;

        await _departmentRepo.UpdateAsync(department);
    }

    public async Task DeactivateAsync(int id)
    {
        var department = await _departmentRepo.GetByIdAsync(id);

        if (department == null)
            throw new NotFoundException("دپارتمان مورد نظر پیدا نشد.");

        department.IsActive = false;

        await _departmentRepo.UpdateAsync(department);
    }

    #endregion

    #region Search

    public async Task<List<DepartmentDto>> SearchByNameAsync(string name, bool isActive)
    {
        var departments = await _departmentRepo.SearchByNameAsync(name, isActive);

        return _mapper.Map<List<DepartmentDto>>(departments);
    }

    #endregion

    #region Filter

    public async Task<List<DepartmentDto>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        var departments = await _departmentRepo.FilterByCreatedAtAsync(fromDate, toDate, isActive);

        return _mapper.Map<List<DepartmentDto>>(departments);
    }

    public async Task<List<DepartmentDto>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        var departments = await _departmentRepo.FilterByUpdatedAtAsync(fromDate, toDate, isActive);

        return _mapper.Map<List<DepartmentDto>>(departments);
    }

    #endregion

    #region Validation

    private async Task ValidateAsync(DepartmentDto dto, int? excludedDepartmentId = null)
    {
        if (await _departmentRepo.IsNameDuplicateAsync(dto.Name, excludedDepartmentId))
            throw new DuplicateException("نام دپارتمان وارد شده از قبل وجود دارد.");

        if (dto.DepartmentManagerId.HasValue &&
            !await _departmentRepo.IsDepartmentManagerValidAsync(dto.DepartmentManagerId.Value))
            throw new BusinessException("مدیر دپارتمان معتبر یا فعال نیست.");
    }

    #endregion

    #region Rules

    #endregion
}