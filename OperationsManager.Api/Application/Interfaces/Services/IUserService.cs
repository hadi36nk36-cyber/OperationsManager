using OperationsManager.Api.Application.DTOs;
using OperationsManager.Api.Application.DTOs.User;

namespace OperationsManager.Api.Application.Interfaces.Services;

public interface IUserService
{
    Task<List<UserDto>> GetAllAsync();
    Task<UserDto> GetByIdAsync(int id);
    Task<List<UserDto>> SearchByUsernameAsync(string username);
    Task UpdateAsync(int id, UpdateUserDto dto);
    Task DeleteAsync(int id);
}