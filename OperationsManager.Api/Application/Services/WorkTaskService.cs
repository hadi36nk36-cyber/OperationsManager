using AutoMapper;
using OperationsManager.Api.Application.DTOs.WorkTask;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Api.Application.Services;

public class WorkTaskService : IWorkTaskService
{
    private readonly IWorkTaskRepository _workTaskRepo;
    private readonly IMapper _mapper;

    public WorkTaskService(IWorkTaskRepository workTaskRepo, IMapper mapper)
    {
        _workTaskRepo = workTaskRepo;
        _mapper = mapper;
    }

    #region CRUD

    public async Task<List<WorkTaskDto>> GetAllAsync(bool isActive)
    {
        var tasks = await _workTaskRepo.GetAllAsync(isActive);
        return _mapper.Map<List<WorkTaskDto>>(tasks);
    }

    public async Task<int> CreateAsync(WorkTaskDto dto)
    {
        await ValidateAsync(dto);

        var workTask = new WorkTask
        {
            TaskCode = dto.TaskCode,
            Title = dto.Title,
            Description = dto.Description,
            AssigneeId = dto.AssigneeId,
            CreatedById = dto.CreatedById,
            Priority = (TaskPriority)dto.Priority,
            TaskStatus = (TaskStatuss)dto.Status,
            DueDate = dto.DueDate,
            IsActive = true
        };

        await _workTaskRepo.AddAsync(workTask);

        return workTask.Id;
    }

    public async Task UpdateAsync(WorkTaskDto dto, int currentUserId)
    {
        var existing = await _workTaskRepo.GetByIdAsync(dto.Id);

        if (existing == null)
            throw new NotFoundException("وظیفه مورد نظر یافت نشد.");

        await ValidateAsync(dto);
        ApplyRules(existing, dto, currentUserId);

        existing.TaskCode = dto.TaskCode;
        existing.Title = dto.Title;
        existing.Description = dto.Description;
        existing.AssigneeId = dto.AssigneeId;
        existing.Priority = (TaskPriority)dto.Priority;
        existing.TaskStatus = (TaskStatuss)dto.Status;
        existing.DueDate = dto.DueDate;

        if (existing.TaskStatus != TaskStatuss.Done && dto.Status == (int)TaskStatuss.Done)
            existing.CompletedAt = DateTime.UtcNow;

        await _workTaskRepo.UpdateAsync(existing);
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _workTaskRepo.GetByIdAsync(id);

        if (existing == null)
            throw new NotFoundException("وظیفه مورد نظر یافت نشد.");

        await _workTaskRepo.DeleteAsync(id);
    }

    public async Task ActivateAsync(int id)
    {
        var existing = await _workTaskRepo.GetByIdAsync(id);

        if (existing == null)
            throw new NotFoundException("وظیفه مورد نظر یافت نشد.");

        existing.IsActive = true;

        await _workTaskRepo.UpdateAsync(existing);
    }

    public async Task DeactivateAsync(int id)
    {
        var existing = await _workTaskRepo.GetByIdAsync(id);

        if (existing == null)
            throw new NotFoundException("وظیفه مورد نظر یافت نشد.");

        existing.IsActive = false;

        await _workTaskRepo.UpdateAsync(existing);
    }

    #endregion

    #region Search

    public async Task<WorkTaskDto?> SearchByTaskCodeAsync(string taskCode, bool isActive)
    {
        var task = await _workTaskRepo.SearchByTaskCodeAsync(taskCode, isActive);
        return _mapper.Map<WorkTaskDto?>(task);
    }

    public async Task<List<WorkTaskDto>> SearchByTitleAsync(string title, bool isActive)
    {
        var tasks = await _workTaskRepo.SearchByTitleAsync(title, isActive);
        return _mapper.Map<List<WorkTaskDto>>(tasks);
    }

    public async Task<List<WorkTaskDto>> SearchByAssigneeIdAsync(int assigneeId, bool isActive)
    {
        var tasks = await _workTaskRepo.SearchByAssigneeIdAsync(assigneeId, isActive);
        return _mapper.Map<List<WorkTaskDto>>(tasks);
    }

    public async Task<List<WorkTaskDto>> SearchByCreatedByIdAsync(int createdById, bool isActive)
    {
        var tasks = await _workTaskRepo.SearchByCreatedByIdAsync(createdById, isActive);
        return _mapper.Map<List<WorkTaskDto>>(tasks);
    }

    #endregion

    #region Filter

    public async Task<List<WorkTaskDto>> FilterByPriorityAsync(TaskPriority priority, bool isActive)
    {
        var tasks = await _workTaskRepo.FilterByPriorityAsync(priority, isActive);
        return _mapper.Map<List<WorkTaskDto>>(tasks);
    }

    public async Task<List<WorkTaskDto>> FilterByStatusAsync(TaskStatuss status, bool isActive)
    {
        var tasks = await _workTaskRepo.FilterByStatusAsync(status, isActive);
        return _mapper.Map<List<WorkTaskDto>>(tasks);
    }

    public async Task<List<WorkTaskDto>> FilterByCompletedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        var tasks = await _workTaskRepo.FilterByCompletedAtAsync(fromDate, toDate, isActive);
        return _mapper.Map<List<WorkTaskDto>>(tasks);
    }

    public async Task<List<WorkTaskDto>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        var tasks = await _workTaskRepo.FilterByCreatedAtAsync(fromDate, toDate, isActive);
        return _mapper.Map<List<WorkTaskDto>>(tasks);
    }

    public async Task<List<WorkTaskDto>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        var tasks = await _workTaskRepo.FilterByUpdatedAtAsync(fromDate, toDate, isActive);
        return _mapper.Map<List<WorkTaskDto>>(tasks);
    }

    #endregion

    #region Validation

    private async Task ValidateAsync(WorkTaskDto dto)
    {
        if (!Enum.IsDefined(typeof(TaskPriority), dto.Priority))
            throw new BusinessException("اولویت وارد شده معتبر نیست.");

        if (!Enum.IsDefined(typeof(TaskStatuss), dto.Status))
            throw new BusinessException("وضعیت وارد شده معتبر نیست.");

        if (await _workTaskRepo.IsTaskCodeDuplicateAsync(dto.TaskCode, dto.Id == 0 ? null : dto.Id))
            throw new DuplicateException("کد وظیفه وارد شده از قبل وجود دارد.");

        if (dto.AssigneeId.HasValue && !await _workTaskRepo.IsAssigneeActiveAsync(dto.AssigneeId.Value))
            throw new BusinessException("مسئول انجام وظیفه معتبر یا فعال نیست.");

        if (!await _workTaskRepo.IsCreatedByActiveAsync(dto.CreatedById))
            throw new BusinessException("ایجادکننده وظیفه معتبر یا فعال نیست.");
    }

    #endregion

    #region Rules

    private void ApplyRules(WorkTask existing, WorkTaskDto dto, int currentUserId)
    {
        if (existing.TaskStatus == TaskStatuss.Done || existing.TaskStatus == TaskStatuss.Cancelled)
        {
            if (existing.AssigneeId != dto.AssigneeId)
                throw new OperationNotAllowedException("مسئول وظیفه تکمیل‌شده یا لغوشده قابل تغییر نیست.");
        }

        if (dto.Status == (int)TaskStatuss.Done && existing.TaskStatus != TaskStatuss.Done)
        {
            if (existing.TaskStatus != TaskStatuss.InProgress)
                throw new OperationNotAllowedException("برای تکمیل وظیفه، ابتدا باید وضعیت آن InProgress باشد.");

            if (existing.AssigneeId != currentUserId)
                throw new OperationNotAllowedException("فقط مسئول وظیفه اجازه تکمیل آن را دارد.");
        }

        if (existing.DueDate.HasValue && existing.DueDate.Value < DateTime.UtcNow)
            throw new OperationNotAllowedException("مهلت انجام وظیفه به پایان رسیده و امکان تغییر آن وجود ندارد.");
    }

    #endregion
}