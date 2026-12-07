using FluentValidation;
using OperationsManager.Api.Application.DTOs.Department;

namespace OperationsManager.Api.Application.Validators;

public class DepartmentValidator : AbstractValidator<DepartmentDto>
{
    public DepartmentValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("نام دپارتمان الزامی است.")
            .MaximumLength(100).WithMessage("نام دپارتمان نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("توضیحات نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد.");
    }
}