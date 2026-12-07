
using AutoMapper;
using OperationsManager.Api.Application.DTOs.Document;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Api.Application.Services;

public class DocumentService : IDocumentService
{
    private readonly IDocumentRepository _documentRepo;
    private readonly IMapper _mapper;

    public DocumentService(
        IDocumentRepository documentRepo,
        IMapper mapper)
    {
        _documentRepo = documentRepo;
        _mapper = mapper;
    }

    #region CRUD

    public async Task<IEnumerable<DocumentDto>> GetAllAsync(bool isActive)
    {
        var documents = await _documentRepo.GetAllAsync(isActive);
        return _mapper.Map<IEnumerable<DocumentDto>>(documents);
    }

    public async Task<DocumentDto> GetByIdAsync(int id)
    {
        var document = await _documentRepo.GetByIdAsync(id)
            ?? throw new NotFoundException("سند مورد نظر یافت نشد.");

        return _mapper.Map<DocumentDto>(document);
    }

    public async Task CreateAsync(DocumentDto dto)
    {
        await ValidateAsync(dto);

        var document = _mapper.Map<Document>(dto);

        document.AccessLevel = (AccessLevel)dto.AccessLevel;
        document.CreatedAt = DateTime.UtcNow;
        document.IsActive = true;

        await _documentRepo.AddAsync(document);
    }

    public async Task UpdateAsync(DocumentDto dto)
    {
        var existing = await _documentRepo.GetByIdAsync(dto.Id)
            ?? throw new NotFoundException("سند مورد نظر یافت نشد.");

        await ValidateAsync(dto, dto.Id);

        _mapper.Map(dto, existing);

        existing.AccessLevel = (AccessLevel)dto.AccessLevel;
        existing.UpdatedAt = DateTime.UtcNow;

        await _documentRepo.UpdateAsync(existing);
    }

    public async Task DeleteAsync(int id)
    {
        var document = await _documentRepo.GetByIdAsync(id)
            ?? throw new NotFoundException("سند مورد نظر یافت نشد.");

        await _documentRepo.DeleteAsync(document);
    }

    public async Task ActivateAsync(int id)
    {
        var document = await _documentRepo.GetByIdAsync(id)
            ?? throw new NotFoundException("سند مورد نظر یافت نشد.");

        document.IsActive = true;
        document.UpdatedAt = DateTime.UtcNow;

        await _documentRepo.UpdateAsync(document);
    }

    public async Task DeactivateAsync(int id)
    {
        var document = await _documentRepo.GetByIdAsync(id)
            ?? throw new NotFoundException("سند مورد نظر یافت نشد.");

        document.IsActive = false;
        document.UpdatedAt = DateTime.UtcNow;

        await _documentRepo.UpdateAsync(document);
    }

    #endregion

    #region Search

    public async Task<IEnumerable<DocumentDto>> SearchByDocumentCodeAsync(string documentCode)
    {
        var documents = await _documentRepo.SearchByDocumentCodeAsync(documentCode);
        return _mapper.Map<IEnumerable<DocumentDto>>(documents);
    }

    public async Task<IEnumerable<DocumentDto>> SearchByTitleAsync(string title)
    {
        var documents = await _documentRepo.SearchByTitleAsync(title);
        return _mapper.Map<IEnumerable<DocumentDto>>(documents);
    }

    public async Task<IEnumerable<DocumentDto>> SearchByFilePathAsync(string filePath)
    {
        var documents = await _documentRepo.SearchByFilePathAsync(filePath);
        return _mapper.Map<IEnumerable<DocumentDto>>(documents);
    }

    #endregion

    #region Filter

    public async Task<IEnumerable<DocumentDto>> FilterByDepartmentIdAsync(int? departmentId)
    {
        var documents = await _documentRepo.FilterByDepartmentIdAsync(departmentId);
        return _mapper.Map<IEnumerable<DocumentDto>>(documents);
    }

    public async Task<IEnumerable<DocumentDto>> FilterByFileTypeAsync(string fileType)
    {
        var documents = await _documentRepo.FilterByFileTypeAsync(fileType);
        return _mapper.Map<IEnumerable<DocumentDto>>(documents);
    }

    public async Task<IEnumerable<DocumentDto>> FilterByAccessLevelAsync(AccessLevel accessLevel)
    {
        var documents = await _documentRepo.FilterByAccessLevelAsync(accessLevel);
        return _mapper.Map<IEnumerable<DocumentDto>>(documents);
    }

    public async Task<IEnumerable<DocumentDto>> FilterByCreatedAtAsync(DateTime startDate, DateTime endDate)
    {
        var documents = await _documentRepo.FilterByCreatedAtAsync(startDate, endDate);
        return _mapper.Map<IEnumerable<DocumentDto>>(documents);
    }

    public async Task<IEnumerable<DocumentDto>> FilterByUpdatedAtAsync(DateTime startDate, DateTime endDate)
    {
        var documents = await _documentRepo.FilterByUpdatedAtAsync(startDate, endDate);
        return _mapper.Map<IEnumerable<DocumentDto>>(documents);
    }

    #endregion

    #region Validation

    private async Task ValidateAsync(DocumentDto dto, int? excludedId = null)
    {
        if (await _documentRepo.IsDocumentCodeDuplicateAsync(dto.DocumentCode, excludedId))
            throw new DuplicateException("کد سند تکراری است.");

        if (!await _documentRepo.IsEmployeeActiveAsync(dto.UploadedById))
            throw new NotFoundException("کارمند بارگذاری‌کننده وجود ندارد یا غیرفعال است.");

        if (dto.DepartmentId.HasValue &&
            !await _documentRepo.IsDepartmentActiveAsync(dto.DepartmentId.Value))
            throw new NotFoundException("دپارتمان انتخاب‌شده وجود ندارد یا غیرفعال است.");

        if (!Enum.IsDefined(typeof(AccessLevel), dto.AccessLevel))
            throw new BusinessException("سطح دسترسی سند معتبر نیست.");

        if (dto.FileSize <= 0)
            throw new BusinessException("حجم فایل باید بیشتر از صفر باشد.");

        if (string.IsNullOrWhiteSpace(dto.FilePath))
            throw new BusinessException("مسیر فایل الزامی است.");

        if (string.IsNullOrWhiteSpace(dto.FileType))
            throw new BusinessException("نوع فایل الزامی است.");

        ApplyRules(dto);
    }

    #endregion

    #region Rules

    private void ApplyRules(DocumentDto dto)
    {
        if ((AccessLevel)dto.AccessLevel == AccessLevel.DepartmentOnly &&
            !dto.DepartmentId.HasValue)
        {
            throw new OperationNotAllowedException(
                "برای سند با دسترسی DepartmentOnly، انتخاب دپارتمان الزامی است.");
        }
    }

    #endregion
}
