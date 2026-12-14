using AutoMapper;
using OperationsManager.Api.Application.DTOs.MeetingAttendee;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Api.Application.Services;

public class MeetingAttendeeService : IMeetingAttendeeService
{
    private readonly IMeetingAttendeeRepository _attendeeRepo;
    private readonly IMapper _mapper;

    public MeetingAttendeeService(
        IMeetingAttendeeRepository attendeeRepo,
        IMapper mapper)
    {
        _attendeeRepo = attendeeRepo;
        _mapper = mapper;
    }

    #region CRUD

    public async Task<List<MeetingAttendeeDto>> GetAllAsync()
    {
        var attendees = await _attendeeRepo.GetAllAsync();

        return _mapper.Map<List<MeetingAttendeeDto>>(attendees);
    }

    public async Task<MeetingAttendeeDto> GetByIdAsync(int id)
    {
        var attendee = await _attendeeRepo.GetByIdAsync(id);

        if (attendee == null)
            throw new NotFoundException("شرکت‌کننده مورد نظر یافت نشد.");

        return _mapper.Map<MeetingAttendeeDto>(attendee);
    }

    public async Task CreateAsync(MeetingAttendeeDto dto)
    {
        await ValidateAsync(dto);

        var attendee = new MeetingAttendee
        {
            MeetingId = dto.MeetingId,
            EmployeeId = dto.EmployeeId,
            IsMandatory = dto.IsMandatory,
            Status = AttendeeStatus.Invited
        };

        await _attendeeRepo.AddAsync(attendee);
    }

    public async Task DeleteAsync(int id)
    {
        var attendee = await _attendeeRepo.GetByIdAsync(id);

        if (attendee == null)
            throw new NotFoundException("شرکت‌کننده مورد نظر یافت نشد.");

        await _attendeeRepo.DeleteAsync(attendee);
    }

    #endregion

    #region Filter

    public async Task<List<MeetingAttendeeDto>> GetByMeetingIdAsync(int meetingId)
    {
        var attendees = await _attendeeRepo.GetByMeetingIdAsync(meetingId);

        return _mapper.Map<List<MeetingAttendeeDto>>(attendees);
    }

    #endregion

    #region Validation

    private async Task ValidateAsync(MeetingAttendeeDto dto)
    {
        if (!await _attendeeRepo.IsEmployeeActiveAsync(dto.EmployeeId))
            throw new NotFoundException("کارمند فعال مورد نظر یافت نشد.");

        if (!await _attendeeRepo.IsMeetingActiveAsync(dto.MeetingId))
            throw new NotFoundException("جلسه فعال مورد نظر یافت نشد.");

        if (await _attendeeRepo.IsAttendeeDuplicateAsync(
                dto.MeetingId, dto.EmployeeId))
        {
            throw new DuplicateException(
                "این کارمند قبلاً به جلسه اضافه شده است.");
        }
    }

    #endregion

    #region Rules

    private async Task<MeetingAttendee> GetOwnedAttendeeAsync(
        int id,
        int currentUserId)
    {
        var attendee = await _attendeeRepo.GetByIdAsync(id);

        if (attendee == null)
            throw new NotFoundException("شرکت‌کننده مورد نظر یافت نشد.");

        var employeeId =
            await _attendeeRepo.GetEmployeeIdByUserIdAsync(currentUserId);

        if (employeeId == null || attendee.EmployeeId != employeeId.Value)
            throw new OperationNotAllowedException(
                "شما مجاز به پاسخ‌گویی به دعوت‌نامه این کارمند نیستید.");

        return attendee;
    }

    public async Task AcceptAsync(int id, int currentUserId)
    {
        var attendee = await GetOwnedAttendeeAsync(id, currentUserId);

        if (attendee.Status != AttendeeStatus.Invited)
            throw new OperationNotAllowedException(
                "فقط دعوت‌نامه‌های در انتظار پاسخ قابل پذیرش هستند.");

        if (!await _attendeeRepo.IsEmployeeActiveAsync(attendee.EmployeeId))
            throw new OperationNotAllowedException(
                "کارمند غیرفعال نمی‌تواند دعوت‌نامه را بپذیرد.");

        if (!attendee.Meeting.IsActive ||
            attendee.Meeting.MeetingStatus != MeetingStatus.Scheduled)
        {
            throw new OperationNotAllowedException(
                "پذیرش دعوت‌نامه برای جلسه تکمیل‌شده یا لغوشده مجاز نیست.");
        }

        if (await _attendeeRepo.HasEmployeeAnotherMeetingTodayAsync(
                attendee.EmployeeId,
                attendee.MeetingId,
                attendee.Meeting.ScheduledAt))
        {
            throw new OperationNotAllowedException(
                "کارمند در این روز جلسه دیگری را پذیرفته است.");
        }

        attendee.Status = AttendeeStatus.Accepted;
        attendee.UpdatedAt = DateTime.UtcNow;

        await _attendeeRepo.UpdateAsync(attendee);
    }

    public async Task DeclineAsync(int id, int currentUserId)
    {
        var attendee = await GetOwnedAttendeeAsync(id, currentUserId);

        if (attendee.Status != AttendeeStatus.Invited)
            throw new OperationNotAllowedException(
                "فقط دعوت‌نامه‌های در انتظار پاسخ قابل رد کردن هستند.");

        attendee.Status = AttendeeStatus.Declined;
        attendee.UpdatedAt = DateTime.UtcNow;

        await _attendeeRepo.UpdateAsync(attendee);
    }

    #endregion
}