using FluentValidation;
using OperationsManager.Api.Application.DTOs.Auth;
using OperationsManager.Api.Domain.ValueObjects;

namespace OperationsManager.Api.Application.Validators.Auth;

public class AuthDtoValidator : AbstractValidator<AuthDto>
{
    public AuthDtoValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty()
            .WithMessage("نام کاربری الزامی است.")
            .Must(NationalCode.IsValid)
            .WithMessage("کد ملی وارد شده معتبر نیست.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("رمز عبور الزامی است.")
            .MaximumLength(100)
            .WithMessage("رمز عبور نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد.");
    }
}