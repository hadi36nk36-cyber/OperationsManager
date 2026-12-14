using AutoMapper;
using Moq;
using OperationsManager.Api.Application.DTOs.MeetingAttendee;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;
using Xunit;

namespace OperationsManager.Tests.Services;

public class MeetingAttendeeServiceTests
{
    private readonly Mock<IMeetingAttendeeRepository> _repoMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly MeetingAttendeeService _service;

    public MeetingAttendeeServiceTests()
    {
        _repoMock = new Mock<IMeetingAttendeeRepository>();
        _mapperMock = new Mock<IMapper>();

        _service = new MeetingAttendeeService(
            _repoMock.Object,
            _mapperMock.Object);
    }

    #region Create Tests

    [Fact]
    public async Task CreateAsync_ShouldCreateInvitedAttendee()
    {
        var dto = new MeetingAttendeeDto
        {
            MeetingId = 1,
            EmployeeId = 2,
            IsMandatory = true,
            AttendeeStatus = (int)AttendeeStatus.Accepted
        };

        _repoMock.Setup(r => r.IsEmployeeActiveAsync(2))
            .ReturnsAsync(true);

        _repoMock.Setup(r => r.IsMeetingActiveAsync(1))
            .ReturnsAsync(true);

        _repoMock.Setup(r => r.IsAttendeeDuplicateAsync(1, 2))
            .ReturnsAsync(false);

        await _service.CreateAsync(dto);

        _repoMock.Verify(r => r.AddAsync(
            It.Is<MeetingAttendee>(a =>
                a.MeetingId == 1 &&
                a.EmployeeId == 2 &&
                a.IsMandatory &&
                a.Status == AttendeeStatus.Invited)),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenEmployeeIsNotActive()
    {
        var dto = new MeetingAttendeeDto
        {
            MeetingId = 1,
            EmployeeId = 2
        };

        _repoMock.Setup(r => r.IsEmployeeActiveAsync(2))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.CreateAsync(dto));

        _repoMock.Verify(r => r.AddAsync(It.IsAny<MeetingAttendee>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenMeetingIsNotActive()
    {
        var dto = new MeetingAttendeeDto
        {
            MeetingId = 1,
            EmployeeId = 2
        };

        _repoMock.Setup(r => r.IsEmployeeActiveAsync(2))
            .ReturnsAsync(true);

        _repoMock.Setup(r => r.IsMeetingActiveAsync(1))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.CreateAsync(dto));

        _repoMock.Verify(r => r.AddAsync(It.IsAny<MeetingAttendee>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenAttendeeAlreadyExists()
    {
        var dto = new MeetingAttendeeDto
        {
            MeetingId = 1,
            EmployeeId = 2
        };

        _repoMock.Setup(r => r.IsEmployeeActiveAsync(2))
            .ReturnsAsync(true);

        _repoMock.Setup(r => r.IsMeetingActiveAsync(1))
            .ReturnsAsync(true);

        _repoMock.Setup(r => r.IsAttendeeDuplicateAsync(1, 2))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<DuplicateException>(
            () => _service.CreateAsync(dto));

        _repoMock.Verify(r => r.AddAsync(It.IsAny<MeetingAttendee>()),
            Times.Never);
    }

    #endregion

    #region Accept Tests

    [Fact]
    public async Task AcceptAsync_ShouldAcceptInvitation()
    {
        var attendee = CreateAttendee();

        _repoMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(attendee);

        _repoMock.Setup(r => r.GetEmployeeIdByUserIdAsync(2))
            .ReturnsAsync(2);

        _repoMock.Setup(r => r.IsEmployeeActiveAsync(2))
            .ReturnsAsync(true);

        _repoMock.Setup(r => r.HasEmployeeAnotherMeetingTodayAsync(
                2, 1, attendee.Meeting.ScheduledAt))
            .ReturnsAsync(false);

        await _service.AcceptAsync(1, 2);

        Assert.Equal(AttendeeStatus.Accepted, attendee.Status);

        _repoMock.Verify(r => r.UpdateAsync(attendee), Times.Once);
    }

    [Fact]
    public async Task AcceptAsync_ShouldThrow_WhenAttendeeNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((MeetingAttendee?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.AcceptAsync(1, 2));
    }

    [Fact]
    public async Task AcceptAsync_ShouldThrow_WhenEmployeeIsInactive()
    {
        var attendee = CreateAttendee();

        _repoMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(attendee);

        _repoMock.Setup(r => r.IsEmployeeActiveAsync(2))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.AcceptAsync(1, 2));

        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<MeetingAttendee>()),
            Times.Never);
    }

    [Fact]
    public async Task AcceptAsync_ShouldThrow_WhenMeetingIsCompleted()
    {
        var attendee = CreateAttendee();
        attendee.Meeting.MeetingStatus = MeetingStatus.Completed;

        _repoMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(attendee);

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.AcceptAsync(1, 2));

        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<MeetingAttendee>()),
            Times.Never);
    }

    [Fact]
    public async Task AcceptAsync_ShouldThrow_WhenMeetingIsCancelled()
    {
        var attendee = CreateAttendee();
        attendee.Meeting.MeetingStatus = MeetingStatus.Cancelled;

        _repoMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(attendee);

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.AcceptAsync(1, 2));

        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<MeetingAttendee>()),
            Times.Never);
    }

    [Fact]
    public async Task AcceptAsync_ShouldThrow_WhenEmployeeHasAnotherMeetingToday()
    {
        var attendee = CreateAttendee();

        _repoMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(attendee);

        _repoMock.Setup(r => r.IsEmployeeActiveAsync(2))
            .ReturnsAsync(true);

        _repoMock.Setup(r => r.HasEmployeeAnotherMeetingTodayAsync(
                2, 1, attendee.Meeting.ScheduledAt))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.AcceptAsync(1, 2));

        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<MeetingAttendee>()),
            Times.Never);
    }

    [Fact]
    public async Task AcceptAsync_ShouldThrow_WhenStatusIsNotInvited()
    {
        var attendee = CreateAttendee();
        attendee.Status = AttendeeStatus.Declined;

        _repoMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(attendee);

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.AcceptAsync(1, 2));

        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<MeetingAttendee>()),
            Times.Never);
    }

    #endregion

    #region Decline Tests

    [Fact]
    public async Task DeclineAsync_ShouldDeclineInvitation()
    {
        var attendee = CreateAttendee();

        _repoMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(attendee);

        _repoMock.Setup(r => r.GetEmployeeIdByUserIdAsync(2))
            .ReturnsAsync(2);

        await _service.DeclineAsync(1, 2);

        Assert.Equal(AttendeeStatus.Declined, attendee.Status);

        _repoMock.Verify(r => r.UpdateAsync(attendee), Times.Once);
    }

    [Fact]
    public async Task DeclineAsync_ShouldThrow_WhenStatusIsNotInvited()
    {
        var attendee = CreateAttendee();
        attendee.Status = AttendeeStatus.Accepted;

        _repoMock.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(attendee);

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.DeclineAsync(1, 2));

        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<MeetingAttendee>()),
            Times.Never);
    }

    #endregion

    #region Helper

    private static MeetingAttendee CreateAttendee()
    {
        return new MeetingAttendee
        {
            Id = 1,
            MeetingId = 1,
            EmployeeId = 2,
            IsMandatory = true,
            Status = AttendeeStatus.Invited,
            Meeting = new Meeting
            {
                Id = 1,
                Title = "جلسه تست",
                ScheduledAt = DateTime.UtcNow.AddDays(1),
                MeetingStatus = MeetingStatus.Scheduled,
                IsActive = true
            },
            Employee = new Employee
            {
                Id = 2,
                IsActive = true
            }
        };
    }

    #endregion
}