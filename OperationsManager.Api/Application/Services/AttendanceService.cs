using AutoMapper;
using OperationsManager.Api.Application.DTOs.Attendance;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Api.Application.Services;

public class AttendanceService : IAttendanceService
{
    private readonly IAttendanceRepository _attendanceRepo;
    private readonly IMapper _mapper;

    public AttendanceService(
        IAttendanceRepository attendanceRepo,
        IMapper mapper)
    {
        _attendanceRepo = attendanceRepo;
        _mapper = mapper;
    }

    #region CRUD

    public async Task<List<AttendanceDto>> GetAllAsync()
    {
        var attendances = await _attendanceRepo.GetAllAsync();
        return _mapper.Map<List<AttendanceDto>>(attendances);
    }

    public async Task<AttendanceDto> GetByIdAsync(int id)
    {
        var attendance = await _attendanceRepo.GetByIdAsync(id);

        if (attendance == null)
            throw new NotFoundException("رکورد حضور مورد نظر یافت نشد.");

        return _mapper.Map<AttendanceDto>(attendance);
    }

    public async Task CreateAsync(AttendanceDto dto)
    {
        await ValidateAttendance(dto);

        var attendance = _mapper.Map<Attendance>(dto);

        await _attendanceRepo.AddAsync(attendance);
    }

    public async Task UpdateAsync(AttendanceDto dto)
    {
        var existing = await _attendanceRepo.GetByIdAsync(dto.Id);

        if (existing == null)
            throw new NotFoundException("رکورد حضور مورد نظر یافت نشد.");

        await ValidateAttendance(dto, dto.Id);

        _mapper.Map(dto, existing);

        await _attendanceRepo.UpdateAsync(existing);
    }

    public async Task DeleteAsync(int id)
    {
        var attendance = await _attendanceRepo.GetByIdAsync(id);

        if (attendance == null)
            throw new NotFoundException("رکورد حضور مورد نظر یافت نشد.");

        await _attendanceRepo.DeleteAsync(id);
    }

    #endregion

    #region Search

    public async Task<List<AttendanceDto>> SearchByEmployeeIdAsync(int employeeId)
    {
        var attendances = await _attendanceRepo.SearchByEmployeeIdAsync(employeeId);
        return _mapper.Map<List<AttendanceDto>>(attendances);
    }

    #endregion

    #region Filter

    public async Task<List<AttendanceDto>> FilterByDateAsync(DateOnly date)
    {
        var attendances = await _attendanceRepo.FilterByDateAsync(date);
        return _mapper.Map<List<AttendanceDto>>(attendances);
    }

    public async Task<List<AttendanceDto>> FilterByCreatedAtAsync(
        DateTime fromDate,
        DateTime toDate)
    {
        var attendances = await _attendanceRepo.FilterByCreatedAtAsync(fromDate, toDate);
        return _mapper.Map<List<AttendanceDto>>(attendances);
    }

    public async Task<List<AttendanceDto>> FilterByUpdatedAtAsync(
        DateTime fromDate,
        DateTime toDate)
    {
        var attendances = await _attendanceRepo.FilterByUpdatedAtAsync(fromDate, toDate);
        return _mapper.Map<List<AttendanceDto>>(attendances);
    }

    #endregion

    #region Validation

    public async Task<bool> IsAttendanceDuplicateAsync(
        int employeeId,
        DateOnly date,
        int? excludedId = null)
    {
        return await _attendanceRepo.IsAttendanceDuplicateAsync(
            employeeId,
            date,
            excludedId);
    }

    private async Task ValidateAttendance(
        AttendanceDto dto,
        int? excludedId = null)
    {
        if (!await _attendanceRepo.IsEmployeeActiveAsync(dto.EmployeeId))
            throw new NotFoundException("کارمند فعال مورد نظر یافت نشد.");

        if (await _attendanceRepo.IsAttendanceDuplicateAsync(
            dto.EmployeeId,
            dto.Date,
            excludedId))
        {
            throw new DuplicateException(
                "برای این کارمند در این روز رکورد حضور ثبت شده است.");
        }

        if (dto.CheckInTime.HasValue &&
            dto.CheckOutTime.HasValue &&
            dto.CheckInTime.Value >= dto.CheckOutTime.Value)
        {
            throw new BusinessException(
                "ساعت ورود باید قبل از ساعت خروج باشد.");
        }

        if (await _attendanceRepo.HasApprovedLeaveAsync(
            dto.EmployeeId,
            dto.Date))
        {
            throw new OperationNotAllowedException(
                "کارمند در این تاریخ مرخصی تأییدشده دارد.");
        }
    }

    #endregion

    #region Rules

    #endregion
}