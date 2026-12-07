using FluentValidation;
using OperationsManager.Api.Application.DTOs.Position;

namespace OperationsManager.Api.Application.Validators;

public class PositionValidator : AbstractValidator<PositionDto>
{
    public PositionValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("عنوان شغلی الزامی است.")
            .MaximumLength(100).WithMessage("عنوان شغلی نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("توضیحات نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد.");

        RuleFor(x => x.DepartmentId)
            .GreaterThan(0).WithMessage("انتخاب دپارتمان الزامی است.");
    }
}