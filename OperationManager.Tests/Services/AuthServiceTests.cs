using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Infrastructure.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Xunit;

namespace OperationsManager.Tests.Services;

public class JwtTokenServiceTests
{
    private const string SecretKey =
        "0123456789abcdef0123456789abcdef";

    private const string Issuer = "OperationManager";
    private const string Audience = "OperationManagerClient";

    private readonly JwtTokenService _service;

    public JwtTokenServiceTests()
    {
        _service = CreateService();
    }

    private static JwtTokenService CreateService(
        string? expirationMinutes = "15")
    {
        var settings = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = SecretKey,
            ["Jwt:Issuer"] = Issuer,
            ["Jwt:Audience"] = Audience,
            ["Jwt:AccessTokenExpirationMinutes"] = expirationMinutes,
            ["Jwt:RefreshTokenExpirationDays"] = "7"
        };

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();

        return new JwtTokenService(configuration);
    }

    private static User CreateUser()
    {
        return new User
        {
            Id = 15,
            Username = "0012345679",
            Role = Role.Admin,
            IsActive = true
        };
    }

    private static TokenValidationParameters GetValidationParameters(
        string key = SecretKey)
    {
        return new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key)),

            ValidateIssuer = true,
            ValidIssuer = Issuer,

            ValidateAudience = true,
            ValidAudience = Audience,

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,

            RoleClaimType = ClaimTypes.Role
        };
    }

    #region Access Token

    [Fact]
    public void GenerateAccessToken_ShouldReturnValidJwt()
    {
        var user = CreateUser();

        var token = _service.GenerateAccessToken(user);

        Assert.False(string.IsNullOrWhiteSpace(token));

        var handler = new JwtSecurityTokenHandler();

        Assert.True(handler.CanReadToken(token));

        var jwt = handler.ReadJwtToken(token);

        Assert.Equal(Issuer, jwt.Issuer);
        Assert.Contains(Audience, jwt.Audiences);
    }

    [Fact]
    public void GenerateAccessToken_ShouldContainCorrectClaims()
    {
        var user = CreateUser();

        var token = _service.GenerateAccessToken(user);

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);

        Assert.Contains(jwt.Claims, x =>
            x.Type == JwtRegisteredClaimNames.Sub &&
            x.Value == user.Id.ToString());

        Assert.Contains(jwt.Claims, x =>
            x.Type == JwtRegisteredClaimNames.UniqueName &&
            x.Value == user.Username);

        Assert.Contains(jwt.Claims, x =>
            x.Type == ClaimTypes.Role &&
            x.Value == user.Role.ToString());
    }

    [Fact]
    public void GenerateAccessToken_ShouldHaveValidSignature()
    {
        var token = _service.GenerateAccessToken(CreateUser());

        var handler = new JwtSecurityTokenHandler();

        var principal = handler.ValidateToken(
            token,
            GetValidationParameters(),
            out var validatedToken);

        Assert.NotNull(principal);

        Assert.IsType<JwtSecurityToken>(validatedToken);
    }

    [Fact]
    public void GenerateAccessToken_ShouldRejectInvalidSignature()
    {
        var token = _service.GenerateAccessToken(CreateUser());

        var handler = new JwtSecurityTokenHandler();

        var wrongKey =
            "abcdef0123456789abcdef0123456789";

        Assert.Throws<SecurityTokenSignatureKeyNotFoundException>(() =>
        {
            handler.ValidateToken(
                token,
                GetValidationParameters(wrongKey),
                out _);
        });
    }

    [Fact]
    public void GenerateAccessToken_ShouldHaveCorrectExpiration()
    {
        var beforeGeneration = DateTime.UtcNow;

        var token = _service.GenerateAccessToken(CreateUser());

        var afterGeneration = DateTime.UtcNow;

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);

        Assert.NotNull(jwt.ValidTo);

        Assert.True(
            jwt.ValidTo >= beforeGeneration.AddMinutes(15).AddSeconds(-2));

        Assert.True(
            jwt.ValidTo <= afterGeneration.AddMinutes(15).AddSeconds(2));
    }

    [Fact]
    public void GenerateAccessToken_ExpiredToken_ShouldBeRejected()
    {
        var service = CreateService("-1");

        var token = service.GenerateAccessToken(CreateUser());

        var handler = new JwtSecurityTokenHandler();

        Assert.Throws<SecurityTokenExpiredException>(() =>
        {
            handler.ValidateToken(
                token,
                GetValidationParameters(),
                out _);
        });
    }

    #endregion

    #region Refresh Token

    [Fact]
    public void GenerateRefreshToken_ShouldReturnNonEmptyToken()
    {
        var token = _service.GenerateRefreshToken();

        Assert.False(string.IsNullOrWhiteSpace(token));
    }

    [Fact]
    public void GenerateRefreshToken_ShouldGenerateUniqueTokens()
    {
        var firstToken = _service.GenerateRefreshToken();
        var secondToken = _service.GenerateRefreshToken();

        Assert.NotEqual(firstToken, secondToken);
    }

    [Fact]
    public void GetRefreshTokenExpiry_ShouldReturnSevenDays()
    {
        var before = DateTime.UtcNow;

        var expiry = _service.GetRefreshTokenExpiry();

        var after = DateTime.UtcNow;

        Assert.InRange(
            expiry,
            before.AddDays(7),
            after.AddDays(7));
    }

    #endregion

    #region Expiration

    [Fact]
    public void GetAccessTokenExpiry_ShouldReturnFifteenMinutes()
    {
        var before = DateTime.UtcNow;

        var expiry = _service.GetAccessTokenExpiry();

        var after = DateTime.UtcNow;

        Assert.InRange(
            expiry,
            before.AddMinutes(15),
            after.AddMinutes(15));
    }

    #endregion
}