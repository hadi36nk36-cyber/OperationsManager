
using AutoMapper;
using Moq;
using Xunit;
using OperationsManager.Api.Application.DTOs.Document;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Api.Tests.Services;

public class DocumentServiceTests
{
    private readonly Mock<IDocumentRepository> _documentRepoMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly DocumentService _service;

    public DocumentServiceTests()
    {
        _documentRepoMock = new Mock<IDocumentRepository>();
        _mapperMock = new Mock<IMapper>();

        _service = new DocumentService(
            _documentRepoMock.Object,
            _mapperMock.Object);
    }

    private DocumentDto CreateValidDto()
    {
        return new DocumentDto
        {
            Id = 1,
            DocumentCode = "DOC-001",
            Title = "Test Document",
            Description = "Test description",
            FilePath = "/documents/test.pdf",
            FileSize = 1024,
            FileType = "PDF",
            UploadedById = 10,
            DepartmentId = 2,
            AccessLevel = (int)AccessLevel.DepartmentOnly,
            IsActive = true
        };
    }

    #region CRUD Tests

    [Fact]
    public async Task CreateAsync_ShouldCreateDocument_WhenDataIsValid()
    {
        var dto = CreateValidDto();

        _documentRepoMock
            .Setup(r => r.IsDocumentCodeDuplicateAsync(dto.DocumentCode, null))
            .ReturnsAsync(false);

        _documentRepoMock
            .Setup(r => r.IsEmployeeActiveAsync(dto.UploadedById))
            .ReturnsAsync(true);

        _documentRepoMock
            .Setup(r => r.IsDepartmentActiveAsync(dto.DepartmentId!.Value))
            .ReturnsAsync(true);

        _mapperMock
    .Setup(m => m.Map<Document>(dto))
    .Returns(new Document
    {
        DocumentCode = dto.DocumentCode,
        AccessLevel = (AccessLevel)dto.AccessLevel,
        IsActive = dto.IsActive
    });

        await _service.CreateAsync(dto);

        _documentRepoMock.Verify(
            r => r.AddAsync(It.Is<Document>(d =>
                d.DocumentCode == dto.DocumentCode &&
                d.AccessLevel == AccessLevel.DepartmentOnly &&
                d.IsActive)),
            Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrowNotFound_WhenDocumentDoesNotExist()
    {
        _documentRepoMock
            .Setup(r => r.GetByIdAsync(100))
            .ReturnsAsync((Document?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetByIdAsync(100));
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowNotFound_WhenDocumentDoesNotExist()
    {
        var dto = CreateValidDto();

        _documentRepoMock
            .Setup(r => r.GetByIdAsync(dto.Id))
            .ReturnsAsync((Document?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.UpdateAsync(dto));
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteDocument_WhenDocumentExists()
    {
        var document = new Document { Id = 1 };

        _documentRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(document);

        await _service.DeleteAsync(1);

        _documentRepoMock.Verify(
            r => r.DeleteAsync(document),
            Times.Once);
    }

    [Fact]
    public async Task ActivateAsync_ShouldActivateDocument()
    {
        var document = new Document
        {
            Id = 1,
            IsActive = false
        };

        _documentRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(document);

        await _service.ActivateAsync(1);

        Assert.True(document.IsActive);

        _documentRepoMock.Verify(
            r => r.UpdateAsync(document),
            Times.Once);
    }

    [Fact]
    public async Task DeactivateAsync_ShouldDeactivateDocument()
    {
        var document = new Document
        {
            Id = 1,
            IsActive = true
        };

        _documentRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(document);

        await _service.DeactivateAsync(1);

        Assert.False(document.IsActive);

        _documentRepoMock.Verify(
            r => r.UpdateAsync(document),
            Times.Once);
    }

    #endregion

    #region Validation Tests

    [Fact]
    public async Task CreateAsync_ShouldThrowDuplicateException_WhenDocumentCodeExists()
    {
        var dto = CreateValidDto();

        _documentRepoMock
            .Setup(r => r.IsDocumentCodeDuplicateAsync(dto.DocumentCode, null))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<DuplicateException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowNotFound_WhenUploaderIsInactive()
    {
        var dto = CreateValidDto();

        _documentRepoMock
            .Setup(r => r.IsDocumentCodeDuplicateAsync(dto.DocumentCode, null))
            .ReturnsAsync(false);

        _documentRepoMock
            .Setup(r => r.IsEmployeeActiveAsync(dto.UploadedById))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowNotFound_WhenDepartmentIsInactive()
    {
        var dto = CreateValidDto();

        _documentRepoMock
            .Setup(r => r.IsDocumentCodeDuplicateAsync(dto.DocumentCode, null))
            .ReturnsAsync(false);

        _documentRepoMock
            .Setup(r => r.IsEmployeeActiveAsync(dto.UploadedById))
            .ReturnsAsync(true);

        _documentRepoMock
            .Setup(r => r.IsDepartmentActiveAsync(dto.DepartmentId!.Value))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowBusinessException_WhenFileSizeIsZero()
    {
        var dto = CreateValidDto();
        dto.FileSize = 0;

        SetupValidReferences(dto);

        await Assert.ThrowsAsync<BusinessException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowBusinessException_WhenAccessLevelIsInvalid()
    {
        var dto = CreateValidDto();
        dto.AccessLevel = 99;

        SetupValidReferences(dto);

        await Assert.ThrowsAsync<BusinessException>(
            () => _service.CreateAsync(dto));
    }

    #endregion

    #region Rules Tests

    [Fact]
    public async Task CreateAsync_ShouldThrowOperationNotAllowed_WhenDepartmentOnlyHasNoDepartment()
    {
        var dto = CreateValidDto();
        dto.DepartmentId = null;
        dto.AccessLevel = (int)AccessLevel.DepartmentOnly;

        SetupValidReferences(dto);

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_ShouldAllowPublicDocumentWithoutDepartment()
    {
        var dto = CreateValidDto();
        dto.DepartmentId = null;
        dto.AccessLevel = (int)AccessLevel.Public;

        SetupValidReferences(dto);

        _mapperMock
            .Setup(m => m.Map<Document>(dto))
            .Returns(new Document());

        await _service.CreateAsync(dto);

        _documentRepoMock.Verify(
            r => r.AddAsync(It.IsAny<Document>()),
            Times.Once);
    }

    #endregion

    private void SetupValidReferences(DocumentDto dto)
    {
        _documentRepoMock
            .Setup(r => r.IsDocumentCodeDuplicateAsync(dto.DocumentCode, null))
            .ReturnsAsync(false);

        _documentRepoMock
            .Setup(r => r.IsEmployeeActiveAsync(dto.UploadedById))
            .ReturnsAsync(true);

        if (dto.DepartmentId.HasValue)
        {
            _documentRepoMock
                .Setup(r => r.IsDepartmentActiveAsync(dto.DepartmentId.Value))
                .ReturnsAsync(true);
        }
    }
}
