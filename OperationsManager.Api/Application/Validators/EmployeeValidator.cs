using FluentValidation;
using OperationsManager.Api.Application.DTOs.Employee;

namespace OperationsManager.Api.Application.Validators;

public class EmployeeValidator : AbstractValidator<EmployeeDto>
{
    public EmployeeValidator()
    {
        RuleFor(x => x.PersonnelCode)
            .NotEmpty().WithMessage("کد پرسنلی الزامی است.")
            .MaximumLength(20).WithMessage("کد پرسنلی نمی‌تواند بیشتر از ۲۰ کاراکتر باشد.");

        RuleFor(x => x.NationalCode)
            .NotEmpty().WithMessage("کد ملی الزامی است.")
            .Length(10).WithMessage("کد ملی باید دقیقاً ۱۰ رقم باشد.")
            .Matches("^[0-9]+$").WithMessage("کد ملی فقط می‌تواند شامل اعداد باشد.");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("نام الزامی است.")
            .MaximumLength(50).WithMessage("نام نمی‌تواند بیشتر از ۵۰ کاراکتر باشد.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("نام خانوادگی الزامی است.")
            .MaximumLength(50).WithMessage("نام خانوادگی نمی‌تواند بیشتر از ۵۰ کاراکتر باشد.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("شماره تماس الزامی است.")
            .MaximumLength(15).WithMessage("شماره تماس نمی‌تواند بیشتر از ۱۵ کاراکتر باشد.");

        RuleFor(x => x.Email)
            .MaximumLength(100).WithMessage("ایمیل نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد.")
            .EmailAddress().WithMessage("فرمت ایمیل صحیح نیست.")
            .When(x => !string.IsNullOrEmpty(x.Email));

        RuleFor(x => x.Address)
            .MaximumLength(250).WithMessage("آدرس نمی‌تواند بیشتر از ۲۵۰ کاراکتر باشد.");

        RuleFor(x => x.LeaveBalance)
            .GreaterThanOrEqualTo(0).WithMessage("اعتبار مرخصی نمی‌تواند منفی باشد.");
    }
}