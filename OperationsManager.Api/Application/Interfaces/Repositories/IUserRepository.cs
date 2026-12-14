
using OperationsManager.Api.Domain.Entities;

namespace OperationsManager.Api.Application.Interfaces.Repositoreis;

public interface IUserRepository
{
    #region CRUD

    Task<List<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
    Task AddAsync(User user);
    Task UpdateAsync(User user);
    Task DeleteAsync(User user);

    #endregion

    #region Search

    Task<User?> GetByUsernameAsync(string username);
    Task<List<User>> SearchByUsernameAsync(string username);

    #endregion

    #region Validation

    Task<bool> IsUsernameDuplicateAsync(string username);
    Task<bool> HasEmployeeAccountAsync(int employeeId);

    #endregion

    #region Authentication

    Task<User?> GetByRefreshTokenAsync(string refreshToken);

    #endregion
}
