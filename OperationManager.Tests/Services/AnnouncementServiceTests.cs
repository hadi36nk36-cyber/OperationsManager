
using AutoMapper;
using Moq;
using Xunit;
using OperationsManager.Api.Application.DTOs.Announcement;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Api.Tests.Services;

public class AnnouncementServiceTests
{
    private readonly Mock<IAnnouncementRepository> _announcementRepoMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly AnnouncementService _service;

    public AnnouncementServiceTests()
    {
        _announcementRepoMock = new Mock<IAnnouncementRepository>();
        _mapperMock = new Mock<IMapper>();

        _service = new AnnouncementService(
            _announcementRepoMock.Object,
            _mapperMock.Object);
    }

    private AnnouncementDto CreateValidDto()
    {
        return new AnnouncementDto
        {
            Id = 1,
            AnnouncementCode = "ANN-001",
            Title = "Test Announcement",
            Content = "Test announcement content",
            PublishedById = 10,
            TargetDepartmentId = 2,
            IsActive = true
        };
    }

    private void SetupValidReferences(AnnouncementDto dto)
    {
        _announcementRepoMock
            .Setup(r => r.IsAnnouncementCodeDuplicateAsync(
                dto.AnnouncementCode,
                It.IsAny<int?>()))
            .ReturnsAsync(false);

        _announcementRepoMock
            .Setup(r => r.IsEmployeeActiveAsync(dto.PublishedById))
            .ReturnsAsync(true);

        if (dto.TargetDepartmentId.HasValue)
        {
            _announcementRepoMock
                .Setup(r => r.IsDepartmentActiveAsync(dto.TargetDepartmentId.Value))
                .ReturnsAsync(true);
        }
    }

    #region CRUD Tests

    [Fact]
    public async Task CreateAsync_ShouldCreateAnnouncement_WhenDataIsValid()
    {
        var dto = CreateValidDto();

        SetupValidReferences(dto);

        _mapperMock
    .Setup(m => m.Map<Announcement>(dto))
    .Returns(() => new Announcement
    {
        AnnouncementCode = dto.AnnouncementCode,
        Title = dto.Title,
        Content = dto.Content,
        PublishedById = dto.PublishedById,
        TargetDepartmentId = dto.TargetDepartmentId
    });

        await _service.CreateAsync(dto);

        _announcementRepoMock.Verify(
            r => r.AddAsync(It.Is<Announcement>(a =>
                a.AnnouncementCode == dto.AnnouncementCode &&
                a.Title == dto.Title &&
                a.PublishedById == dto.PublishedById &&
                a.TargetDepartmentId == dto.TargetDepartmentId &&
                a.IsActive)),
            Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnAnnouncement_WhenItExists()
    {
        var announcement = new Announcement { Id = 1 };
        var dto = CreateValidDto();

        _announcementRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(announcement);

        _mapperMock
            .Setup(m => m.Map<AnnouncementDto>(announcement))
            .Returns(dto);

        var result = await _service.GetByIdAsync(1);

        Assert.Equal(dto, result);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrowNotFound_WhenAnnouncementDoesNotExist()
    {
        _announcementRepoMock
            .Setup(r => r.GetByIdAsync(100))
            .ReturnsAsync((Announcement?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetByIdAsync(100));
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateAnnouncement_WhenDataIsValid()
    {
        var dto = CreateValidDto();

        var existing = new Announcement
        {
            Id = dto.Id,
            AnnouncementCode = "ANN-OLD",
            Title = "Old title",
            Content = "Old content",
            PublishedById = 10,
            TargetDepartmentId = 2
        };

        _announcementRepoMock
            .Setup(r => r.GetByIdAsync(dto.Id))
            .ReturnsAsync(existing);

        SetupValidReferences(dto);

        _mapperMock
    .Setup(m => m.Map(dto, existing))
    .Callback<AnnouncementDto, Announcement>((source, destination) =>
    {
        destination.AnnouncementCode = source.AnnouncementCode;
        destination.Title = source.Title;
        destination.Content = source.Content;
        destination.PublishedById = source.PublishedById;
        destination.TargetDepartmentId = source.TargetDepartmentId;
    })
    .Returns(existing);

        await _service.UpdateAsync(dto);

        _announcementRepoMock.Verify(
            r => r.UpdateAsync(existing),
            Times.Once);

        Assert.Equal(dto.AnnouncementCode, existing.AnnouncementCode);
        Assert.Equal(dto.Title, existing.Title);
        Assert.Equal(dto.Content, existing.Content);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowNotFound_WhenAnnouncementDoesNotExist()
    {
        var dto = CreateValidDto();

        _announcementRepoMock
            .Setup(r => r.GetByIdAsync(dto.Id))
            .ReturnsAsync((Announcement?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.UpdateAsync(dto));
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteAnnouncement_WhenItExists()
    {
        var announcement = new Announcement { Id = 1 };

        _announcementRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(announcement);

        await _service.DeleteAsync(1);

        _announcementRepoMock.Verify(
            r => r.DeleteAsync(announcement),
            Times.Once);
    }

    [Fact]
    public async Task ActivateAsync_ShouldActivateAnnouncement()
    {
        var announcement = new Announcement
        {
            Id = 1,
            IsActive = false
        };

        _announcementRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(announcement);

        await _service.ActivateAsync(1);

        Assert.True(announcement.IsActive);

        _announcementRepoMock.Verify(
            r => r.UpdateAsync(announcement),
            Times.Once);
    }

    [Fact]
    public async Task DeactivateAsync_ShouldDeactivateAnnouncement()
    {
        var announcement = new Announcement
        {
            Id = 1,
            IsActive = true
        };

        _announcementRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(announcement);

        await _service.DeactivateAsync(1);

        Assert.False(announcement.IsActive);

        _announcementRepoMock.Verify(
            r => r.UpdateAsync(announcement),
            Times.Once);
    }

    #endregion

    #region Validation Tests

    [Fact]
    public async Task CreateAsync_ShouldThrowDuplicateException_WhenCodeExists()
    {
        var dto = CreateValidDto();

        _announcementRepoMock
            .Setup(r => r.IsAnnouncementCodeDuplicateAsync(
                dto.AnnouncementCode,
                null))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<DuplicateException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowNotFound_WhenPublisherIsInactive()
    {
        var dto = CreateValidDto();

        _announcementRepoMock
            .Setup(r => r.IsAnnouncementCodeDuplicateAsync(
                dto.AnnouncementCode,
                null))
            .ReturnsAsync(false);

        _announcementRepoMock
            .Setup(r => r.IsEmployeeActiveAsync(dto.PublishedById))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowNotFound_WhenTargetDepartmentIsInactive()
    {
        var dto = CreateValidDto();

        _announcementRepoMock
            .Setup(r => r.IsAnnouncementCodeDuplicateAsync(
                dto.AnnouncementCode,
                null))
            .ReturnsAsync(false);

        _announcementRepoMock
            .Setup(r => r.IsEmployeeActiveAsync(dto.PublishedById))
            .ReturnsAsync(true);

        _announcementRepoMock
            .Setup(r => r.IsDepartmentActiveAsync(dto.TargetDepartmentId!.Value))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_ShouldAllowAnnouncementWithoutTargetDepartment()
    {
        var dto = CreateValidDto();
        dto.TargetDepartmentId = null;

        SetupValidReferences(dto);

        _mapperMock
            .Setup(m => m.Map<Announcement>(dto))
            .Returns(new Announcement());

        await _service.CreateAsync(dto);

        _announcementRepoMock.Verify(
            r => r.AddAsync(It.IsAny<Announcement>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldExcludeCurrentId_WhenCheckingDuplicateCode()
    {
        var dto = CreateValidDto();

        var existing = new Announcement { Id = dto.Id };

        _announcementRepoMock
            .Setup(r => r.GetByIdAsync(dto.Id))
            .ReturnsAsync(existing);

        SetupValidReferences(dto);

        _mapperMock
    .Setup(m => m.Map(dto, existing))
    .Callback<AnnouncementDto, Announcement>((source, destination) =>
    {
        destination.AnnouncementCode = source.AnnouncementCode;
        destination.Title = source.Title;
        destination.Content = source.Content;
        destination.PublishedById = source.PublishedById;
        destination.TargetDepartmentId = source.TargetDepartmentId;
    })
    .Returns(existing);

        await _service.UpdateAsync(dto);

        _announcementRepoMock.Verify(
            r => r.IsAnnouncementCodeDuplicateAsync(dto.AnnouncementCode, dto.Id),
            Times.Once);
    }

    #endregion
}
