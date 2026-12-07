using FluentValidation;
using OperationsManager.Api.Application.DTOs.CompanyAsset;

namespace OperationsManager.Api.Application.Validators;

public class CompanyAssetValidator : AbstractValidator<CompanyAssetDto>
{
    public CompanyAssetValidator()
    {
        RuleFor(x => x.AssetCode)
            .NotEmpty().WithMessage("کد تجهیزات الزامی است.")
            .MaximumLength(20).WithMessage("کد تجهیزات نمی‌تواند بیشتر از ۲۰ کاراکتر باشد.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("نام تجهیزات الزامی است.")
            .MaximumLength(150).WithMessage("نام تجهیزات نمی‌تواند بیشتر از ۱۵۰ کاراکتر باشد.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("توضیحات نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد.");
    }
}