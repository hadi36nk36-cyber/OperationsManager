using OperationsManager.Api.Application.DTOs.Auth;

namespace OperationsManager.Api.Application.Interfaces.Services;

public interface IAuthService
{
    Task<TokenDto> RegisterAsync(RegisterDto dto);
    Task<TokenDto> LoginAsync(LoginDto dto);
    Task<TokenDto> RefreshTokenAsync(string refreshToken);
    Task LogoutAsync(int userId);
}