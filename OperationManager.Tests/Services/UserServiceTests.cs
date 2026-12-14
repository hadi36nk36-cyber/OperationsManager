using AutoMapper;
using Moq;
using Xunit;
using OperationsManager.Api.Application.DTOs.User;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IMapper> _mapper = new();

    private readonly UserService _service;

    public UserServiceTests()
    {
        _service = new UserService(
            _userRepository.Object,
            _mapper.Object);
    }

    private static User CreateUser(
        int id = 1,
        Role role = Role.Employee,
        bool isActive = true)
    {
        return new User
        {
            Id = id,
            Username = "0012345674",
            PasswordHash = "hashed-password",
            EmployeeId = id,
            Role = role,
            IsActive = isActive,
            CreatedAt = DateTime.UtcNow
        };
    }

    private static UpdateUserDto CreateUpdateDto(
        Role role = Role.Employee,
        bool isActive = true)
    {
        return new UpdateUserDto
        {
            Role = role,
            IsActive = isActive
        };
    }

    #region GetAll

    [Fact]
    public async Task GetAllAsync_ShouldReturnMappedUsers()
    {
        var users = new List<User>
        {
            CreateUser(1),
            CreateUser(2)
        };

        var expected = new List<UserDto>();

        _userRepository
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(users);

        _mapper
            .Setup(x => x.Map<List<UserDto>>(users))
            .Returns(expected);

        var result = await _service.GetAllAsync();

        Assert.Same(expected, result);

        _userRepository.Verify(
            x => x.GetAllAsync(),
            Times.Once);
    }

    #endregion

    #region GetById

    [Fact]
    public async Task GetByIdAsync_ExistingUser_ShouldReturnMappedUser()
    {
        var user = CreateUser();
        var expected = new UserDto();

        _userRepository
            .Setup(x => x.GetByIdAsync(user.Id))
            .ReturnsAsync(user);

        _mapper
            .Setup(x => x.Map<UserDto>(user))
            .Returns(expected);

        var result = await _service.GetByIdAsync(user.Id);

        Assert.Same(expected, result);
    }

    [Fact]
    public async Task GetByIdAsync_UserNotFound_ShouldThrowNotFoundException()
    {
        _userRepository
            .Setup(x => x.GetByIdAsync(100))
            .ReturnsAsync((User?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetByIdAsync(100));

        _mapper.Verify(
            x => x.Map<UserDto>(It.IsAny<User>()),
            Times.Never);
    }

    #endregion

    #region Update

    [Fact]
    public async Task UpdateAsync_ValidData_ShouldUpdateUser()
    {
        var user = CreateUser();
        var dto = CreateUpdateDto(Role.Admin, false);

        _userRepository
            .Setup(x => x.GetByIdAsync(user.Id))
            .ReturnsAsync(user);

        _userRepository
            .Setup(x => x.UpdateAsync(user))
            .Returns(Task.CompletedTask);

        await _service.UpdateAsync(user.Id, dto);

        Assert.Equal(Role.Admin, user.Role);
        Assert.False(user.IsActive);
        Assert.NotNull(user.UpdatedAt);

        _userRepository.Verify(
            x => x.UpdateAsync(user),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_UserNotFound_ShouldThrowNotFoundException()
    {
        var dto = CreateUpdateDto();

        _userRepository
            .Setup(x => x.GetByIdAsync(100))
            .ReturnsAsync((User?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.UpdateAsync(100, dto));

        _userRepository.Verify(
            x => x.UpdateAsync(It.IsAny<User>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_InvalidRole_ShouldThrowOperationNotAllowedException()
    {
        var user = CreateUser();

        var dto = CreateUpdateDto((Role)999);

        _userRepository
            .Setup(x => x.GetByIdAsync(user.Id))
            .ReturnsAsync(user);

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.UpdateAsync(user.Id, dto));

        _userRepository.Verify(
            x => x.UpdateAsync(It.IsAny<User>()),
            Times.Never);
    }

    #endregion

    #region Delete

    [Fact]
    public async Task DeleteAsync_ExistingNonAdminUser_ShouldDeleteUser()
    {
        var user = CreateUser(role: Role.Employee);

        _userRepository
            .Setup(x => x.GetByIdAsync(user.Id))
            .ReturnsAsync(user);

        _userRepository
            .Setup(x => x.DeleteAsync(user))
            .Returns(Task.CompletedTask);

        await _service.DeleteAsync(user.Id);

        _userRepository.Verify(
            x => x.DeleteAsync(user),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_UserNotFound_ShouldThrowNotFoundException()
    {
        _userRepository
            .Setup(x => x.GetByIdAsync(100))
            .ReturnsAsync((User?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.DeleteAsync(100));

        _userRepository.Verify(
            x => x.DeleteAsync(It.IsAny<User>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_LastActiveAdmin_ShouldThrowOperationNotAllowedException()
    {
        var admin = CreateUser(role: Role.Admin);

        _userRepository
            .Setup(x => x.GetByIdAsync(admin.Id))
            .ReturnsAsync(admin);

        _userRepository
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<User>
            {
                admin
            });

        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.DeleteAsync(admin.Id));

        _userRepository.Verify(
            x => x.DeleteAsync(It.IsAny<User>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_AdminWithAnotherActiveAdmin_ShouldDeleteUser()
    {
        var admin = CreateUser(1, Role.Admin);
        var anotherAdmin = CreateUser(2, Role.Admin);

        _userRepository
            .Setup(x => x.GetByIdAsync(admin.Id))
            .ReturnsAsync(admin);

        _userRepository
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<User>
            {
                admin,
                anotherAdmin
            });

        _userRepository
            .Setup(x => x.DeleteAsync(admin))
            .Returns(Task.CompletedTask);

        await _service.DeleteAsync(admin.Id);

        _userRepository.Verify(
            x => x.DeleteAsync(admin),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_InactiveLastAdmin_ShouldAllowDeletion()
    {
        var admin = CreateUser(
            role: Role.Admin,
            isActive: false);

        _userRepository
            .Setup(x => x.GetByIdAsync(admin.Id))
            .ReturnsAsync(admin);

        _userRepository
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<User>
            {
            admin
            });

        _userRepository
            .Setup(x => x.DeleteAsync(admin))
            .Returns(Task.CompletedTask);

        await _service.DeleteAsync(admin.Id);

        _userRepository.Verify(
            x => x.GetAllAsync(),
            Times.Once);

        _userRepository.Verify(
            x => x.DeleteAsync(admin),
            Times.Once);
    }
    #endregion

    #region Search

    [Fact]
    public async Task SearchByUsernameAsync_ValidUsername_ShouldReturnMappedUsers()
    {
        const string username = "0012345674";

        var users = new List<User>
        {
            CreateUser()
        };

        var expected = new List<UserDto>();

        _userRepository
            .Setup(x => x.SearchByUsernameAsync(username))
            .ReturnsAsync(users);

        _mapper
            .Setup(x => x.Map<List<UserDto>>(users))
            .Returns(expected);

        var result = await _service.SearchByUsernameAsync(username);

        Assert.Same(expected, result);

        _userRepository.Verify(
            x => x.SearchByUsernameAsync(username),
            Times.Once);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public async Task SearchByUsernameAsync_EmptyUsername_ShouldThrowOperationNotAllowedException(
        string username)
    {
        await Assert.ThrowsAsync<OperationNotAllowedException>(
            () => _service.SearchByUsernameAsync(username));

        _userRepository.Verify(
            x => x.SearchByUsernameAsync(It.IsAny<string>()),
            Times.Never);
    }

    #endregion
}