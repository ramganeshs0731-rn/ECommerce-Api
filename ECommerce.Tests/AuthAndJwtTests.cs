using System.IdentityModel.Tokens.Jwt;
using System.Reflection;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Moq;
using Xunit;
using ECommerce.Api.Controllers;
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories;
using ECommerce.Api.Security;
using ECommerce.Api.Services;

namespace ECommerce.Tests;

public class AuthAndJwtTests
{
    private readonly Mock<IUserRepository> _mockUserRepo;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly AuthService _authService;
    private readonly IConfiguration _configuration;

    public AuthAndJwtTests()
    {
        _mockUserRepo = new Mock<IUserRepository>();
        _passwordHasher = new Pbkdf2PasswordHasherService();

        _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "SuperSecretTestKeyForJwtTokenGeneration12345!",
                ["Jwt:Issuer"] = "ECommerce.Api",
                ["Jwt:Audience"] = "ECommerce.Client",
                ["Jwt:ExpiryMinutes"] = "60"
            })
            .Build();

        _jwtTokenService = new JwtTokenService(_configuration);
        _authService = new AuthService(_mockUserRepo.Object, _passwordHasher, _jwtTokenService);
    }

    [Fact]
    public async Task RegisterAsync_ValidCustomer_HashesPasswordAndReturnsToken()
    {
        var dto = new RegisterRequestDto("Asha", "asha@example.com", "StrongPass123!");
        _mockUserRepo.Setup(r => r.ExistsByEmailAsync("asha@example.com")).ReturnsAsync(false);
        _mockUserRepo.Setup(r => r.AddAsync(It.IsAny<User>()))
            .ReturnsAsync((User u) => { u.UserId = 10; return u; });

        var response = await _authService.RegisterAsync(dto);

        Assert.Equal(10, response.UserId);
        Assert.Equal("Asha", response.FullName);
        Assert.Equal("Customer", response.Role);
        Assert.False(string.IsNullOrWhiteSpace(response.Token));
        _mockUserRepo.Verify(r => r.AddAsync(It.Is<User>(u =>
            u.PasswordHash != "StrongPass123!" &&
            _passwordHasher.VerifyPassword("StrongPass123!", u.PasswordHash)
        )), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmail_ThrowsInvalidOperationException()
    {
        var dto = new RegisterRequestDto("Asha", "asha@example.com", "StrongPass123!");
        _mockUserRepo.Setup(r => r.ExistsByEmailAsync("asha@example.com")).ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _authService.RegisterAsync(dto));
        _mockUserRepo.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsJwtWithRoleClaim()
    {
        var hash = _passwordHasher.HashPassword("AdminPass123!");
        var adminUser = new User
        {
            UserId = 1,
            FullName = "Store Admin",
            Email = "admin@ecommerce.local",
            PasswordHash = hash,
            Role = "Admin",
            CreatedAt = DateTime.UtcNow
        };

        _mockUserRepo.Setup(r => r.GetByEmailAsync("admin@ecommerce.local")).ReturnsAsync(adminUser);

        var response = await _authService.LoginAsync(new LoginRequestDto("admin@ecommerce.local", "AdminPass123!"));

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(response.Token);
        var roleClaim = jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

        Assert.Equal("Admin", roleClaim);
        Assert.Equal("Store Admin", response.FullName);
        Assert.Equal("admin@ecommerce.local", response.Email);
    }

    [Fact]
    public async Task LoginAsync_InvalidPassword_ThrowsUnauthorizedAccessException()
    {
        var hash = _passwordHasher.HashPassword("CorrectPass123!");
        var user = new User
        {
            UserId = 2,
            FullName = "Demo Customer",
            Email = "customer@ecommerce.local",
            PasswordHash = hash,
            Role = "Customer",
            CreatedAt = DateTime.UtcNow
        };

        _mockUserRepo.Setup(r => r.GetByEmailAsync("customer@ecommerce.local")).ReturnsAsync(user);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _authService.LoginAsync(new LoginRequestDto("customer@ecommerce.local", "WrongPass999!")));
    }

    [Fact]
    public void TokenValidation_ExpiredToken_FailsValidation()
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expiredToken = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
            issuer: "ECommerce.Api",
            audience: "ECommerce.Client",
            claims: [new Claim(ClaimTypes.Role, "Customer")],
            notBefore: DateTime.UtcNow.AddMinutes(-20),
            expires: DateTime.UtcNow.AddMinutes(-5),
            signingCredentials: creds
        ));

        var handler = new JwtSecurityTokenHandler();
        var parameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "ECommerce.Api",
            ValidAudience = "ECommerce.Client",
            IssuerSigningKey = key,
            ClockSkew = TimeSpan.Zero
        };

        Assert.Throws<SecurityTokenExpiredException>(() =>
            handler.ValidateToken(expiredToken, parameters, out _));
    }

    [Fact]
    public void TokenValidation_TamperedToken_FailsValidation()
    {
        var user = new User { UserId = 1, FullName = "Store Admin", Email = "admin@ecommerce.local", Role = "Admin" };
        var (token, _) = _jwtTokenService.GenerateToken(user);
        var tamperedToken = token + "tampered";

        var handler = new JwtSecurityTokenHandler();
        var parameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "ECommerce.Api",
            ValidAudience = "ECommerce.Client",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!)),
            ClockSkew = TimeSpan.Zero
        };

        Assert.ThrowsAny<SecurityTokenException>(() =>
            handler.ValidateToken(tamperedToken, parameters, out _));
    }

    [Theory]
    [InlineData(typeof(InventoryController))]
    [InlineData(typeof(DashboardController))]
    public void AdminControllers_RequireAdminRole(Type controllerType)
    {
        var authorizeAttr = controllerType.GetCustomAttribute<AuthorizeAttribute>(inherit: true);

        Assert.NotNull(authorizeAttr);
        Assert.Equal("Admin", authorizeAttr.Roles);
    }

    [Theory]
    [InlineData(typeof(InventoryController))]
    [InlineData(typeof(DashboardController))]
    public void AdminControllerActions_DoNotAllowAnonymous(Type controllerType)
    {
        var publicActions = controllerType
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly);

        Assert.NotEmpty(publicActions);
        Assert.All(publicActions, method =>
            Assert.Null(method.GetCustomAttribute<AllowAnonymousAttribute>(inherit: true)));
    }
}