
using FluentValidation;
using OperationsManager.Api.Application.DTOs.User;
using OperationsManager.Api.Domain.Enums;

namespace OperationsManager.Api.Application.Validators.User;

public class UpdateUserDtoValidator : AbstractValidator<UpdateUserDto>
{
    public UpdateUserDtoValidator()
    {
        RuleFor(x => x.Role)
            .IsInEnum()
            .WithMessage("نقش انتخاب‌شده معتبر نیست.");
    }
}
