using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using OperationsManager.Api.Application.DTOs.Department;
using OperationsManager.Api.Application.DTOs.Position;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Exceptions;
using Xunit;
using Microsoft.Extensions.Logging.Abstractions;
using OperationsManager.Api;

namespace OperationsManager.Tests.Services;

public class PositionServiceTests
{
    private readonly Mock<IPositionRepository> _positionRepoMock;
    private readonly IMapper _mapper;
    private readonly PositionService _service;

    public PositionServiceTests()
    {
        _positionRepoMock = new Mock<IPositionRepository>();

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddMaps(typeof(Program).Assembly);
        }, NullLoggerFactory.Instance);

        _mapper = config.CreateMapper();

        _service = new PositionService(_positionRepoMock.Object, _mapper);
    }

    private PositionDto GetValidDto()
    {
        return new PositionDto
        {
            Id = 0,
            Title = "Software Developer",
            Description = "Develops software",
            DepartmentId = 1,
            IsActive = true
        };
    }

    private Position GetValidPosition()
    {
        return new Position
        {
            Id = 1,
            Title = "Software Developer",
            Description = "Develops software",
            DepartmentId = 1,
            IsActive = true
        };
    }

    #region CRUD

    [Fact]
    public async Task GetAllAsync_ShouldReturnPositions()
    {
        var positions = new List<Position>
        {
            GetValidPosition()
        };

        _positionRepoMock
            .Setup(r => r.GetAllAsync(true))
            .ReturnsAsync(positions);

        var result = await _service.GetAllAsync(true);

        Assert.Single(result);
        Assert.Equal("Software Developer", result[0].Title);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnPosition_WhenExists()
    {
        _positionRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(GetValidPosition());

        var result = await _service.GetByIdAsync(1);

        Assert.Equal("Software Developer", result.Title);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrowNotFoundException_WhenNotExists()
    {
        _positionRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((Position?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetByIdAsync(1));
    }

    [Fact]
    public async Task CreateAsync_ShouldCreatePosition_WhenDataIsValid()
    {
        var dto = GetValidDto();

        _positionRepoMock
            .Setup(r => r.IsTitleDuplicateAsync(dto.Title, null))
            .ReturnsAsync(false);

        _positionRepoMock
            .Setup(r => r.IsDepartmentActiveAsync(dto.DepartmentId))
            .ReturnsAsync(true);

        _positionRepoMock
            .Setup(r => r.AddAsync(It.IsAny<Position>()))
            .Callback<Position>(p => p.Id = 10)
            .Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(dto);

        Assert.Equal(10, result);

        _positionRepoMock.Verify(
            r => r.AddAsync(It.Is<Position>(p =>
                p.Title == dto.Title &&
                p.DepartmentId == dto.DepartmentId &&
                p.IsActive)),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowDuplicateException_WhenTitleAlreadyExists()
    {
        var dto = GetValidDto();

        _positionRepoMock
            .Setup(r => r.IsTitleDuplicateAsync(dto.Title, null))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<DuplicateException>(
            () => _service.CreateAsync(dto));

        _positionRepoMock.Verify(
            r => r.AddAsync(It.IsAny<Position>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowBusinessException_WhenDepartmentIsInactive()
    {
        var dto = GetValidDto();

        _positionRepoMock
            .Setup(r => r.IsTitleDuplicateAsync(dto.Title, null))
            .ReturnsAsync(false);

        _positionRepoMock
            .Setup(r => r.IsDepartmentActiveAsync(dto.DepartmentId))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<BusinessException>(
            () => _service.CreateAsync(dto));

        _positionRepoMock.Verify(
            r => r.AddAsync(It.IsAny<Position>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdatePosition_WhenDataIsValid()
    {
        var dto = GetValidDto();
        dto.Id = 1;
        dto.Title = "Senior Developer";
        dto.DepartmentId = 2;

        _positionRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(GetValidPosition());

        _positionRepoMock
            .Setup(r => r.IsTitleDuplicateAsync(dto.Title, 1))
            .ReturnsAsync(false);

        _positionRepoMock
            .Setup(r => r.IsDepartmentActiveAsync(2))
            .ReturnsAsync(true);

        await _service.UpdateAsync(dto);

        _positionRepoMock.Verify(
            r => r.UpdateAsync(It.Is<Position>(p =>
                p.Id == 1 &&
                p.Title == "Senior Developer" &&
                p.DepartmentId == 2)),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowNotFoundException_WhenPositionDoesNotExist()
    {
        var dto = GetValidDto();
        dto.Id = 1;

        _positionRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((Position?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.UpdateAsync(dto));

        _positionRepoMock.Verify(
            r => r.UpdateAsync(It.IsAny<Position>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ShouldExcludeCurrentPositionFromDuplicateCheck()
    {
        var dto = GetValidDto();
        dto.Id = 1;

        _positionRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(GetValidPosition());

        _positionRepoMock
            .Setup(r => r.IsTitleDuplicateAsync(dto.Title, 1))
            .ReturnsAsync(false);

        _positionRepoMock
            .Setup(r => r.IsDepartmentActiveAsync(dto.DepartmentId))
            .ReturnsAsync(true);

        await _service.UpdateAsync(dto);

        _positionRepoMock.Verify(
            r => r.IsTitleDuplicateAsync(dto.Title, 1),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowBusinessException_WhenDepartmentIsInactive()
    {
        var dto = GetValidDto();
        dto.Id = 1;

        _positionRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(GetValidPosition());

        _positionRepoMock
            .Setup(r => r.IsTitleDuplicateAsync(dto.Title, 1))
            .ReturnsAsync(false);

        _positionRepoMock
            .Setup(r => r.IsDepartmentActiveAsync(dto.DepartmentId))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<BusinessException>(
            () => _service.UpdateAsync(dto));

        _positionRepoMock.Verify(
            r => r.UpdateAsync(It.IsAny<Position>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeletePosition_WhenExists()
    {
        _positionRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(GetValidPosition());

        await _service.DeleteAsync(1);

        _positionRepoMock.Verify(
            r => r.DeleteAsync(1),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldThrowNotFoundException_WhenNotExists()
    {
        _positionRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((Position?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.DeleteAsync(1));

        _positionRepoMock.Verify(
            r => r.DeleteAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task ActivateAsync_ShouldSetIsActiveToTrue()
    {
        var position = GetValidPosition();
        position.IsActive = false;

        _positionRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(position);

        await _service.ActivateAsync(1);

        _positionRepoMock.Verify(
            r => r.UpdateAsync(It.Is<Position>(p => p.IsActive)),
            Times.Once);
    }

    [Fact]
    public async Task DeactivateAsync_ShouldSetIsActiveToFalse()
    {
        var position = GetValidPosition();

        _positionRepoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(position);

        await _service.DeactivateAsync(1);

        _positionRepoMock.Verify(
            r => r.UpdateAsync(It.Is<Position>(p => !p.IsActive)),
            Times.Once);
    }

    #endregion

    #region Search

    [Fact]
    public async Task SearchByTitleAsync_ShouldReturnMatchingPositions()
    {
        var positions = new List<Position>
        {
            GetValidPosition()
        };

        _positionRepoMock
            .Setup(r => r.SearchByTitleAsync("Software", true))
            .ReturnsAsync(positions);

        var result = await _service.SearchByTitleAsync("Software", true);

        Assert.Single(result);
        Assert.Equal("Software Developer", result[0].Title);
    }

    #endregion

    #region Filter

    [Fact]
    public async Task FilterByDepartmentIdAsync_ShouldReturnMatchingPositions()
    {
        var positions = new List<Position>
        {
            GetValidPosition()
        };

        _positionRepoMock
            .Setup(r => r.FilterByDepartmentIdAsync(1, true))
            .ReturnsAsync(positions);

        var result = await _service.FilterByDepartmentIdAsync(1, true);

        Assert.Single(result);
        Assert.Equal(1, result[0].DepartmentId);
    }

    [Fact]
    public async Task FilterByCreatedAtAsync_ShouldReturnFilteredPositions()
    {
        var positions = new List<Position>
        {
            GetValidPosition()
        };

        var fromDate = new DateTime(2026, 1, 1);
        var toDate = new DateTime(2026, 12, 31);

        _positionRepoMock
            .Setup(r => r.FilterByCreatedAtAsync(fromDate, toDate, true))
            .ReturnsAsync(positions);

        var result = await _service.FilterByCreatedAtAsync(fromDate, toDate, true);

        Assert.Single(result);
    }

    [Fact]
    public async Task FilterByUpdatedAtAsync_ShouldReturnFilteredPositions()
    {
        var positions = new List<Position>
        {
            GetValidPosition()
        };

        var fromDate = new DateTime(2026, 1, 1);
        var toDate = new DateTime(2026, 12, 31);

        _positionRepoMock
            .Setup(r => r.FilterByUpdatedAtAsync(fromDate, toDate, true))
            .ReturnsAsync(positions);

        var result = await _service.FilterByUpdatedAtAsync(fromDate, toDate, true);

        Assert.Single(result);
    }

    #endregion
}