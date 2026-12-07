using FluentValidation;
using OperationsManager.Api.Application.DTOs.LeaveRequest;

namespace OperationsManager.Api.Application.Validators;

public class LeaveRequestValidator : AbstractValidator<LeaveRequestDto>
{
    public LeaveRequestValidator()
    {
        RuleFor(x => x.RequestCode)
            .NotEmpty().WithMessage("کد درخواست الزامی است.")
            .MaximumLength(20).WithMessage("کد درخواست نمی‌تواند بیشتر از ۲۰ کاراکتر باشد.");

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0).WithMessage("انتخاب کارمند الزامی است.");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("تاریخ شروع الزامی است.");

        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.StartDate).WithMessage("تاریخ پایان باید بعد از تاریخ شروع باشد.");

        RuleFor(x => x.Reason)
            .MaximumLength(500).WithMessage("دلیل نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد.");

        RuleFor(x => x.RejectionReason)
            .MaximumLength(500).WithMessage("دلیل رد نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد.");
    }
}