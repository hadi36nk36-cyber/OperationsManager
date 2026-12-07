using AutoMapper;
using Moq;
using Xunit;
using OperationsManager.Api.Application.DTOs.Meeting;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Tests.Services;

public class MeetingServiceTests
{
    private readonly Mock<IMeetingRepository> _repoMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly MeetingService _service;

    public MeetingServiceTests()
    {
        _repoMock = new Mock<IMeetingRepository>();
        _mapperMock = new Mock<IMapper>();

        _service = new MeetingService(
            _repoMock.Object,
            _mapperMock.Object);
    }

    private MeetingDto CreateValidDto()
    {
        return new MeetingDto
        {
            Id = 1,
            Title = "جلسه برنامه‌ریزی",
            Description = "بررسی برنامه پروژه",
            OrganizerId = 10,
            ScheduledAt = DateTime.UtcNow.AddDays(2),
            Location = "اتاق جلسات",
            MeetingStatus = (int)MeetingStatus.Scheduled,
            IsActive = true
        };
    }

    private Meeting CreateMeeting()
    {
        return new Meeting
        {
            Id = 1,
            Title = "جلسه برنامه‌ریزی",
            Description = "بررسی برنامه پروژه",
            OrganizerId = 10,
            ScheduledAt = DateTime.UtcNow.AddDays(2),
            Location = "اتاق جلسات",
            MeetingStatus = MeetingStatus.Scheduled,
            IsActive = true
        };
    }

    private void SetupValidReferences(MeetingDto dto, int? excludedId = null)
    {
        _repoMock
            .Setup(r => r.IsMeetingTimeDuplicateAsync(dto.ScheduledAt, excludedId))
            .ReturnsAsync(false);

        _repoMock
            .Setup(r => r.IsOrganizerActiveAsync(dto.OrganizerId))
            .ReturnsAsync(true);
    }

    #region CRUD

    [Fact]
    public async Task CreateAsync_ShouldCreateMeeting_WhenDataIsValid()
    {
        var dto = CreateValidDto();
        var meeting = CreateMeeting();

        SetupValidReferences(dto);

        _mapperMock
            .Setup(m => m.Map<Meeting>(dto))
            .Returns(meeting);

        await _service.CreateAsync(dto);

        _repoMock.Verify(r => r.AddAsync(meeting), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowDuplicateException_WhenMeetingTimeExists()
    {
        var dto = CreateValidDto();

        _repoMock
            .Setup(r => r.IsMeetingTimeDuplicateAsync(dto.ScheduledAt, null))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<DuplicateException>(
            () => _service.CreateAsync(dto));

        _repoMock.Verify(r => r.AddAsync(It.IsAny<Meeting>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowNotFoundException_WhenOrganizerIsInactive()
    {
        var dto = CreateValidDto();

        _repoMock
            .Setup(r => r.IsMeetingTimeDuplicateAsync(dto.ScheduledAt, null))
            .ReturnsAsync(false);

        _repoMock
            .Setup(r => r.IsOrganizerActiveAsync(dto.OrganizerId))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowOperationNotAllowedException_WhenScheduledAtIsInPast()
    {
        var dto = CreateValidDto();
        dto.ScheduledAt = DateTime.UtcNow.AddDays(-1);

        SetupValidReferences(dto);

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnMeeting_WhenMeetingExists()
    {
        var meeting = CreateMeeting();
        var dto = CreateValidDto();

        _repoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(meeting);

        _mapperMock
            .Setup(m => m.Map<MeetingDto>(meeting))
            .Returns(dto);

        var result = await _service.GetByIdAsync(1);

        Assert.Equal(dto, result);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrowNotFoundException_WhenMeetingDoesNotExist()
    {
        _repoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((Meeting?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetByIdAsync(1));
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateMeeting_WhenDataIsValid()
    {
        var meeting = CreateMeeting();
        var dto = CreateValidDto();

        dto.Title = "جلسه جدید";

        SetupValidReferences(dto, meeting.Id);

        _repoMock
            .Setup(r => r.GetByIdAsync(meeting.Id))
            .ReturnsAsync(meeting);

        _mapperMock
        .Setup(m => m.Map(dto, meeting))
        .Callback<MeetingDto, Meeting>((source, destination) =>
        {
            destination.Title = source.Title;
            destination.Description = source.Description;
            destination.OrganizerId = source.OrganizerId;
            destination.ScheduledAt = source.ScheduledAt;
            destination.Location = source.Location;
            destination.MeetingStatus = (MeetingStatus)source.MeetingStatus;
            destination.IsActive = source.IsActive;
        });

        await _service.UpdateAsync(dto);

        Assert.Equal("جلسه جدید", meeting.Title);

        _repoMock.Verify(r => r.UpdateAsync(meeting), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowNotFoundException_WhenMeetingDoesNotExist()
    {
        var dto = CreateValidDto();

        _repoMock
            .Setup(r => r.GetByIdAsync(dto.Id))
            .ReturnsAsync((Meeting?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.UpdateAsync(dto));
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteMeeting_WhenMeetingExists()
    {
        var meeting = CreateMeeting();

        _repoMock
            .Setup(r => r.GetByIdAsync(meeting.Id))
            .ReturnsAsync(meeting);

        await _service.DeleteAsync(meeting.Id);

        _repoMock.Verify(r => r.DeleteAsync(meeting), Times.Once);
    }

    [Fact]
    public async Task ActivateAsync_ShouldActivateMeeting()
    {
        var meeting = CreateMeeting();
        meeting.IsActive = false;

        _repoMock
            .Setup(r => r.GetByIdAsync(meeting.Id))
            .ReturnsAsync(meeting);

        await _service.ActivateAsync(meeting.Id);

        Assert.True(meeting.IsActive);

        _repoMock.Verify(r => r.UpdateAsync(meeting), Times.Once);
    }

    [Fact]
    public async Task DeactivateAsync_ShouldDeactivateMeeting()
    {
        var meeting = CreateMeeting();

        _repoMock
            .Setup(r => r.GetByIdAsync(meeting.Id))
            .ReturnsAsync(meeting);

        await _service.DeactivateAsync(meeting.Id);

        Assert.False(meeting.IsActive);

        _repoMock.Verify(r => r.UpdateAsync(meeting), Times.Once);
    }

    #endregion

    #region Rules

    [Fact]
    public async Task UpdateAsync_ShouldThrowOperationNotAllowedException_WhenCompletedMeetingStatusChanges()
    {
        var meeting = CreateMeeting();
        meeting.MeetingStatus = MeetingStatus.Completed;

        var dto = CreateValidDto();
        dto.MeetingStatus = (int)MeetingStatus.Scheduled;

        _repoMock
            .Setup(r => r.GetByIdAsync(meeting.Id))
            .ReturnsAsync(meeting);

        SetupValidReferences(dto, meeting.Id);

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.UpdateAsync(dto));
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowOperationNotAllowedException_WhenCancelledMeetingStatusChanges()
    {
        var meeting = CreateMeeting();
        meeting.MeetingStatus = MeetingStatus.Cancelled;

        var dto = CreateValidDto();
        dto.MeetingStatus = (int)MeetingStatus.Scheduled;

        _repoMock
            .Setup(r => r.GetByIdAsync(meeting.Id))
            .ReturnsAsync(meeting);

        SetupValidReferences(dto, meeting.Id);

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.UpdateAsync(dto));
    }

    [Fact]
    public async Task UpdateAsync_ShouldAllowEditingTitle_WhenMeetingIsCompleted()
    {
        var meeting = CreateMeeting();
        meeting.MeetingStatus = MeetingStatus.Completed;

        var dto = CreateValidDto();
        dto.MeetingStatus = (int)MeetingStatus.Completed;
        dto.Title = "عنوان ویرایش‌شده";

        SetupValidReferences(dto, meeting.Id);

        _repoMock
            .Setup(r => r.GetByIdAsync(meeting.Id))
            .ReturnsAsync(meeting);

        _mapperMock
            .Setup(m => m.Map(dto, meeting))
            .Callback<MeetingDto, Meeting>((source, destination) =>
            {
                destination.Title = source.Title;
            })
            .Returns(meeting);

        await _service.UpdateAsync(dto);

        Assert.Equal("عنوان ویرایش‌شده", meeting.Title);

        _repoMock.Verify(r => r.UpdateAsync(meeting), Times.Once);
    }

    #endregion
}