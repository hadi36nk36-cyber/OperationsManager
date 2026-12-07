using AutoMapper;
using Moq;
using Xunit;
using OperationsManager.Api.Application.DTOs.CompanyAsset;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Api.Tests.Services;

public class CompanyAssetServiceTests
{
    private readonly Mock<ICompanyAssetRepository> _repo;
    private readonly Mock<IMapper> _mapper;
    private readonly CompanyAssetService _service;

    public CompanyAssetServiceTests()
    {
        _repo = new Mock<ICompanyAssetRepository>();
        _mapper = new Mock<IMapper>();

        _service = new CompanyAssetService(_repo.Object, _mapper.Object);
    }

    #region CRUD
    [Fact]
    public async Task GetByIdAsync_WhenAssetDoesNotExist_ShouldThrowNotFoundException()
    {
        _repo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((CompanyAsset?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetByIdAsync(1));
    }

    [Fact]
    public async Task CreateAsync_WhenAssetCodeIsDuplicate_ShouldThrowDuplicateException()
    {
        var dto = new CompanyAssetDto { AssetCode = "AS-001" };

        _repo.Setup(r => r.IsAssetCodeDuplicateAsync("AS-001", null))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<DuplicateException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task DeleteAsync_WhenAssetDoesNotExist_ShouldThrowNotFoundException()
    {
        _repo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((CompanyAsset?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.DeleteAsync(1));
    }
    #endregion

    #region Search
    [Fact]
    public async Task SearchByAssetCodeAsync_ShouldReturnMappedResults()
    {
        var assets = new List<CompanyAsset>
        {
            new() { Id = 1, AssetCode = "AS-001", Name = "Laptop" }
        };

        var dtos = new List<CompanyAssetDto>
        {
            new() { Id = 1, AssetCode = "AS-001", Name = "Laptop" }
        };

        _repo.Setup(r => r.SearchByAssetCodeAsync("AS-001"))
            .ReturnsAsync(assets);

        _mapper.Setup(m => m.Map<List<CompanyAssetDto>>(assets))
            .Returns(dtos);

        var result = await _service.SearchByAssetCodeAsync("AS-001");

        Assert.Single(result);
        Assert.Equal("AS-001", result[0].AssetCode);
    }
    #endregion

    #region Filter
    [Fact]
    public async Task FilterByStatusAsync_ShouldReturnMappedResults()
    {
        var assets = new List<CompanyAsset>
        {
            new() { Id = 1, CompanyAssetStatus = CompanyAssetStatus.InStock }
        };

        var dtos = new List<CompanyAssetDto>
        {
            new() { Id = 1, CompanyAssetStatus = (int)CompanyAssetStatus.InStock }
        };

        _repo.Setup(r => r.FilterByStatusAsync(CompanyAssetStatus.InStock))
            .ReturnsAsync(assets);

        _mapper.Setup(m => m.Map<List<CompanyAssetDto>>(assets))
            .Returns(dtos);

        var result = await _service.FilterByStatusAsync(CompanyAssetStatus.InStock);

        Assert.Single(result);
        Assert.Equal((int)CompanyAssetStatus.InStock, result[0].CompanyAssetStatus);
    }
    #endregion

    #region Validation
    [Fact]
    public async Task CreateAsync_WhenEmployeeIsInactive_ShouldThrowNotFoundException()
    {
        var dto = new CompanyAssetDto
        {
            AssetCode = "AS-002",
            AssignedToId = 10
        };

        _repo.Setup(r => r.IsAssetCodeDuplicateAsync("AS-002", null))
            .ReturnsAsync(false);

        _repo.Setup(r => r.IsEmployeeActiveAsync(10))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_WhenAssignedDateIsAfterReturnedDate_ShouldThrowBusinessException()
    {
        var dto = new CompanyAssetDto
        {
            AssetCode = "AS-003",
            AssignedDate = new DateOnly(2026, 12, 10),
            ReturnedDate = new DateOnly(2026, 12, 5)
        };

        _repo.Setup(r => r.IsAssetCodeDuplicateAsync("AS-003", null))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<BusinessException>(
            () => _service.CreateAsync(dto));
    }
    #endregion

    #region Rules
    [Fact]
    public async Task AssignAsync_WhenAssetIsInStock_ShouldAssignAsset()
    {
        var asset = new CompanyAsset
        {
            Id = 1,
            IsActive = true,
            CompanyAssetStatus = CompanyAssetStatus.InStock
        };

        _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(asset);
        _repo.Setup(r => r.IsEmployeeActiveAsync(10)).ReturnsAsync(true);

        await _service.AssignAsync(1, 10);

        Assert.Equal(10, asset.AssignedToId);
        Assert.Equal(CompanyAssetStatus.Assigned, asset.CompanyAssetStatus);
        Assert.NotNull(asset.AssignedDate);
        _repo.Verify(r => r.UpdateAsync(asset), Times.Once);
    }

    [Fact]
    public async Task AssignAsync_WhenAssetIsAlreadyAssigned_ShouldThrowOperationNotAllowedException()
    {
        var asset = new CompanyAsset
        {
            Id = 1,
            CompanyAssetStatus = CompanyAssetStatus.Assigned
        };

        _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(asset);

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.AssignAsync(1, 10));
    }

    [Fact]
    public async Task AssignAsync_WhenEmployeeIsInactive_ShouldThrowNotFoundException()
    {
        var asset = new CompanyAsset
        {
            Id = 1,
            IsActive = true,
            CompanyAssetStatus = CompanyAssetStatus.InStock
        };

        _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(asset);
        _repo.Setup(r => r.IsEmployeeActiveAsync(10)).ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.AssignAsync(1, 10));
    }

    [Theory]
    [InlineData(CompanyAssetStatus.InStock)]
    [InlineData(CompanyAssetStatus.InRepair)]
    [InlineData(CompanyAssetStatus.Broken)]
    public async Task ReturnAsync_WhenStatusIsValid_ShouldReturnAsset(CompanyAssetStatus status)
    {
        var asset = new CompanyAsset
        {
            Id = 1,
            AssignedToId = 10,
            AssignedDate = new DateOnly(2026, 12, 1),
            CompanyAssetStatus = CompanyAssetStatus.Assigned
        };

        _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(asset);

        await _service.ReturnAsync(1, status);

        Assert.Null(asset.AssignedToId);
        Assert.Null(asset.AssignedDate);
        Assert.NotNull(asset.ReturnedDate);
        Assert.Equal(status, asset.CompanyAssetStatus);
        _repo.Verify(r => r.UpdateAsync(asset), Times.Once);
    }

    [Fact]
    public async Task ReturnAsync_WhenAssetIsNotAssigned_ShouldThrowOperationNotAllowedException()
    {
        var asset = new CompanyAsset
        {
            Id = 1,
            CompanyAssetStatus = CompanyAssetStatus.InStock
        };

        _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(asset);

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.ReturnAsync(1, CompanyAssetStatus.InStock));
    }

    [Fact]
    public async Task ReturnAsync_WhenStatusIsAssigned_ShouldThrowBusinessException()
    {
        var asset = new CompanyAsset
        {
            Id = 1,
            CompanyAssetStatus = CompanyAssetStatus.Assigned
        };

        _repo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(asset);

        await Assert.ThrowsAsync<BusinessException>(
            () => _service.ReturnAsync(1, CompanyAssetStatus.Assigned));
    }
    #endregion
}