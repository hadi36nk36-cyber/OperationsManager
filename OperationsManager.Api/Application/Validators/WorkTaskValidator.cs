using FluentValidation;
using OperationsManager.Api.Application.DTOs.WorkTask;

namespace OperationsManager.Api.Application.Validators;

public class WorkTaskValidator : AbstractValidator<WorkTaskDto>
{
    public WorkTaskValidator()
    {
        RuleFor(x => x.TaskCode)
            .NotEmpty().WithMessage("کد وظیفه الزامی است.")
            .MaximumLength(20).WithMessage("کد وظیفه نمی‌تواند بیشتر از ۲۰ کاراکتر باشد.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("عنوان وظیفه الزامی است.")
            .MaximumLength(150).WithMessage("عنوان وظیفه نمی‌تواند بیشتر از ۱۵۰ کاراکتر باشد.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("توضیحات نمی‌تواند بیشتر از ۱۰۰۰ کاراکتر باشد.");
    }
}