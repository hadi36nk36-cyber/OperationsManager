using AutoMapper;
using Moq;
using Xunit;
using OperationsManager.Api.Application.DTOs.WorkTask;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Tests.Services;

public class WorkTaskServiceTests
{
    private readonly Mock<IWorkTaskRepository> _workTaskRepo;
    private readonly Mock<IMapper> _mapper;
    private readonly WorkTaskService _service;

    public WorkTaskServiceTests()
    {
        _workTaskRepo = new Mock<IWorkTaskRepository>();
        _mapper = new Mock<IMapper>();

        _service = new WorkTaskService(_workTaskRepo.Object, _mapper.Object);
    }

    private WorkTaskDto GetValidDto()
    {
        return new WorkTaskDto
        {
            Id = 1,
            TaskCode = "TASK001",
            Title = "Test Task",
            Description = "Test Description",
            AssigneeId = 10,
            CreatedById = 20,
            Priority = (int)Enum.GetValues<TaskPriority>()[0],
            Status = (int)TaskStatuss.InProgress,
            DueDate = DateTime.UtcNow.AddDays(5)
        };
    }

    private WorkTask GetExistingTask()
    {
        return new WorkTask
        {
            Id = 1,
            TaskCode = "TASK001",
            Title = "Test Task",
            AssigneeId = 10,
            CreatedById = 20,
            Priority = (TaskPriority)Enum.GetValues<TaskPriority>()[0],
            TaskStatus = TaskStatuss.InProgress,
            DueDate = DateTime.UtcNow.AddDays(5),
            IsActive = true
        };
    }

    private void SetupValidations()
    {
        _workTaskRepo.Setup(r => r.IsTaskCodeDuplicateAsync(It.IsAny<string>(), It.IsAny<int?>())).ReturnsAsync(false);
        _workTaskRepo.Setup(r => r.IsAssigneeActiveAsync(It.IsAny<int>())).ReturnsAsync(true);
        _workTaskRepo.Setup(r => r.IsCreatedByActiveAsync(It.IsAny<int>())).ReturnsAsync(true);
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateTaskCode_ShouldThrowDuplicateException()
    {
        var dto = GetValidDto();
        dto.Id = 0;

        _workTaskRepo.Setup(r => r.IsTaskCodeDuplicateAsync(dto.TaskCode, null))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<DuplicateException>(() => _service.CreateAsync(dto));

        _workTaskRepo.Verify(r => r.AddAsync(It.IsAny<WorkTask>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WithNonexistentTask_ShouldThrowNotFoundException()
    {
        _workTaskRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((WorkTask?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateAsync(GetValidDto(), 10));

        _workTaskRepo.Verify(r => r.UpdateAsync(It.IsAny<WorkTask>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_FromTodoDirectlyToDone_ShouldThrowOperationNotAllowedException()
    {
        var existing = GetExistingTask();
        existing.TaskStatus = TaskStatuss.Todo;

        var dto = GetValidDto();
        dto.Status = (int)TaskStatuss.Done;

        SetupValidations();

        _workTaskRepo
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(existing);

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.UpdateAsync(dto, 10));

        _workTaskRepo.Verify(
            r => r.UpdateAsync(It.IsAny<WorkTask>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_BySomeoneOtherThanAssigneeToDone_ShouldThrowOperationNotAllowedException()
    {
        var existing = GetExistingTask();

        var dto = GetValidDto();
        dto.Status = (int)TaskStatuss.Done;

        SetupValidations();

        _workTaskRepo
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(existing);

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.UpdateAsync(dto, 99));

        _workTaskRepo.Verify(
            r => r.UpdateAsync(It.IsAny<WorkTask>()),
            Times.Never);
    }



    [Fact]
public async Task UpdateAsync_WithExpiredDueDate_ShouldThrowOperationNotAllowedException()
{
    var existing = GetExistingTask();
    existing.DueDate = DateTime.UtcNow.AddDays(-1);

    var dto = GetValidDto();

    SetupValidations();

    _workTaskRepo
        .Setup(r => r.GetByIdAsync(1))
        .ReturnsAsync(existing);

    await Assert.ThrowsAsync<OperationNotAllowedException>(
        () => _service.UpdateAsync(dto, 10));

    _workTaskRepo.Verify(
        r => r.UpdateAsync(It.IsAny<WorkTask>()),
        Times.Never);
}

    [Theory]
    [InlineData(TaskStatuss.Done)]
    [InlineData(TaskStatuss.Cancelled)]
    public async Task UpdateAsync_WhenTaskIsDoneOrCancelled_ShouldNotAllowAssigneeChange(
    TaskStatuss status)
    {
        var existing = GetExistingTask();
        existing.TaskStatus = status;

        var dto = GetValidDto();
        dto.AssigneeId = 99;

        SetupValidations();

        _workTaskRepo
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(existing);

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.UpdateAsync(dto, 10));

        _workTaskRepo.Verify(
            r => r.UpdateAsync(It.IsAny<WorkTask>()),
            Times.Never);
    }
}