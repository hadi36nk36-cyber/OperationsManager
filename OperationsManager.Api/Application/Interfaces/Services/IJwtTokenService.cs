using OperationsManager.Api.Domain.Entities;

namespace OperationsManager.Api.Application.Interfaces.Services;

public interface IJwtTokenService
{
    string GenerateAccessToken(User user);

    string GenerateRefreshToken();

    DateTime GetAccessTokenExpiry();

    DateTime GetRefreshTokenExpiry();
}