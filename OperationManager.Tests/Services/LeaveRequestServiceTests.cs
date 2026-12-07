using AutoMapper;
using Moq;
using Xunit;

using OperationsManager.Api.Application.DTOs.LeaveRequest;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Tests.Services;

public class LeaveRequestServiceTests
{
    private readonly Mock<ILeaveRequestRepository> _leaveRequestRepo;
    private readonly Mock<IEmployeeRepository> _employeeRepo;
    private readonly Mock<IMapper> _mapper;

    private readonly LeaveRequestService _service;

    public LeaveRequestServiceTests()
    {
        _leaveRequestRepo = new Mock<ILeaveRequestRepository>();
        _employeeRepo = new Mock<IEmployeeRepository>();
        _mapper = new Mock<IMapper>();

        _service = new LeaveRequestService(
            _leaveRequestRepo.Object,
            _employeeRepo.Object,
            _mapper.Object);
    }

    private LeaveRequest CreateRequest(
        LeaveStatus status = LeaveStatus.Pending,
        int employeeId = 1,
        DateOnly? startDate = null,
        DateOnly? endDate = null)
    {
        return new LeaveRequest
        {
            Id = 1,
            RequestCode = "LR-001",
            EmployeeId = employeeId,
            LeaveStatus = status,
            StartDate = startDate ?? DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5)),
            EndDate = endDate ?? DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7))
        };
    }

    private Employee CreateEmployee(
        int id = 1,
        decimal leaveBalance = 20)
    {
        return new Employee
        {
            Id = id,
            LeaveBalance = leaveBalance,
            IsActive = true
        };
    }

    #region CRUD

    [Fact]
    public async Task GetByIdAsync_WhenRequestDoesNotExist_ShouldThrowNotFoundException()
    {
        _leaveRequestRepo
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((LeaveRequest?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetByIdAsync(1));
    }

    [Fact]
    public async Task CreateAsync_WhenRequestCodeIsDuplicate_ShouldThrowDuplicateException()
    {
        var dto = new LeaveRequestDto
        {
            RequestCode = "LR-001",
            StartDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5)),
            EndDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7))
        };

        _leaveRequestRepo
            .Setup(r => r.IsRequestCodeDuplicateAsync("LR-001", null))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<DuplicateException>(
            () => _service.CreateAsync(dto, 1));

        _leaveRequestRepo.Verify(
            r => r.AddAsync(It.IsAny<LeaveRequest>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenEmployeeIsActive_ShouldCreatePendingRequest()
    {
        var dto = new LeaveRequestDto
        {
            RequestCode = "LR-001",
            StartDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5)),
            EndDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7))
        };

        var mappedRequest = CreateRequest();

        _leaveRequestRepo
            .Setup(r => r.IsRequestCodeDuplicateAsync("LR-001", null))
            .ReturnsAsync(false);

        _leaveRequestRepo
            .Setup(r => r.IsEmployeeActiveAsync(1))
            .ReturnsAsync(true);

        _leaveRequestRepo
            .Setup(r => r.GetEmployeeLeaveBalanceAsync(1))
            .ReturnsAsync(20m);

        _leaveRequestRepo
            .Setup(r => r.IsLeavePeriodOverlappingAsync(
                1,
                dto.StartDate,
                dto.EndDate,
                It.IsAny<List<LeaveStatus>>(),
                null))
            .ReturnsAsync(false);

        _mapper
            .Setup(m => m.Map<LeaveRequest>(dto))
            .Returns(mappedRequest);

        await _service.CreateAsync(dto, 1);

        _leaveRequestRepo.Verify(
            r => r.AddAsync(It.Is<LeaveRequest>(request =>
                request.EmployeeId == 1 &&
                request.LeaveStatus == LeaveStatus.Pending &&
                request.ReviewerId == null)),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenDateRangeIsInvalid_ShouldThrowBusinessException()
    {
        var dto = new LeaveRequestDto
        {
            RequestCode = "LR-001",
            StartDate = new DateOnly(2026, 12, 10),
            EndDate = new DateOnly(2026, 12, 5)
        };

        await Assert.ThrowsAsync<BusinessException>(
            () => _service.CreateAsync(dto, 1));

        _leaveRequestRepo.Verify(
            r => r.AddAsync(It.IsAny<LeaveRequest>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenLeaveBalanceIsInsufficient_ShouldThrowOperationNotAllowedException()
    {
        var dto = new LeaveRequestDto
        {
            RequestCode = "LR-001",
            StartDate = new DateOnly(2026, 12, 10),
            EndDate = new DateOnly(2026, 12, 15)
        };

        _leaveRequestRepo
            .Setup(r => r.IsRequestCodeDuplicateAsync("LR-001", null))
            .ReturnsAsync(false);

        _leaveRequestRepo
            .Setup(r => r.IsEmployeeActiveAsync(1))
            .ReturnsAsync(true);

        _leaveRequestRepo
            .Setup(r => r.GetEmployeeLeaveBalanceAsync(1))
            .ReturnsAsync(2m);

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.CreateAsync(dto, 1));

        _leaveRequestRepo.Verify(
            r => r.AddAsync(It.IsAny<LeaveRequest>()),
            Times.Never);
    }

    #endregion

    #region Rules

    [Fact]
    public async Task AcceptAsync_WhenRequestIsPending_ShouldDeductLeaveBalance()
    {
        var request = CreateRequest();
        var employee = CreateEmployee(1, 20);

        _leaveRequestRepo
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(request);

        _leaveRequestRepo
            .Setup(r => r.IsEmployeeActiveAsync(2))
            .ReturnsAsync(true);

        _employeeRepo
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(employee);

        await _service.AcceptAsync(1, 2);

        Assert.Equal(17, employee.LeaveBalance);
        Assert.Equal(LeaveStatus.Approved, request.LeaveStatus);
        Assert.Equal(2, request.ReviewerId);

        _employeeRepo.Verify(
            r => r.UpdateAsync(employee),
            Times.Once);

        _leaveRequestRepo.Verify(
            r => r.UpdateAsync(request),
            Times.Once);
    }

    [Fact]
    public async Task AcceptAsync_WhenRequestIsNotPending_ShouldThrowOperationNotAllowedException()
    {
        var request = CreateRequest(LeaveStatus.Approved);

        _leaveRequestRepo
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(request);

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.AcceptAsync(1, 2));

        _employeeRepo.Verify(
            r => r.UpdateAsync(It.IsAny<Employee>()),
            Times.Never);
    }

    [Fact]
    public async Task AcceptAsync_WhenBalanceIsInsufficient_ShouldThrowOperationNotAllowedException()
    {
        var request = CreateRequest();
        var employee = CreateEmployee(1, 1);

        _leaveRequestRepo
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(request);

        _leaveRequestRepo
            .Setup(r => r.IsEmployeeActiveAsync(2))
            .ReturnsAsync(true);

        _employeeRepo
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(employee);

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.AcceptAsync(1, 2));

        _employeeRepo.Verify(
            r => r.UpdateAsync(It.IsAny<Employee>()),
            Times.Never);

        _leaveRequestRepo.Verify(
            r => r.UpdateAsync(It.IsAny<LeaveRequest>()),
            Times.Never);
    }

    [Fact]
    public async Task RejectAsync_WhenRequestIsPending_ShouldChangeStatusAndReviewer()
    {
        var request = CreateRequest();

        _leaveRequestRepo
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(request);

        _leaveRequestRepo
            .Setup(r => r.IsEmployeeActiveAsync(2))
            .ReturnsAsync(true);

        await _service.RejectAsync(1, 2, "دلیل رد درخواست");

        Assert.Equal(LeaveStatus.Rejected, request.LeaveStatus);
        Assert.Equal(2, request.ReviewerId);
        Assert.Equal("دلیل رد درخواست", request.RejectionReason);

        _leaveRequestRepo.Verify(
            r => r.UpdateAsync(request),
            Times.Once);
    }

    [Fact]
    public async Task CancelAsync_WhenRequestIsPendingAndBeforeStartDate_ShouldCancelRequest()
    {
        var request = CreateRequest(
            LeaveStatus.Pending,
            1,
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5)),
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)));

        _leaveRequestRepo
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(request);

        await _service.CancelAsync(1, 1);

        Assert.Equal(LeaveStatus.Cancelled, request.LeaveStatus);

        _leaveRequestRepo.Verify(
            r => r.UpdateAsync(request),
            Times.Once);
    }

    [Fact]
    public async Task CancelAsync_WhenStartDateHasArrived_ShouldThrowOperationNotAllowedException()
    {
        var request = CreateRequest(
            LeaveStatus.Pending,
            1,
            DateOnly.FromDateTime(DateTime.UtcNow),
            DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2)));

        _leaveRequestRepo
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(request);

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.CancelAsync(1, 1));

        _leaveRequestRepo.Verify(
            r => r.UpdateAsync(It.IsAny<LeaveRequest>()),
            Times.Never);
    }

    [Fact]
    public async Task CancelAsync_WhenAnotherEmployeeTriesToCancel_ShouldThrowOperationNotAllowedException()
    {
        var request = CreateRequest();

        _leaveRequestRepo
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(request);

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.CancelAsync(1, 2));

        _leaveRequestRepo.Verify(
            r => r.UpdateAsync(It.IsAny<LeaveRequest>()),
            Times.Never);
    }

    #endregion
}