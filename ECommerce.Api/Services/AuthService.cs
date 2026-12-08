using Microsoft.EntityFrameworkCore;
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories;
using ECommerce.Api.Security;

namespace ECommerce.Api.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasherService passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
    {
        var fullName = dto.Name.Trim();
        var email = dto.Email.Trim().ToLowerInvariant();
        var role = string.IsNullOrWhiteSpace(dto.Role) ? "Customer" : dto.Role.Trim();

        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Name is required.");

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("A valid email is required.");

        if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 8)
            throw new ArgumentException("Password must be at least 8 characters long.");

        if (role is not ("Customer" or "Admin"))
            throw new ArgumentException("Role must be either Customer or Admin.");

        if (await _userRepository.ExistsByEmailAsync(email))
            throw new InvalidOperationException($"A user with email '{email}' already exists.");

        var user = new User
        {
            FullName = fullName,
            Email = email,
            PasswordHash = _passwordHasher.HashPassword(dto.Password),
            Role = role,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            var created = await _userRepository.AddAsync(user);
            var (token, expiresAtUtc) = _jwtTokenService.GenerateToken(created);

            return new AuthResponseDto(
                created.UserId,
                created.FullName,
                created.Email,
                created.Role,
                token,
                expiresAtUtc
            );
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException(
                "Could not save user record. Verify column sizes, role values, and unique email constraints.",
                ex);
        }
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(dto.Password))
            throw new UnauthorizedAccessException("Invalid email or password.");

        var user = await _userRepository.GetByEmailAsync(email);
        if (user is null)
            throw new UnauthorizedAccessException("Invalid email or password.");

        if (!_passwordHasher.VerifyPassword(dto.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        var (token, expiresAtUtc) = _jwtTokenService.GenerateToken(user);

        return new AuthResponseDto(
            user.UserId,
            user.FullName,
            user.Email,
            user.Role,
            token,
            expiresAtUtc
        );
    }
}