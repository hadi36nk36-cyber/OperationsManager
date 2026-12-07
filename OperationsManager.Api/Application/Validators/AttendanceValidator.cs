using FluentValidation;
using OperationsManager.Api.Application.DTOs.Attendance;

namespace OperationsManager.Api.Application.Validators;

public class AttendanceValidator : AbstractValidator<AttendanceDto>
{
    public AttendanceValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("انتخاب کارمند الزامی است.");

        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("تاریخ حضور الزامی است.");

        RuleFor(x => x.Note)
            .MaximumLength(500).WithMessage("یادداشت نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد.");
    }
}