using OperationsManager.Api.Application.DTOs.Auth;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Infrastructure.Services;

namespace OperationsManager.Api.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly PasswordHasher _passwordHasher;
    private readonly JwtTokenService _jwtTokenService;

    public AuthService(
        IUserRepository userRepository,
        IEmployeeRepository employeeRepository,
        PasswordHasher passwordHasher,
        JwtTokenService jwtTokenService)
    {
        _userRepository = userRepository;
        _employeeRepository = employeeRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    #region Register

    public async Task<TokenDto> RegisterAsync(RegisterDto dto)
    {
        if (await _userRepository.IsUsernameDuplicateAsync(dto.Username))
            throw new DuplicateException("این نام کاربری قبلاً ثبت شده است.");

        if (dto.EmployeeId.HasValue)
        {
            var employee = await _employeeRepository.GetByIdAsync(dto.EmployeeId.Value);

            if (employee == null)
                throw new NotFoundException("پرسنل موردنظر یافت نشد.");

            if (!employee.IsActive)
                throw new OperationNotAllowedException("برای پرسنل غیرفعال امکان ساخت حساب وجود ندارد.");

            if (await _userRepository.HasEmployeeAccountAsync(dto.EmployeeId.Value))
                throw new DuplicateException("این پرسنل قبلاً حساب کاربری دارد.");
        }

        var user = new User
        {
            Username = dto.Username,
            PasswordHash = _passwordHasher.Hash(dto.Password),
            EmployeeId = dto.EmployeeId,
            Role = "User",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var refreshToken = _jwtTokenService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = _jwtTokenService.GetRefreshTokenExpiry();

        await _userRepository.AddAsync(user);

        return new TokenDto
        {
            AccessToken = _jwtTokenService.GenerateAccessToken(user),
            RefreshToken = refreshToken,
            AccessTokenExpiry = _jwtTokenService.GetAccessTokenExpiry()
        };
    }

    #endregion

    #region Login

    public async Task<TokenDto> LoginAsync(LoginDto dto)
    {
        var user = await _userRepository.GetByUsernameAsync(dto.Username);

        if (user == null ||
            !user.IsActive ||
            !_passwordHasher.Verify(dto.Password, user.PasswordHash))
        {
            throw new AuthenticationException("نام کاربری یا رمز عبور اشتباه است.");
        }

        var refreshToken = _jwtTokenService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = _jwtTokenService.GetRefreshTokenExpiry();
        user.LastLoginAt = DateTime.UtcNow;

        await _userRepository.UpdateAsync(user);

        return new TokenDto
        {
            AccessToken = _jwtTokenService.GenerateAccessToken(user),
            RefreshToken = refreshToken,
            AccessTokenExpiry = _jwtTokenService.GetAccessTokenExpiry()
        };
    }

    #endregion

    #region Refresh

    public async Task<TokenDto> RefreshTokenAsync(string refreshToken)
    {
        var user = await _userRepository.GetByRefreshTokenAsync(refreshToken);

        if (user == null ||
            !user.IsActive ||
            user.RefreshTokenExpiryTime == null ||
            user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            throw new AuthenticationException("Refresh Token نامعتبر یا منقضی شده است.");
        }

        var newRefreshToken = _jwtTokenService.GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiryTime = _jwtTokenService.GetRefreshTokenExpiry();

        await _userRepository.UpdateAsync(user);

        return new TokenDto
        {
            AccessToken = _jwtTokenService.GenerateAccessToken(user),
            RefreshToken = newRefreshToken,
            AccessTokenExpiry = _jwtTokenService.GetAccessTokenExpiry()
        };
    }

    #endregion

    #region Logout

    public async Task LogoutAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
            throw new NotFoundException("حساب کاربری موردنظر یافت نشد.");

        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;

        await _userRepository.UpdateAsync(user);
    }

    #endregion
}