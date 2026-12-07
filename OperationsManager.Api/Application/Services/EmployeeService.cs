using AutoMapper;
using OperationsManager.Api.Application.DTOs.Employee;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Domain.ValueObjects;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Api.Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepo;
    private readonly IMapper _mapper;

    public EmployeeService(IEmployeeRepository employeeRepo, IMapper mapper)
    {
        _employeeRepo = employeeRepo;
        _mapper = mapper;
    }

    #region CRUD

    public async Task<List<EmployeeDto>> GetAllAsync(bool isActive)
    {
        var employees = await _employeeRepo.GetAllAsync(isActive);
        return _mapper.Map<List<EmployeeDto>>(employees);
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id)
    {
        var employee = await _employeeRepo.GetByIdAsync(id);

        if (employee == null)
            throw new NotFoundException("کارمند مورد نظر یافت نشد.");

        return _mapper.Map<EmployeeDto>(employee);
    }

    public async Task<int> CreateAsync(EmployeeDto dto)
    {
        var nationalCode = await ValidateAsync(dto);

        var employee = new Employee
        {
            PersonnelCode = dto.PersonnelCode,
            NationalCode = nationalCode,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email,
            Address = dto.Address,
            HireDate = dto.HireDate,
            EmploymentType = (EmploymentType)dto.EmploymentType,
            LeaveBalance = dto.LeaveBalance,
            DepartmentId = dto.DepartmentId,
            PositionId = dto.PositionId,
            IsActive = true
        };

        await _employeeRepo.AddAsync(employee);

        return employee.Id;
    }

    public async Task UpdateAsync(EmployeeDto dto)
    {
        var existing = await _employeeRepo.GetByIdAsync(dto.Id);

        if (existing == null)
            throw new NotFoundException("کارمند مورد نظر یافت نشد.");

        var nationalCode = await ValidateAsync(dto, dto.Id);

        existing.PersonnelCode = dto.PersonnelCode;
        existing.NationalCode = nationalCode;
        existing.FirstName = dto.FirstName;
        existing.LastName = dto.LastName;
        existing.PhoneNumber = dto.PhoneNumber;
        existing.Email = dto.Email;
        existing.Address = dto.Address;
        existing.HireDate = dto.HireDate;
        existing.EmploymentType = (EmploymentType)dto.EmploymentType;
        existing.LeaveBalance = dto.LeaveBalance;
        existing.DepartmentId = dto.DepartmentId;
        existing.PositionId = dto.PositionId;

        await _employeeRepo.UpdateAsync(existing);
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _employeeRepo.GetByIdAsync(id);

        if (existing == null)
            throw new NotFoundException("کارمند مورد نظر یافت نشد.");

        await _employeeRepo.DeleteAsync(id);
    }

    public async Task ActivateAsync(int id)
    {
        var existing = await _employeeRepo.GetByIdAsync(id);

        if (existing == null)
            throw new NotFoundException("کارمند مورد نظر یافت نشد.");

        existing.IsActive = true;

        await _employeeRepo.UpdateAsync(existing);
    }

    public async Task DeactivateAsync(int id)
    {
        var existing = await _employeeRepo.GetByIdAsync(id);

        if (existing == null)
            throw new NotFoundException("کارمند مورد نظر یافت نشد.");

        existing.IsActive = false;

        await _employeeRepo.UpdateAsync(existing);
    }

    #endregion

    #region Search

    public async Task<EmployeeDto?> SearchByPersonnelCodeAsync(string personnelCode, bool isActive)
    {
        var employee = await _employeeRepo.SearchByPersonnelCodeAsync(personnelCode, isActive);
        return _mapper.Map<EmployeeDto?>(employee);
    }

    public async Task<EmployeeDto?> SearchByNationalCodeAsync(NationalCode nationalCode, bool isActive)
    {
        var employee = await _employeeRepo.SearchByNationalCodeAsync(nationalCode, isActive);
        return _mapper.Map<EmployeeDto?>(employee);
    }

    public async Task<List<EmployeeDto>> SearchByLastNameAsync(string lastName, bool isActive)
    {
        var employees = await _employeeRepo.SearchByLastNameAsync(lastName, isActive);
        return _mapper.Map<List<EmployeeDto>>(employees);
    }

    #endregion

    #region Filter

    public async Task<List<EmployeeDto>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        var employees = await _employeeRepo.FilterByCreatedAtAsync(fromDate, toDate, isActive);
        return _mapper.Map<List<EmployeeDto>>(employees);
    }

    public async Task<List<EmployeeDto>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        var employees = await _employeeRepo.FilterByUpdatedAtAsync(fromDate, toDate, isActive);
        return _mapper.Map<List<EmployeeDto>>(employees);
    }

    #endregion

    #region Validation

    private async Task<NationalCode> ValidateAsync(EmployeeDto dto, int? excludedEmployeeId = null)
    {
        if (!NationalCode.IsValid(dto.NationalCode))
            throw new BusinessException("کد ملی وارد شده معتبر نیست.");

        var nationalCode = new NationalCode(dto.NationalCode);

        if (!Enum.IsDefined(typeof(EmploymentType), dto.EmploymentType))
            throw new BusinessException("نوع استخدام وارد شده معتبر نیست.");

        if (await _employeeRepo.IsPersonnelCodeDuplicateAsync(dto.PersonnelCode, excludedEmployeeId))
            throw new DuplicateException("کد پرسنلی وارد شده از قبل وجود دارد.");

        if (await _employeeRepo.IsNationalCodeDuplicateAsync(nationalCode, excludedEmployeeId))
            throw new DuplicateException("کد ملی وارد شده از قبل وجود دارد.");

        if (!await _employeeRepo.IsDepartmentActiveAsync(dto.DepartmentId))
            throw new BusinessException("بخش انتخاب‌شده معتبر یا فعال نیست.");

        if (!await _employeeRepo.IsPositionActiveAsync(dto.PositionId))
            throw new BusinessException("سمت انتخاب‌شده معتبر یا فعال نیست.");

        return nationalCode;
    }

    #endregion

    #region Rules
    #endregion
}