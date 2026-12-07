using AutoMapper;
using OperationsManager.Api.Application.DTOs.CompanyAsset;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Api.Application.Services;

public class CompanyAssetService : ICompanyAssetService
{
    private readonly ICompanyAssetRepository _assetRepo;
    private readonly IMapper _mapper;

    public CompanyAssetService(
        ICompanyAssetRepository assetRepo,
        IMapper mapper)
    {
        _assetRepo = assetRepo;
        _mapper = mapper;
    }

    #region CRUD
    public async Task<List<CompanyAssetDto>> GetAllAsync(bool isActive)
    {
        var assets = await _assetRepo.GetAllAsync(isActive);
        return _mapper.Map<List<CompanyAssetDto>>(assets);
    }

    public async Task<CompanyAssetDto> GetByIdAsync(int id)
    {
        var asset = await _assetRepo.GetByIdAsync(id);

        if (asset == null)
            throw new NotFoundException("تجهیز مورد نظر یافت نشد.");

        return _mapper.Map<CompanyAssetDto>(asset);
    }

    public async Task CreateAsync(CompanyAssetDto dto)
    {
        await ValidateAsset(dto);

        var asset = _mapper.Map<CompanyAsset>(dto);
        asset.CompanyAssetStatus = CompanyAssetStatus.InStock;
        asset.AssignedToId = null;
        asset.AssignedDate = null;
        asset.ReturnedDate = null;

        await _assetRepo.AddAsync(asset);
    }

    public async Task UpdateAsync(CompanyAssetDto dto)
    {
        var existing = await _assetRepo.GetByIdAsync(dto.Id);

        if (existing == null)
            throw new NotFoundException("تجهیز مورد نظر یافت نشد.");

        await ValidateAsset(dto, dto.Id);

        _mapper.Map(dto, existing);

        await _assetRepo.UpdateAsync(existing);
    }

    public async Task DeleteAsync(int id)
    {
        var asset = await _assetRepo.GetByIdAsync(id);

        if (asset == null)
            throw new NotFoundException("تجهیز مورد نظر یافت نشد.");

        await _assetRepo.DeleteAsync(id);
    }

    public async Task ActivateAsync(int id)
    {
        var asset = await _assetRepo.GetByIdAsync(id);

        if (asset == null)
            throw new NotFoundException("تجهیز مورد نظر یافت نشد.");

        asset.IsActive = true;
        await _assetRepo.UpdateAsync(asset);
    }

    public async Task DeactivateAsync(int id)
    {
        var asset = await _assetRepo.GetByIdAsync(id);

        if (asset == null)
            throw new NotFoundException("تجهیز مورد نظر یافت نشد.");

        asset.IsActive = false;
        await _assetRepo.UpdateAsync(asset);
    }
    #endregion

    #region Search
    public async Task<List<CompanyAssetDto>> SearchByAssetCodeAsync(string assetCode)
    {
        var assets = await _assetRepo.SearchByAssetCodeAsync(assetCode);
        return _mapper.Map<List<CompanyAssetDto>>(assets);
    }

    public async Task<List<CompanyAssetDto>> SearchByNameAsync(string name)
    {
        var assets = await _assetRepo.SearchByNameAsync(name);
        return _mapper.Map<List<CompanyAssetDto>>(assets);
    }

    public async Task<List<CompanyAssetDto>> SearchByAssignedToIdAsync(int employeeId)
    {
        var assets = await _assetRepo.SearchByAssignedToIdAsync(employeeId);
        return _mapper.Map<List<CompanyAssetDto>>(assets);
    }
    #endregion

    #region Filter
    public async Task<List<CompanyAssetDto>> FilterByStatusAsync(CompanyAssetStatus status)
    {
        var assets = await _assetRepo.FilterByStatusAsync(status);
        return _mapper.Map<List<CompanyAssetDto>>(assets);
    }

    public async Task<List<CompanyAssetDto>> FilterByAssignedDateAsync(DateOnly date)
    {
        var assets = await _assetRepo.FilterByAssignedDateAsync(date);
        return _mapper.Map<List<CompanyAssetDto>>(assets);
    }

    public async Task<List<CompanyAssetDto>> FilterByReturnedDateAsync(DateOnly date)
    {
        var assets = await _assetRepo.FilterByReturnedDateAsync(date);
        return _mapper.Map<List<CompanyAssetDto>>(assets);
    }

    public async Task<List<CompanyAssetDto>> FilterByCreatedAtAsync(DateTime fromDate, DateTime toDate)
    {
        var assets = await _assetRepo.FilterByCreatedAtAsync(fromDate, toDate);
        return _mapper.Map<List<CompanyAssetDto>>(assets);
    }

    public async Task<List<CompanyAssetDto>> FilterByUpdatedAtAsync(DateTime fromDate, DateTime toDate)
    {
        var assets = await _assetRepo.FilterByUpdatedAtAsync(fromDate, toDate);
        return _mapper.Map<List<CompanyAssetDto>>(assets);
    }
    #endregion

    #region Validation
    public async Task<bool> IsAssetCodeDuplicateAsync(string assetCode)
    {
        return await _assetRepo.IsAssetCodeDuplicateAsync(assetCode);
    }

    private async Task ValidateAsset(CompanyAssetDto dto, int? excludedId = null)
    {
        if (await _assetRepo.IsAssetCodeDuplicateAsync(dto.AssetCode, excludedId))
            throw new DuplicateException("کد تجهیز تکراری است.");

        if (dto.AssignedToId.HasValue &&
            !await _assetRepo.IsEmployeeActiveAsync(dto.AssignedToId.Value))
        {
            throw new NotFoundException("کارمند فعال مورد نظر یافت نشد.");
        }

        if (dto.AssignedDate.HasValue &&
            dto.ReturnedDate.HasValue &&
            dto.AssignedDate.Value > dto.ReturnedDate.Value)
        {
            throw new BusinessException("تاریخ تحویل نمی‌تواند بعد از تاریخ برگشت باشد.");
        }
    }
    #endregion

    #region Rules
    public async Task AssignAsync(int assetId, int employeeId)
    {
        var asset = await _assetRepo.GetByIdAsync(assetId);

        if (asset == null)
            throw new NotFoundException("تجهیز مورد نظر یافت نشد.");

        if (asset.CompanyAssetStatus != CompanyAssetStatus.InStock)
            throw new OperationNotAllowedException("این تجهیز در انبار موجود و آماده تحویل نیست.");

        if (!asset.IsActive)
            throw new OperationNotAllowedException("تجهیز غیرفعال قابل تخصیص نیست.");

        if (!await _assetRepo.IsEmployeeActiveAsync(employeeId))
            throw new NotFoundException("کارمند فعال مورد نظر یافت نشد.");

        asset.AssignedToId = employeeId;
        asset.AssignedDate = DateOnly.FromDateTime(DateTime.UtcNow);
        asset.ReturnedDate = null;
        asset.CompanyAssetStatus = CompanyAssetStatus.Assigned;

        await _assetRepo.UpdateAsync(asset);
    }

    public async Task ReturnAsync(int assetId, CompanyAssetStatus returnStatus)
    {
        var asset = await _assetRepo.GetByIdAsync(assetId);

        if (asset == null)
            throw new NotFoundException("تجهیز مورد نظر یافت نشد.");

        if (asset.CompanyAssetStatus != CompanyAssetStatus.Assigned)
            throw new OperationNotAllowedException("این تجهیز در وضعیت تخصیص‌یافته نیست.");

        if (returnStatus == CompanyAssetStatus.Assigned)
            throw new BusinessException("وضعیت برگشت نمی‌تواند Assigned باشد.");

        asset.AssignedToId = null;
        asset.AssignedDate = null;
        asset.ReturnedDate = DateOnly.FromDateTime(DateTime.UtcNow);
        asset.CompanyAssetStatus = returnStatus;

        await _assetRepo.UpdateAsync(asset);
    }
    #endregion
}