using FluentValidation;
using OperationsManager.Api.Application.DTOs.Meeting;

namespace OperationsManager.Api.Application.Validators;

public class MeetingValidator : AbstractValidator<MeetingDto>
{
    public MeetingValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("عنوان جلسه الزامی است.")
            .MaximumLength(150).WithMessage("عنوان جلسه نمی‌تواند بیشتر از ۱۵۰ کاراکتر باشد.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("توضیحات نمی‌تواند بیشتر از ۱۰۰۰ کاراکتر باشد.");

        RuleFor(x => x.Location)
            .MaximumLength(200).WithMessage("مکان نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد.");

        RuleFor(x => x.OrganizerId)
            .GreaterThan(0).WithMessage("انتخاب برگزارکننده الزامی است.");

        RuleFor(x => x.ScheduledAt)
            .NotEmpty().WithMessage("زمان برگزاری الزامی است.");
    }
}