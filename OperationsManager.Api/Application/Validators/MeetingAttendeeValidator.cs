using FluentValidation;
using OperationsManager.Api.Application.DTOs.MeetingAttendee;

namespace OperationsManager.Api.Application.Validators;

public class MeetingAttendeeValidator : AbstractValidator<MeetingAttendeeDto>
{
    public MeetingAttendeeValidator()
    {
        RuleFor(x => x.MeetingId)
            .GreaterThan(0).WithMessage("انتخاب جلسه الزامی است.");

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("انتخاب شرکت‌کننده الزامی است.");
    }
}