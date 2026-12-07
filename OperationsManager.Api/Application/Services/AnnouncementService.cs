
using AutoMapper;
using OperationsManager.Api.Application.DTOs.Announcement;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Api.Application.Services;

public class AnnouncementService : IAnnouncementService
{
    private readonly IAnnouncementRepository _announcementRepo;
    private readonly IMapper _mapper;

    public AnnouncementService(
        IAnnouncementRepository announcementRepo,
        IMapper mapper)
    {
        _announcementRepo = announcementRepo;
        _mapper = mapper;
    }

    #region CRUD

    public async Task<IEnumerable<AnnouncementDto>> GetAllAsync(bool isActive)
    {
        var announcements = await _announcementRepo.GetAllAsync(isActive);
        return _mapper.Map<IEnumerable<AnnouncementDto>>(announcements);
    }

    public async Task<AnnouncementDto> GetByIdAsync(int id)
    {
        var announcement = await _announcementRepo.GetByIdAsync(id)
            ?? throw new NotFoundException("اطلاعیه مورد نظر یافت نشد.");

        return _mapper.Map<AnnouncementDto>(announcement);
    }

    public async Task CreateAsync(AnnouncementDto dto)
    {
        await ValidateAsync(dto);

        var announcement = _mapper.Map<Announcement>(dto);

        announcement.CreatedAt = DateTime.UtcNow;
        announcement.IsActive = true;

        await _announcementRepo.AddAsync(announcement);
    }

    public async Task UpdateAsync(AnnouncementDto dto)
    {
        var existing = await _announcementRepo.GetByIdAsync(dto.Id)
            ?? throw new NotFoundException("اطلاعیه مورد نظر یافت نشد.");

        await ValidateAsync(dto, dto.Id);

        _mapper.Map(dto, existing);

        existing.UpdatedAt = DateTime.UtcNow;

        await _announcementRepo.UpdateAsync(existing);
    }

    public async Task DeleteAsync(int id)
    {
        var announcement = await _announcementRepo.GetByIdAsync(id)
            ?? throw new NotFoundException("اطلاعیه مورد نظر یافت نشد.");

        await _announcementRepo.DeleteAsync(announcement);
    }

    public async Task ActivateAsync(int id)
    {
        var announcement = await _announcementRepo.GetByIdAsync(id)
            ?? throw new NotFoundException("اطلاعیه مورد نظر یافت نشد.");

        announcement.IsActive = true;
        announcement.UpdatedAt = DateTime.UtcNow;

        await _announcementRepo.UpdateAsync(announcement);
    }

    public async Task DeactivateAsync(int id)
    {
        var announcement = await _announcementRepo.GetByIdAsync(id)
            ?? throw new NotFoundException("اطلاعیه مورد نظر یافت نشد.");

        announcement.IsActive = false;
        announcement.UpdatedAt = DateTime.UtcNow;

        await _announcementRepo.UpdateAsync(announcement);
    }

    #endregion

    #region Search

    public async Task<IEnumerable<AnnouncementDto>> SearchByAnnouncementCodeAsync(string announcementCode)
    {
        var announcements = await _announcementRepo.SearchByAnnouncementCodeAsync(announcementCode);
        return _mapper.Map<IEnumerable<AnnouncementDto>>(announcements);
    }

    public async Task<IEnumerable<AnnouncementDto>> SearchByTitleAsync(string title)
    {
        var announcements = await _announcementRepo.SearchByTitleAsync(title);
        return _mapper.Map<IEnumerable<AnnouncementDto>>(announcements);
    }

    #endregion

    #region Filter

    public async Task<IEnumerable<AnnouncementDto>> FilterByTargetDepartmentIdAsync(int? departmentId)
    {
        var announcements = await _announcementRepo.FilterByTargetDepartmentIdAsync(departmentId);
        return _mapper.Map<IEnumerable<AnnouncementDto>>(announcements);
    }

    public async Task<IEnumerable<AnnouncementDto>> FilterByDepartmentIdAsync(int departmentId)
    {
        var announcements = await _announcementRepo.FilterByDepartmentIdAsync(departmentId);
        return _mapper.Map<IEnumerable<AnnouncementDto>>(announcements);
    }

    public async Task<IEnumerable<AnnouncementDto>> FilterByCreatedAtAsync(DateTime startDate, DateTime endDate)
    {
        var announcements = await _announcementRepo.FilterByCreatedAtAsync(startDate, endDate);
        return _mapper.Map<IEnumerable<AnnouncementDto>>(announcements);
    }

    public async Task<IEnumerable<AnnouncementDto>> FilterByUpdatedAtAsync(DateTime startDate, DateTime endDate)
    {
        var announcements = await _announcementRepo.FilterByUpdatedAtAsync(startDate, endDate);
        return _mapper.Map<IEnumerable<AnnouncementDto>>(announcements);
    }

    #endregion

    #region Validation

    private async Task ValidateAsync(AnnouncementDto dto, int? excludedId = null)
    {
        if (await _announcementRepo.IsAnnouncementCodeDuplicateAsync(dto.AnnouncementCode, excludedId))
            throw new DuplicateException("کد اطلاعیه تکراری است.");

        if (!await _announcementRepo.IsEmployeeActiveAsync(dto.PublishedById))
            throw new NotFoundException("کارمند منتشرکننده وجود ندارد یا غیرفعال است.");

        if (dto.TargetDepartmentId.HasValue &&
            !await _announcementRepo.IsDepartmentActiveAsync(dto.TargetDepartmentId.Value))
        {
            throw new NotFoundException("دپارتمان هدف وجود ندارد یا غیرفعال است.");
        }
    }

    #endregion

    #region Rules

    #endregion
}
