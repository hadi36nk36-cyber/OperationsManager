
using OperationsManager.Api.Application.DTOs.Auth;
using OperationsManager.Api.Application.DTOs.User;
using OperationsManager.Api.Application.DTOs.Auth;

namespace OperationsManager.Api.Application.Interfaces.Services;

public interface IAuthService
{
    #region Authentication

    Task<TokenDto> RegisterAsync(AuthDto dto);
    Task<TokenDto> LoginAsync(AuthDto dto);
    Task<TokenDto> RefreshTokenAsync(string refreshToken);
    Task LogoutAsync(int userId);

    #endregion

}
