
using OperationsManager.Api.Application.DTOs.Auth;
using OperationsManager.Api.Application.DTOs.User;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Domain.Entities;
using OperationsManager.Api.Domain.Enums;
using OperationsManager.Api.Domain.Exceptions;
using OperationsManager.Api.Domain.ValueObjects;
using OperationsManager.Api.Infrastructure.Services;

namespace OperationsManager.Api.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        IUserRepository userRepository,
        IEmployeeRepository employeeRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _userRepository = userRepository;
        _employeeRepository = employeeRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    #region Register

    public async Task<TokenDto> RegisterAsync(AuthDto dto)
    {
        if (await _userRepository.IsUsernameDuplicateAsync(dto.Username))
            throw new DuplicateException("این نام کاربری قبلاً ثبت شده است.");

        var nationalCode = new NationalCode(dto.Username);

        var employee = await _employeeRepository
            .SearchByNationalCodeAsync(nationalCode, true);

        if (employee == null)
        {
            var inactiveEmployee = await _employeeRepository
                .SearchByNationalCodeAsync(nationalCode, false);

            if (inactiveEmployee != null)
                throw new OperationNotAllowedException(
                    "برای پرسنل غیرفعال امکان ساخت حساب وجود ندارد.");

            throw new NotFoundException("پرسنلی با این کد ملی یافت نشد.");
        }

        if (await _userRepository.HasEmployeeAccountAsync(employee.Id))
            throw new DuplicateException("این پرسنل قبلاً حساب کاربری دارد.");

        var user = new User
        {
            Username = nationalCode.Value,
            PasswordHash = _passwordHasher.Hash(dto.Password),
            EmployeeId = employee.Id,
            Role = Role.Employee,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var refreshToken = _jwtTokenService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime =
            _jwtTokenService.GetRefreshTokenExpiry();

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

    public async Task<TokenDto> LoginAsync(AuthDto dto)
    {
        var user = await _userRepository.GetByUsernameAsync(dto.Username);

        if (user == null ||
            !user.IsActive ||
            !_passwordHasher.Verify(dto.Password, user.PasswordHash))
        {
            throw new AuthenticationException(
                "نام کاربری یا رمز عبور اشتباه است.");
        }
        if (!user.IsActive)
            throw new OperationNotAllowedException(
                "حساب کاربری غیرفعال است.");

        var employee = await _employeeRepository.GetByIdAsync(user.EmployeeId);

        if (employee == null || !employee.IsActive)
            throw new AuthenticationException(
                "حساب کاربری به دلیل غیرفعال بودن پرسنل قابل استفاده نیست.");

        var refreshToken = _jwtTokenService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime =
            _jwtTokenService.GetRefreshTokenExpiry();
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
            throw new AuthenticationException(
                "Refresh Token نامعتبر یا منقضی شده است.");
        }

        var employee = await _employeeRepository.GetByIdAsync(user.EmployeeId);

        if (employee == null || !employee.IsActive)
            throw new AuthenticationException(
                "حساب کاربری به دلیل غیرفعال بودن پرسنل قابل استفاده نیست.");

        var newRefreshToken = _jwtTokenService.GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiryTime =
            _jwtTokenService.GetRefreshTokenExpiry();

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
