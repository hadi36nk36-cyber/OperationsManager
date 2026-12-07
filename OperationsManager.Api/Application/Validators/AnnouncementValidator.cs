using FluentValidation;
using OperationsManager.Api.Application.DTOs.Announcement;

namespace OperationsManager.Api.Application.Validators;

public class AnnouncementValidator : AbstractValidator<AnnouncementDto>
{
    public AnnouncementValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("عنوان اطلاعیه الزامی است.")
            .MaximumLength(150).WithMessage("عنوان اطلاعیه نمی‌تواند بیشتر از ۱۵۰ کاراکتر باشد.");

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("متن اطلاعیه الزامی است.")
            .MaximumLength(2000).WithMessage("متن اطلاعیه نمی‌تواند بیشتر از ۲۰۰۰ کاراکتر باشد.");

        RuleFor(x => x.PublishedById)
            .GreaterThan(0).WithMessage("انتخاب منتشرکننده الزامی است.");
    }
}