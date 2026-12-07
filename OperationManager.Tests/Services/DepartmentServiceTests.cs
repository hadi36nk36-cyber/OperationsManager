using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using OperationsManager.Api.Application.DTOs.Department;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Exceptions;
using Xunit;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Tests.Services;

public class DepartmentServiceTests
{
    private readonly Mock<IDepartmentRepository> _departmentRepoMock;
    private readonly IMapper _mapper;
    private readonly DepartmentService _service;

    public DepartmentServiceTests()
    {
        _departmentRepoMock = new Mock<IDepartmentRepository>();

        var config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Department, DepartmentDto>();
        }, NullLoggerFactory.Instance);

        _mapper = config.CreateMapper();

        _service = new DepartmentService(_departmentRepoMock.Object, _mapper);
    }

    private DepartmentDto GetValidDto()
    {
        return new DepartmentDto
        {
            Id = 0,
            Name = "IT",
            Description = "IT Department",
            DepartmentManagerId = 1,
            IsActive = true
        };
    }

    private Department GetValidDepartment()
    {
        return new Department
        {
            Id = 1,
            Name = "IT",
            Description = "IT Department",
            DepartmentManagerId = 1,
            IsActive = true
        };
    }

    #region CRUD

    [Fact]
    public async Task GetAllAsync_ShouldReturnDepartments()
    {
        var departments = new List<Department>
        {
            GetValidDepartment()
        };

        _departmentRepoMock
            .Setup(r => r.GetAllAsync(true))
            .ReturnsAsync(departments);

        var result = await _service.GetAllAsync(true);

        Assert.Single(result);
        Assert.Equal("IT", result[0].Name);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnDepartment_WhenExists()
    {
        var department = GetValidDepartment();

        _departmentRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(department);

        var result = await _service.GetByIdAsync(1);

        Assert.Equal("IT", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrowNotFoundException_WhenNotExists()
    {
        _departmentRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((Department?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetByIdAsync(1));
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateDepartment_WhenDataIsValid()
    {
        var dto = GetValidDto();

        _departmentRepoMock
            .Setup(r => r.IsNameDuplicateAsync(dto.Name, null))
            .ReturnsAsync(false);

        _departmentRepoMock
            .Setup(r => r.IsDepartmentManagerValidAsync(1))
            .ReturnsAsync(true);

        _departmentRepoMock
            .Setup(r => r.AddAsync(It.IsAny<Department>()))
            .Callback<Department>(d => d.Id = 10)
            .Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(dto);

        Assert.Equal(10, result);

        _departmentRepoMock.Verify(
            r => r.AddAsync(It.Is<Department>(d =>
                d.Name == dto.Name &&
                d.DepartmentManagerId == dto.DepartmentManagerId &&
                d.IsActive)),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowDuplicateException_WhenNameAlreadyExists()
    {
        var dto = GetValidDto();

        _departmentRepoMock
            .Setup(r => r.IsNameDuplicateAsync(dto.Name, null))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<DuplicateException>(
            () => _service.CreateAsync(dto));

        _departmentRepoMock.Verify(
            r => r.AddAsync(It.IsAny<Department>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowBusinessException_WhenManagerIsInvalid()
    {
        var dto = GetValidDto();

        _departmentRepoMock
            .Setup(r => r.IsNameDuplicateAsync(dto.Name, null))
            .ReturnsAsync(false);

        _departmentRepoMock
            .Setup(r => r.IsDepartmentManagerValidAsync(1))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<BusinessException>(
            () => _service.CreateAsync(dto));

        _departmentRepoMock.Verify(
            r => r.AddAsync(It.IsAny<Department>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ShouldAllowNullManager()
    {
        var dto = GetValidDto();
        dto.DepartmentManagerId = null;

        _departmentRepoMock
            .Setup(r => r.IsNameDuplicateAsync(dto.Name, null))
            .ReturnsAsync(false);

        _departmentRepoMock
            .Setup(r => r.AddAsync(It.IsAny<Department>()))
            .Callback<Department>(d => d.Id = 10)
            .Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(dto);

        Assert.Equal(10, result);

        _departmentRepoMock.Verify(
            r => r.IsDepartmentManagerValidAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateDepartment_WhenDataIsValid()
    {
        var dto = GetValidDto();
        dto.Id = 1;
        dto.Name = "Human Resources";

        var department = GetValidDepartment();

        _departmentRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(department);

        _departmentRepoMock
            .Setup(r => r.IsNameDuplicateAsync(dto.Name, 1))
            .ReturnsAsync(false);

        _departmentRepoMock
            .Setup(r => r.IsDepartmentManagerValidAsync(1))
            .ReturnsAsync(true);

        await _service.UpdateAsync(dto);

        _departmentRepoMock.Verify(
            r => r.UpdateAsync(It.Is<Department>(d =>
                d.Id == 1 &&
                d.Name == "Human Resources")),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowNotFoundException_WhenDepartmentDoesNotExist()
    {
        var dto = GetValidDto();
        dto.Id = 1;

        _departmentRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((Department?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.UpdateAsync(dto));

        _departmentRepoMock.Verify(
            r => r.UpdateAsync(It.IsAny<Department>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ShouldExcludeCurrentDepartmentFromDuplicateCheck()
    {
        var dto = GetValidDto();
        dto.Id = 1;

        _departmentRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(GetValidDepartment());

        _departmentRepoMock
            .Setup(r => r.IsNameDuplicateAsync(dto.Name, 1))
            .ReturnsAsync(false);

        _departmentRepoMock
            .Setup(r => r.IsDepartmentManagerValidAsync(1))
            .ReturnsAsync(true);

        await _service.UpdateAsync(dto);

        _departmentRepoMock.Verify(
            r => r.IsNameDuplicateAsync(dto.Name, 1),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteDepartment_WhenExists()
    {
        _departmentRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(GetValidDepartment());

        await _service.DeleteAsync(1);

        _departmentRepoMock.Verify(
            r => r.DeleteAsync(1),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldThrowNotFoundException_WhenNotExists()
    {
        _departmentRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((Department?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.DeleteAsync(1));

        _departmentRepoMock.Verify(
            r => r.DeleteAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task ActivateAsync_ShouldSetIsActiveToTrue()
    {
        var department = GetValidDepartment();
        department.IsActive = false;

        _departmentRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(department);

        await _service.ActivateAsync(1);

        _departmentRepoMock.Verify(
            r => r.UpdateAsync(It.Is<Department>(d => d.IsActive)),
            Times.Once);
    }

    [Fact]
    public async Task DeactivateAsync_ShouldSetIsActiveToFalse()
    {
        var department = GetValidDepartment();

        _departmentRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(department);

        await _service.DeactivateAsync(1);

        _departmentRepoMock.Verify(
            r => r.UpdateAsync(It.Is<Department>(d => !d.IsActive)),
            Times.Once);
    }

    #endregion

    #region Search

    [Fact]
    public async Task SearchByNameAsync_ShouldReturnMatchingDepartments()
    {
        var departments = new List<Department>
        {
            GetValidDepartment()
        };

        _departmentRepoMock
            .Setup(r => r.SearchByNameAsync("IT", true))
            .ReturnsAsync(departments);

        var result = await _service.SearchByNameAsync("IT", true);

        Assert.Single(result);
        Assert.Equal("IT", result[0].Name);
    }

    #endregion

    #region Filter

    [Fact]
    public async Task FilterByCreatedAtAsync_ShouldReturnFilteredDepartments()
    {
        var departments = new List<Department>
        {
            GetValidDepartment()
        };

        var fromDate = new DateTime(2026, 1, 1);
        var toDate = new DateTime(2026, 12, 31);

        _departmentRepoMock
            .Setup(r => r.FilterByCreatedAtAsync(fromDate, toDate, true))
            .ReturnsAsync(departments);

        var result = await _service.FilterByCreatedAtAsync(fromDate, toDate, true);

        Assert.Single(result);
    }

    [Fact]
    public async Task FilterByUpdatedAtAsync_ShouldReturnFilteredDepartments()
    {
        var departments = new List<Department>
        {
            GetValidDepartment()
        };

        var fromDate = new DateTime(2026, 1, 1);
        var toDate = new DateTime(2026, 12, 31);

        _departmentRepoMock
            .Setup(r => r.FilterByUpdatedAtAsync(fromDate, toDate, true))
            .ReturnsAsync(departments);

        var result = await _service.FilterByUpdatedAtAsync(fromDate, toDate, true);

        Assert.Single(result);
    }

    #endregion
}