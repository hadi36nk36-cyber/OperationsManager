using AutoMapper;
using OperationsManager.Api.Application.DTOs.Meeting;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Api.Application.Services;

public class MeetingService : IMeetingService
{
    private readonly IMeetingRepository _meetingRepo;
    private readonly IMapper _mapper;

    public MeetingService(IMeetingRepository meetingRepo, IMapper mapper)
    {
        _meetingRepo = meetingRepo;
        _mapper = mapper;
    }

    #region CRUD

    public async Task<IEnumerable<MeetingDto>> GetAllAsync(bool isActive)
    {
        var meetings = await _meetingRepo.GetAllAsync(isActive);
        return _mapper.Map<IEnumerable<MeetingDto>>(meetings);
    }

    public async Task<MeetingDto> GetByIdAsync(int id)
    {
        var meeting = await _meetingRepo.GetByIdAsync(id);

        if (meeting == null)
            throw new NotFoundException("جلسه مورد نظر یافت نشد.");

        return _mapper.Map<MeetingDto>(meeting);
    }

    public async Task CreateAsync(MeetingDto dto)
    {
        await ValidateAsync(dto, null);
        ApplyRules(null, dto);

        var meeting = _mapper.Map<Meeting>(dto);

        await _meetingRepo.AddAsync(meeting);
    }

    public async Task UpdateAsync(MeetingDto dto)
    {
        var existing = await _meetingRepo.GetByIdAsync(dto.Id);

        if (existing == null)
            throw new NotFoundException("جلسه مورد نظر یافت نشد.");

        await ValidateAsync(dto, existing.Id);
        ApplyRules(existing, dto);

        _mapper.Map(dto, existing);
        existing.UpdatedAt = DateTime.UtcNow;

        await _meetingRepo.UpdateAsync(existing);
    }

    public async Task DeleteAsync(int id)
    {
        var meeting = await _meetingRepo.GetByIdAsync(id);

        if (meeting == null)
            throw new NotFoundException("جلسه مورد نظر یافت نشد.");

        await _meetingRepo.DeleteAsync(meeting);
    }

    public async Task ActivateAsync(int id)
    {
        var meeting = await _meetingRepo.GetByIdAsync(id);

        if (meeting == null)
            throw new NotFoundException("جلسه مورد نظر یافت نشد.");

        meeting.IsActive = true;
        meeting.UpdatedAt = DateTime.UtcNow;

        await _meetingRepo.UpdateAsync(meeting);
    }

    public async Task DeactivateAsync(int id)
    {
        var meeting = await _meetingRepo.GetByIdAsync(id);

        if (meeting == null)
            throw new NotFoundException("جلسه مورد نظر یافت نشد.");

        meeting.IsActive = false;
        meeting.UpdatedAt = DateTime.UtcNow;

        await _meetingRepo.UpdateAsync(meeting);
    }

    #endregion

    #region Search

    public async Task<IEnumerable<MeetingDto>> SearchByTitleAsync(string title)
    {
        var meetings = await _meetingRepo.SearchByTitleAsync(title);
        return _mapper.Map<IEnumerable<MeetingDto>>(meetings);
    }

    #endregion

    #region Filter

    public async Task<IEnumerable<MeetingDto>> FilterByScheduledAtAsync(DateTime scheduledAt)
    {
        var meetings = await _meetingRepo.FilterByScheduledAtAsync(scheduledAt);
        return _mapper.Map<IEnumerable<MeetingDto>>(meetings);
    }

    public async Task<IEnumerable<MeetingDto>> FilterByCreatedAtAsync(DateTime createdAt)
    {
        var meetings = await _meetingRepo.FilterByCreatedAtAsync(createdAt);
        return _mapper.Map<IEnumerable<MeetingDto>>(meetings);
    }

    public async Task<IEnumerable<MeetingDto>> FilterByUpdatedAtAsync(DateTime updatedAt)
    {
        var meetings = await _meetingRepo.FilterByUpdatedAtAsync(updatedAt);
        return _mapper.Map<IEnumerable<MeetingDto>>(meetings);
    }

    #endregion

    #region Validation

    private async Task ValidateAsync(MeetingDto dto, int? excludedId)
    {
        if (!Enum.IsDefined(typeof(MeetingStatus), dto.MeetingStatus))
            throw new BusinessException("وضعیت جلسه معتبر نیست.");

        if (await _meetingRepo.IsMeetingTimeDuplicateAsync(dto.ScheduledAt, excludedId))
            throw new DuplicateException("در این زمان جلسه دیگری ثبت شده است.");

        if (!await _meetingRepo.IsOrganizerActiveAsync(dto.OrganizerId))
            throw new NotFoundException("برگزارکننده جلسه یافت نشد یا غیرفعال است.");
    }

    #endregion

    #region Rules

    private void ApplyRules(Meeting? existing, MeetingDto dto)
    {
        if (existing == null || existing.ScheduledAt != dto.ScheduledAt)
        {
            if (dto.ScheduledAt <= DateTime.UtcNow)
                throw new OperationNotAllowedException("زمان جلسه نمی‌تواند در گذشته باشد.");
        }

        if (existing != null &&
            (existing.MeetingStatus == MeetingStatus.Completed ||
             existing.MeetingStatus == MeetingStatus.Cancelled) &&
            existing.MeetingStatus != (MeetingStatus)dto.MeetingStatus)
        {
            throw new OperationNotAllowedException("وضعیت جلسه تکمیل‌شده یا لغوشده قابل تغییر نیست.");
        }
    }

    #endregion
}