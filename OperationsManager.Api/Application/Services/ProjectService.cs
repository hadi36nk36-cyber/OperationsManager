using AutoMapper;
using OperationsManager.Api.Application.DTOs.Project;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Api.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepo;
    private readonly IMapper _mapper;

    public ProjectService(IProjectRepository projectRepo, IMapper mapper)
    {
        _projectRepo = projectRepo;
        _mapper = mapper;
    }

    #region CRUD

    public async Task<List<ProjectDto>> GetAllAsync(bool isActive)
    {
        var projects = await _projectRepo.GetAllAsync(isActive);

        return _mapper.Map<List<ProjectDto>>(projects);
    }

    public async Task<ProjectDto> GetByIdAsync(int id)
    {
        var project = await _projectRepo.GetByIdAsync(id);

        if (project == null)
            throw new NotFoundException("پروژه مورد نظر یافت نشد.");

        return _mapper.Map<ProjectDto>(project);
    }

    public async Task<int> CreateAsync(ProjectDto dto)
    {
        await ValidateAsync(dto, null);

        var endDate = ApplyRules(null, dto);

        var project = new Project
        {
            ProjectCode = dto.ProjectCode,
            Name = dto.Name,
            Description = dto.Description,
            ProjectManagerId = dto.ProjectManagerId,
            ProjectStatus = (ProjectStatus)dto.Status,
            StartDate = dto.StartDate,
            EndDate = endDate,
            IsActive = true
        };

        await _projectRepo.AddAsync(project);

        return project.Id;
    }

    public async Task UpdateAsync(ProjectDto dto)
    {
        var existing = await _projectRepo.GetByIdAsync(dto.Id);

        if (existing == null)
            throw new NotFoundException("پروژه مورد نظر یافت نشد.");

        await ValidateAsync(dto, dto.Id);

        var endDate = ApplyRules(existing, dto);

        existing.ProjectCode = dto.ProjectCode;
        existing.Name = dto.Name;
        existing.Description = dto.Description;
        existing.ProjectManagerId = dto.ProjectManagerId;
        existing.ProjectStatus = (ProjectStatus)dto.Status;
        existing.StartDate = dto.StartDate;
        existing.EndDate = endDate;
        existing.UpdatedAt = DateTime.UtcNow;

        await _projectRepo.UpdateAsync(existing);
    }

    public async Task DeleteAsync(int id)
    {
        var project = await _projectRepo.GetByIdAsync(id);

        if (project == null)
            throw new NotFoundException("پروژه مورد نظر یافت نشد.");

        await _projectRepo.DeleteAsync(id);
    }

    public async Task ActivateAsync(int id)
    {
        var project = await _projectRepo.GetByIdAsync(id);

        if (project == null)
            throw new NotFoundException("پروژه مورد نظر یافت نشد.");

        project.IsActive = true;
        project.UpdatedAt = DateTime.UtcNow;

        await _projectRepo.UpdateAsync(project);
    }

    public async Task DeactivateAsync(int id)
    {
        var project = await _projectRepo.GetByIdAsync(id);

        if (project == null)
            throw new NotFoundException("پروژه مورد نظر یافت نشد.");

        project.IsActive = false;
        project.UpdatedAt = DateTime.UtcNow;

        await _projectRepo.UpdateAsync(project);
    }

    #endregion

    #region Search

    public async Task<ProjectDto?> SearchByProjectCodeAsync(string projectCode, bool isActive)
    {
        var project = await _projectRepo.SearchByProjectCodeAsync(projectCode, isActive);

        return _mapper.Map<ProjectDto?>(project);
    }

    public async Task<List<ProjectDto>> SearchByNameAsync(string name, bool isActive)
    {
        var projects = await _projectRepo.SearchByNameAsync(name, isActive);

        return _mapper.Map<List<ProjectDto>>(projects);
    }

    public async Task<List<ProjectDto>> SearchByProjectManagerIdAsync(int projectManagerId, bool isActive)
    {
        var projects = await _projectRepo.SearchByProjectManagerIdAsync(projectManagerId, isActive);

        return _mapper.Map<List<ProjectDto>>(projects);
    }

    #endregion

    #region Filter

    public async Task<List<ProjectDto>> FilterByStatusAsync(ProjectStatus status, bool isActive)
    {
        var projects = await _projectRepo.FilterByStatusAsync(status, isActive);

        return _mapper.Map<List<ProjectDto>>(projects);
    }

    public async Task<List<ProjectDto>> FilterByStartDateAsync(DateOnly fromDate, DateOnly toDate, bool isActive)
    {
        var projects = await _projectRepo.FilterByStartDateAsync(fromDate, toDate, isActive);

        return _mapper.Map<List<ProjectDto>>(projects);
    }

    public async Task<List<ProjectDto>> FilterByEndDateAsync(DateOnly fromDate, DateOnly toDate, bool isActive)
    {
        var projects = await _projectRepo.FilterByEndDateAsync(fromDate, toDate, isActive);

        return _mapper.Map<List<ProjectDto>>(projects);
    }

    public async Task<List<ProjectDto>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        var projects = await _projectRepo.FilterByCreatedAtAsync(fromDate, toDate, isActive);

        return _mapper.Map<List<ProjectDto>>(projects);
    }

    public async Task<List<ProjectDto>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate, bool isActive)
    {
        var projects = await _projectRepo.FilterByUpdatedAtAsync(fromDate, toDate, isActive);

        return _mapper.Map<List<ProjectDto>>(projects);
    }

    #endregion

    #region Validation

    private async Task ValidateAsync(ProjectDto dto, int? excludedProjectId)
    {
        if (!Enum.IsDefined(typeof(ProjectStatus), dto.Status))
            throw new BusinessException("وضعیت پروژه معتبر نیست.");

        if (await _projectRepo.IsProjectCodeDuplicateAsync(dto.ProjectCode, excludedProjectId))
            throw new DuplicateException("کد پروژه وارد شده تکراری است.");

        if (!await _projectRepo.IsProjectManagerActiveAsync(dto.ProjectManagerId))
            throw new BusinessException("مدیر پروژه معتبر یا فعال نیست.");
    }

    #endregion

    #region Rules

    private DateOnly? ApplyRules(Project? existing, ProjectDto dto)
    {
        var isCompleting = (ProjectStatus)dto.Status == ProjectStatus.Completed &&
                           (existing == null || existing.ProjectStatus != ProjectStatus.Completed);

        var endDate = isCompleting
            ? DateOnly.FromDateTime(DateTime.UtcNow)
            : dto.EndDate;

        // تاریخ شروع باید قبل از تاریخ پایان باشد
        if (endDate.HasValue && dto.StartDate >= endDate.Value)
            throw new OperationNotAllowedException("تاریخ شروع پروژه باید قبل از تاریخ پایان باشد.");

        // پروژه تکمیل‌شده نمی‌تواند دوباره InProgress شود
        if (existing != null &&
            existing.ProjectStatus == ProjectStatus.Completed &&
            (ProjectStatus)dto.Status == ProjectStatus.InProgress)
        {
            throw new OperationNotAllowedException("پروژه تکمیل‌شده نمی‌تواند به وضعیت InProgress بازگردد.");
        }

        return endDate;
    }

    #endregion
}