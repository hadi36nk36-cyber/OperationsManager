using OperationsManager.Api.Domain.Entities;

namespace OperationsManager.Api.Application.Interfaces.Repositoreis;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByUsernameAsync(string username);
    Task<bool> IsUsernameDuplicateAsync(string username);
    Task AddAsync(User user);
    Task UpdateAsync(User user);
    Task<bool> HasEmployeeAccountAsync(int employeeId);
    Task<User?> GetByRefreshTokenAsync(string refreshToken);
}