using FluentValidation;
using OperationsManager.Api.Application.DTOs.Project;

namespace OperationsManager.Api.Application.Validators;

public class ProjectValidator : AbstractValidator<ProjectDto>
{
    public ProjectValidator()
    {
        RuleFor(x => x.ProjectCode)
            .NotEmpty().WithMessage("کد پروژه الزامی است.")
            .MaximumLength(20).WithMessage("کد پروژه نمی‌تواند بیشتر از ۲۰ کاراکتر باشد.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("نام پروژه الزامی است.")
            .MaximumLength(150).WithMessage("نام پروژه نمی‌تواند بیشتر از ۱۵۰ کاراکتر باشد.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("توضیحات نمی‌تواند بیشتر از ۱۰۰۰ کاراکتر باشد.");

        RuleFor(x => x.ProjectManagerId)
            .GreaterThan(0).WithMessage("انتخاب مدیر پروژه الزامی است.");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("تاریخ شروع الزامی است.");

        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.StartDate).WithMessage("تاریخ پایان باید بعد از تاریخ شروع باشد.")
            .When(x => x.EndDate.HasValue);
    }
}