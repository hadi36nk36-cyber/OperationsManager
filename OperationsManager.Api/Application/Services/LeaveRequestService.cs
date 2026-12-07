
using AutoMapper;
using OperationsManager.Api.Application.DTOs.LeaveRequest;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Api.Application.Services;

public class LeaveRequestService : ILeaveRequestService
{
    private readonly ILeaveRequestRepository _leaveRequestRepo;
    private readonly IEmployeeRepository _employeeRepo;
    private readonly IMapper _mapper;

    public LeaveRequestService(
        ILeaveRequestRepository leaveRequestRepo,
        IEmployeeRepository employeeRepo,
        IMapper mapper)
    {
        _leaveRequestRepo = leaveRequestRepo;
        _employeeRepo = employeeRepo;
        _mapper = mapper;
    }

    #region CRUD

    public async Task<List<LeaveRequestDto>> GetAllAsync()
    {
        var requests = await _leaveRequestRepo.GetAllAsync();
        return _mapper.Map<List<LeaveRequestDto>>(requests);
    }

    public async Task<LeaveRequestDto> GetByIdAsync(int id)
    {
        var request = await _leaveRequestRepo.GetByIdAsync(id);

        if (request == null)
            throw new NotFoundException("درخواست مرخصی مورد نظر یافت نشد.");

        return _mapper.Map<LeaveRequestDto>(request);
    }

    public async Task CreateAsync(LeaveRequestDto dto, int currentUserId)
    {
        ValidateDateRange(dto.StartDate, dto.EndDate);

        if (await _leaveRequestRepo.IsRequestCodeDuplicateAsync(dto.RequestCode))
            throw new DuplicateException("کد درخواست مرخصی تکراری است.");

        if (!await _leaveRequestRepo.IsEmployeeActiveAsync(currentUserId))
            throw new NotFoundException("کارمند فعال مورد نظر یافت نشد.");

        await ValidateLeaveBalance(currentUserId, dto.StartDate, dto.EndDate);

        await ValidateOverlappingPeriod(
            currentUserId,
            dto.StartDate,
            dto.EndDate);

        var request = _mapper.Map<LeaveRequest>(dto);

        request.EmployeeId = currentUserId;
        request.ReviewerId = null;
        request.LeaveStatus = LeaveStatus.Pending;
        request.RejectionReason = null;

        await _leaveRequestRepo.AddAsync(request);
    }

    #endregion

    #region Search

    public async Task<LeaveRequestDto?> SearchByRequestCodeAsync(string requestCode)
    {
        var request = await _leaveRequestRepo.SearchByRequestCodeAsync(requestCode);
        return _mapper.Map<LeaveRequestDto?>(request);
    }

    public async Task<List<LeaveRequestDto>> SearchByEmployeeIdAsync(int employeeId)
    {
        var requests = await _leaveRequestRepo.SearchByEmployeeIdAsync(employeeId);
        return _mapper.Map<List<LeaveRequestDto>>(requests);
    }

    #endregion

    #region Filter

    public async Task<List<LeaveRequestDto>> FilterByStatusAsync(int status)
    {
        var requests = await _leaveRequestRepo.FilterByStatusAsync((LeaveStatus)status);
        return _mapper.Map<List<LeaveRequestDto>>(requests);
    }

    public async Task<List<LeaveRequestDto>> FilterByCreatedAtAsync(
        DateTime fromDate,
        DateTime toDate)
    {
        var requests = await _leaveRequestRepo.FilterByCreatedAtAsync(fromDate, toDate);
        return _mapper.Map<List<LeaveRequestDto>>(requests);
    }

    public async Task<List<LeaveRequestDto>> FilterByUpdatedAtAsync(
        DateTime fromDate,
        DateTime toDate)
    {
        var requests = await _leaveRequestRepo.FilterByUpdatedAtAsync(fromDate, toDate);
        return _mapper.Map<List<LeaveRequestDto>>(requests);
    }

    #endregion

    #region Validation

    public async Task<bool> IsRequestCodeDuplicateAsync(string requestCode)
    {
        return await _leaveRequestRepo.IsRequestCodeDuplicateAsync(requestCode);
    }

    private async Task ValidateLeaveBalance(
        int employeeId,
        DateOnly startDate,
        DateOnly endDate)
    {
        var balance = await _leaveRequestRepo.GetEmployeeLeaveBalanceAsync(employeeId);

        if (balance == null)
            throw new NotFoundException("کارمند مورد نظر یافت نشد.");

        var requestedDays = CalculateRequestedDays(startDate, endDate);

        if (balance.Value < requestedDays)
            throw new OperationNotAllowedException(
                "موجودی مرخصی کارمند کافی نیست.");
    }

    private async Task ValidateOverlappingPeriod(
        int employeeId,
        DateOnly startDate,
        DateOnly endDate,
        int? excludedId = null)
    {
        var activeStatuses = new List<LeaveStatus>
        {
            LeaveStatus.Pending,
            LeaveStatus.Approved
        };

        var isOverlapping = await _leaveRequestRepo.IsLeavePeriodOverlappingAsync(
            employeeId,
            startDate,
            endDate,
            activeStatuses,
            excludedId);

        if (isOverlapping)
            throw new OperationNotAllowedException(
                "در این بازه زمانی برای کارمند درخواست مرخصی دیگری وجود دارد.");
    }

    #endregion

    #region Rules

    public async Task AcceptAsync(int id, int currentUserId)
    {
        var request = await _leaveRequestRepo.GetByIdAsync(id);

        if (request == null)
            throw new NotFoundException("درخواست مرخصی مورد نظر یافت نشد.");

        ValidatePendingStatus(request);

        if (!await _leaveRequestRepo.IsEmployeeActiveAsync(currentUserId))
            throw new NotFoundException("کاربر تأییدکننده یافت نشد.");

        var employee = await _employeeRepo.GetByIdAsync(request.EmployeeId);

        if (employee == null)
            throw new NotFoundException("کارمند درخواست‌دهنده یافت نشد.");

        var requestedDays = CalculateRequestedDays(
            request.StartDate,
            request.EndDate);

        if (employee.LeaveBalance < requestedDays)
            throw new OperationNotAllowedException(
                "موجودی مرخصی کارمند برای تأیید درخواست کافی نیست.");

        employee.LeaveBalance -= requestedDays;

        request.LeaveStatus = LeaveStatus.Approved;
        request.ReviewerId = currentUserId;

        await _employeeRepo.UpdateAsync(employee);
        await _leaveRequestRepo.UpdateAsync(request);
    }

    public async Task RejectAsync(
        int id,
        int currentUserId,
        string? rejectionReason)
    {
        var request = await _leaveRequestRepo.GetByIdAsync(id);

        if (request == null)
            throw new NotFoundException("درخواست مرخصی مورد نظر یافت نشد.");

        ValidatePendingStatus(request);

        if (!await _leaveRequestRepo.IsEmployeeActiveAsync(currentUserId))
            throw new NotFoundException("کاربر بررسی‌کننده یافت نشد.");

        request.LeaveStatus = LeaveStatus.Rejected;
        request.ReviewerId = currentUserId;
        request.RejectionReason = rejectionReason;

        await _leaveRequestRepo.UpdateAsync(request);
    }

    public async Task CancelAsync(int id, int currentUserId)
    {
        var request = await _leaveRequestRepo.GetByIdAsync(id);

        if (request == null)
            throw new NotFoundException("درخواست مرخصی مورد نظر یافت نشد.");

        ValidatePendingStatus(request);

        if (request.EmployeeId != currentUserId)
            throw new OperationNotAllowedException(
                "فقط ثبت‌کننده درخواست می‌تواند آن را لغو کند.");

        ValidateCancellationDate(request);

        request.LeaveStatus = LeaveStatus.Cancelled;

        await _leaveRequestRepo.UpdateAsync(request);
    }

    private void ValidatePendingStatus(LeaveRequest request)
    {
        if (request.LeaveStatus != LeaveStatus.Pending)
            throw new OperationNotAllowedException(
                "فقط درخواست‌های در انتظار بررسی قابل تغییر هستند.");
    }

    private void ValidateCancellationDate(LeaveRequest request)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        if (today >= request.StartDate)
            throw new OperationNotAllowedException(
                "لغو درخواست مرخصی پس از رسیدن تاریخ شروع آن مجاز نیست.");
    }

    private void ValidateDateRange(DateOnly startDate, DateOnly endDate)
    {
        if (startDate > endDate)
            throw new BusinessException(
                "تاریخ شروع مرخصی نمی‌تواند بعد از تاریخ پایان باشد.");
    }

    private decimal CalculateRequestedDays(DateOnly startDate, DateOnly endDate)
    {
        return endDate.DayNumber - startDate.DayNumber + 1;
    }

    #endregion
}
