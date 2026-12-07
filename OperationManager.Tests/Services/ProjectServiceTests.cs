using AutoMapper;
using Moq;
using OperationsManager.Api.Application.DTOs.Project;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;
using Xunit;

namespace OperationsManager.Tests.Services;

public class ProjectServiceTests
{
    private readonly Mock<IProjectRepository> _projectRepoMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly ProjectService _service;

    public ProjectServiceTests()
    {
        _projectRepoMock = new Mock<IProjectRepository>();
        _mapperMock = new Mock<IMapper>();

        _service = new ProjectService(
            _projectRepoMock.Object,
            _mapperMock.Object);
    }

    private ProjectDto GetValidDto()
    {
        return new ProjectDto
        {
            Id = 0,
            ProjectCode = "PRJ-001",
            Name = "Test Project",
            Description = "Test Description",
            ProjectManagerId = 1,
            Status = (int)ProjectStatus.NotStarted,
            StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
            EndDate = null,
            IsActive = true
        };
    }

    private Project GetValidProject()
    {
        return new Project
        {
            Id = 1,
            ProjectCode = "PRJ-001",
            Name = "Test Project",
            Description = "Test Description",
            ProjectManagerId = 1,
            ProjectStatus = ProjectStatus.NotStarted,
            StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
            EndDate = null,
            IsActive = true
        };
    }

    private void SetupValidValidation()
    {
        _projectRepoMock
            .Setup(r => r.IsProjectCodeDuplicateAsync(
                It.IsAny<string>(),
                It.IsAny<int?>()))
            .ReturnsAsync(false);

        _projectRepoMock
            .Setup(r => r.IsProjectManagerActiveAsync(It.IsAny<int>()))
            .ReturnsAsync(true);
    }

    #region CRUD

    [Fact]
    public async Task CreateAsync_WithValidData_ShouldCreateProject()
    {
        var dto = GetValidDto();

        SetupValidValidation();

        Project? createdProject = null;

        _projectRepoMock
            .Setup(r => r.AddAsync(It.IsAny<Project>()))
            .Callback<Project>(p =>
            {
                p.Id = 10;
                createdProject = p;
            })
            .Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(dto);

        Assert.Equal(10, result);
        Assert.NotNull(createdProject);
        Assert.Equal("PRJ-001", createdProject.ProjectCode);
        Assert.Equal(ProjectStatus.NotStarted, createdProject.ProjectStatus);

        _projectRepoMock.Verify(
            r => r.AddAsync(It.IsAny<Project>()),
            Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WhenProjectExists_ShouldReturnProjectDto()
    {
        var project = GetValidProject();
        var expectedDto = GetValidDto();

        _projectRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(project);

        _mapperMock
            .Setup(m => m.Map<ProjectDto>(project))
            .Returns(expectedDto);

        var result = await _service.GetByIdAsync(1);

        Assert.Equal(expectedDto.ProjectCode, result.ProjectCode);
    }

    [Fact]
    public async Task GetByIdAsync_WhenProjectDoesNotExist_ShouldThrowNotFoundException()
    {
        _projectRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((Project?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetByIdAsync(1));
    }

    [Fact]
    public async Task UpdateAsync_WithValidData_ShouldUpdateProject()
    {
        var project = GetValidProject();
        var dto = GetValidDto();

        dto.Id = 1;
        dto.Name = "Updated Project";

        SetupValidValidation();

        _projectRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(project);

        await _service.UpdateAsync(dto);

        Assert.Equal("Updated Project", project.Name);

        _projectRepoMock.Verify(
            r => r.UpdateAsync(project),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenProjectExists_ShouldDeleteProject()
    {
        var project = GetValidProject();

        _projectRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(project);

        await _service.DeleteAsync(1);

        _projectRepoMock.Verify(
            r => r.DeleteAsync(1),
            Times.Once);
    }

    [Fact]
    public async Task ActivateAsync_ShouldActivateProject()
    {
        var project = GetValidProject();
        project.IsActive = false;

        _projectRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(project);

        await _service.ActivateAsync(1);

        Assert.True(project.IsActive);

        _projectRepoMock.Verify(
            r => r.UpdateAsync(project),
            Times.Once);
    }

    [Fact]
    public async Task DeactivateAsync_ShouldDeactivateProject()
    {
        var project = GetValidProject();

        _projectRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(project);

        await _service.DeactivateAsync(1);

        Assert.False(project.IsActive);

        _projectRepoMock.Verify(
            r => r.UpdateAsync(project),
            Times.Once);
    }

    #endregion

    #region Validation

    [Fact]
    public async Task CreateAsync_WithDuplicateProjectCode_ShouldThrowDuplicateException()
    {
        var dto = GetValidDto();

        _projectRepoMock
            .Setup(r => r.IsProjectCodeDuplicateAsync(
                dto.ProjectCode,
                null))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<DuplicateException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_WithInactiveProjectManager_ShouldThrowBusinessException()
    {
        var dto = GetValidDto();

        _projectRepoMock
            .Setup(r => r.IsProjectCodeDuplicateAsync(
                It.IsAny<string>(),
                It.IsAny<int?>()))
            .ReturnsAsync(false);

        _projectRepoMock
            .Setup(r => r.IsProjectManagerActiveAsync(dto.ProjectManagerId))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<BusinessException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_WithInvalidStatus_ShouldThrowBusinessException()
    {
        var dto = GetValidDto();
        dto.Status = 100;

        await Assert.ThrowsAsync<BusinessException>(
            () => _service.CreateAsync(dto));
    }

    #endregion

    #region Rules

    [Fact]
    public async Task CreateAsync_WhenStartDateIsNotBeforeEndDate_ShouldThrowOperationNotAllowedException()
    {
        var dto = GetValidDto();

        dto.StartDate = new DateOnly(2026, 12, 10);
        dto.EndDate = new DateOnly(2026, 12, 10);

        SetupValidValidation();

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_WhenProjectIsCompleted_ShouldSetEndDateAutomatically()
    {
        var dto = GetValidDto();

        dto.Status = (int)ProjectStatus.Completed;
        dto.StartDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-5));
        dto.EndDate = null;

        SetupValidValidation();

        Project? createdProject = null;

        _projectRepoMock
            .Setup(r => r.AddAsync(It.IsAny<Project>()))
            .Callback<Project>(p => createdProject = p)
            .Returns(Task.CompletedTask);

        await _service.CreateAsync(dto);

        Assert.NotNull(createdProject);
        Assert.Equal(
            DateOnly.FromDateTime(DateTime.UtcNow),
            createdProject.EndDate);
    }

    [Fact]
    public async Task UpdateAsync_WhenProjectBecomesCompleted_ShouldSetEndDateAutomatically()
    {
        var project = GetValidProject();
        var dto = GetValidDto();

        dto.Id = 1;
        dto.Status = (int)ProjectStatus.Completed;
        dto.StartDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-5));
        dto.EndDate = null;

        _projectRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(project);

        SetupValidValidation();

        await _service.UpdateAsync(dto);

        Assert.Equal(ProjectStatus.Completed, project.ProjectStatus);

        Assert.Equal(
            DateOnly.FromDateTime(DateTime.UtcNow),
            project.EndDate);

        _projectRepoMock.Verify(
            r => r.UpdateAsync(project),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenCompletedProjectBecomesInProgress_ShouldThrowOperationNotAllowedException()
    {
        var project = GetValidProject();

        project.ProjectStatus = ProjectStatus.Completed;
        project.EndDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1));

        var dto = GetValidDto();

        dto.Id = 1;
        dto.Status = (int)ProjectStatus.InProgress;
        dto.StartDate = project.StartDate;
        dto.EndDate = project.EndDate;

        _projectRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(project);

        SetupValidValidation();

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.UpdateAsync(dto));

        _projectRepoMock.Verify(
            r => r.UpdateAsync(It.IsAny<Project>()),
            Times.Never);
    }

    #endregion
}