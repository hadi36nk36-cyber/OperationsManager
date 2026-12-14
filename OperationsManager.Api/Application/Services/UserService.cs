using AutoMapper;
using OperationsManager.Api.Application.DTOs;
using OperationsManager.Api.Application.DTOs.User;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Api.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public UserService(
        IUserRepository userRepository,
        IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    #region CRUD

    public async Task<List<UserDto>> GetAllAsync()
    {
        var users = await _userRepository.GetAllAsync();

        return _mapper.Map<List<UserDto>>(users);
    }

    public async Task<UserDto> GetByIdAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);

        if (user is null)
            throw new NotFoundException("کاربر موردنظر پیدا نشد.");

        return _mapper.Map<UserDto>(user);
    }

    public async Task UpdateAsync(int id, UpdateUserDto dto)
    {
        var user = await _userRepository.GetByIdAsync(id);

        if (user is null)
            throw new NotFoundException("کاربر موردنظر پیدا نشد.");

        await ValidateUpdateAsync(dto);

        user.Role = dto.Role;
        user.IsActive = dto.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        await _userRepository.UpdateAsync(user);
    }

    public async Task DeleteAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);

        if (user is null)
            throw new NotFoundException("کاربر موردنظر پیدا نشد.");

        await ValidateDeleteAsync(user);

        await _userRepository.DeleteAsync(user);
    }

    #endregion

    #region Search

    public async Task<List<UserDto>> SearchByUsernameAsync(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new OperationNotAllowedException("نام کاربری برای جست‌وجو الزامی است.");

        var users = await _userRepository.SearchByUsernameAsync(username);

        return _mapper.Map<List<UserDto>>(users);
    }

    #endregion

    #region Validation

    private async Task ValidateUpdateAsync(UpdateUserDto dto)
    {
        if (!Enum.IsDefined(typeof(Role), dto.Role))
            throw new OperationNotAllowedException("نقش انتخاب شده معتبر نیست.");
    }

    #endregion

    #region Rules

    private async Task ValidateDeleteAsync(User user)
    {
        if (user.Role == Role.Admin)
        {
            var users = await _userRepository.GetAllAsync();

            if (users.Count(x => x.Role == Role.Admin && x.IsActive) <= 1
                && user.IsActive)
            {
                throw new OperationNotAllowedException(
                    "امکان حذف آخرین مدیر فعال سیستم وجود ندارد.");
            }
        }
    }

    #endregion
}