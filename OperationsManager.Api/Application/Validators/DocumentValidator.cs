using FluentValidation;
using OperationsManager.Api.Application.DTOs.Document;

namespace OperationsManager.Api.Application.Validators;

public class DocumentValidator : AbstractValidator<DocumentDto>
{
    public DocumentValidator()
    {
        RuleFor(x => x.DocumentCode)
            .NotEmpty().WithMessage("کد سند الزامی است.")
            .MaximumLength(20).WithMessage("کد سند نمی‌تواند بیشتر از ۲۰ کاراکتر باشد.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("عنوان سند الزامی است.")
            .MaximumLength(150).WithMessage("عنوان سند نمی‌تواند بیشتر از ۱۵۰ کاراکتر باشد.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("توضیحات نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد.");

        RuleFor(x => x.FilePath)
            .NotEmpty().WithMessage("مسیر فایل الزامی است.")
            .MaximumLength(500).WithMessage("مسیر فایل نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد.");

        RuleFor(x => x.FileType)
            .NotEmpty().WithMessage("نوع فایل الزامی است.")
            .MaximumLength(20).WithMessage("نوع فایل نمی‌تواند بیشتر از ۲۰ کاراکتر باشد.");

        RuleFor(x => x.UploadedById)
            .GreaterThan(0).WithMessage("انتخاب آپلودکننده الزامی است.");
    }
}