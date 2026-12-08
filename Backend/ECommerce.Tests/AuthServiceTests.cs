
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ECommerce.Api.DTOs.Auth;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Implementations;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace ECommerce.Tests;

public class AuthServiceTests
{
    private readonly Mock<IAuthRepository> repository = new();

    private readonly IConfiguration configuration =
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "ThisIsMyTestSecretKeyForJwtTesting123456",
                ["Jwt:Issuer"] = "ECommerceTest",
                ["Jwt:Audience"] = "ECommerceTestUsers"
            })
            .Build();

    private AuthService CreateService()
    {
        return new AuthService(repository.Object, configuration);
    }

    [Fact]
    public async Task Register_ReturnsToken_WhenDetailsAreValid()
    {
        repository.Setup(r => r.EmailExistsAsync("test@gmail.com"))
            .ReturnsAsync(false);

        repository.Setup(r => r.AddAsync(It.IsAny<User>()))
            .Callback<User>(user => user.UserId = 1)
            .Returns(Task.CompletedTask);

        var service = CreateService();

        var request = new RegisterRequestDto
        {
            FullName = "Test User",
            Email = "test@gmail.com",
            Password = "Password@123"
        };

        var result = await service.RegisterAsync(request);

        Assert.NotNull(result);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
        Assert.Equal(1, result.UserId);
        Assert.Equal("Test User", result.FullName);
        Assert.Equal("test@gmail.com", result.Email);
        Assert.Equal("Customer", result.Role);

        repository.Verify(
            r => r.AddAsync(It.IsAny<User>()),
            Times.Once);
    }

    [Fact]
    public async Task Register_ThrowsException_WhenEmailAlreadyExists()
    {
        repository.Setup(r => r.EmailExistsAsync("test@gmail.com"))
            .ReturnsAsync(true);

        var service = CreateService();

        var request = new RegisterRequestDto
        {
            FullName = "Test User",
            Email = "test@gmail.com",
            Password = "Password@123"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.RegisterAsync(request));

        repository.Verify(
            r => r.AddAsync(It.IsAny<User>()),
            Times.Never);
    }

    [Fact]
    public async Task Register_NormalizesEmailAndFullName()
    {
        repository.Setup(r => r.EmailExistsAsync("test@gmail.com"))
            .ReturnsAsync(false);

        User? savedUser = null;

        repository.Setup(r => r.AddAsync(It.IsAny<User>()))
            .Callback<User>(user =>
            {
                user.UserId = 2;
                savedUser = user;
            })
            .Returns(Task.CompletedTask);

        var service = CreateService();

        var request = new RegisterRequestDto
        {
            FullName = "  Test User  ",
            Email = "  TEST@GMAIL.COM  ",
            Password = "Password@123"
        };

        await service.RegisterAsync(request);

        Assert.NotNull(savedUser);
        Assert.Equal("Test User", savedUser.FullName);
        Assert.Equal("test@gmail.com", savedUser.Email);
    }

    [Fact]
    public async Task Register_StoresHashedPassword_NotPlainText()
    {
        repository.Setup(r => r.EmailExistsAsync(It.IsAny<string>()))
            .ReturnsAsync(false);

        User? savedUser = null;

        repository.Setup(r => r.AddAsync(It.IsAny<User>()))
            .Callback<User>(user => savedUser = user)
            .Returns(Task.CompletedTask);

        var service = CreateService();

        var request = new RegisterRequestDto
        {
            FullName = "Test User",
            Email = "test@gmail.com",
            Password = "Password@123"
        };

        await service.RegisterAsync(request);

        Assert.NotNull(savedUser);
        Assert.NotEqual(request.Password, savedUser.PasswordHash);

        var hasher = new PasswordHasher<User>();

        var verification = hasher.VerifyHashedPassword(
            savedUser,
            savedUser.PasswordHash,
            request.Password);

        Assert.Equal(
            PasswordVerificationResult.Success,
            verification);
    }

    [Fact]
    public async Task Login_ReturnsToken_WhenCredentialsAreCorrect()
    {
        var user = new User
        {
            UserId = 10,
            FullName = "Test User",
            Email = "test@gmail.com",
            Role = "Customer"
        };

        var hasher = new PasswordHasher<User>();
        user.PasswordHash = hasher.HashPassword(
            user,
            "Password@123");

        repository.Setup(r => r.GetByEmailAsync("test@gmail.com"))
            .ReturnsAsync(user);

        var service = CreateService();

        var request = new LoginRequestDto
        {
            Email = "test@gmail.com",
            Password = "Password@123"
        };

        var result = await service.LoginAsync(request);

        Assert.NotNull(result);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
        Assert.Equal(10, result.UserId);
        Assert.Equal("Test User", result.FullName);
        Assert.Equal("Customer", result.Role);
    }

    [Fact]
    public async Task Login_ReturnsNull_WhenPasswordIsIncorrect()
    {
        var user = new User
        {
            UserId = 10,
            FullName = "Test User",
            Email = "test@gmail.com"
        };

        var hasher = new PasswordHasher<User>();
        user.PasswordHash = hasher.HashPassword(
            user,
            "Password@123");

        repository.Setup(r => r.GetByEmailAsync("test@gmail.com"))
            .ReturnsAsync(user);

        var service = CreateService();

        var request = new LoginRequestDto
        {
            Email = "test@gmail.com",
            Password = "WrongPassword@123"
        };

        var result = await service.LoginAsync(request);

        Assert.Null(result);
    }

    [Fact]
    public async Task Login_ReturnsNull_WhenEmailDoesNotExist()
    {
        repository.Setup(r => r.GetByEmailAsync("unknown@gmail.com"))
            .ReturnsAsync((User?)null);

        var service = CreateService();

        var request = new LoginRequestDto
        {
            Email = "unknown@gmail.com",
            Password = "Password@123"
        };

        var result = await service.LoginAsync(request);

        Assert.Null(result);
    }

    [Fact]
    public async Task Login_NormalizesEmail_BeforeSearching()
    {
        var user = new User
        {
            UserId = 10,
            FullName = "Test User",
            Email = "test@gmail.com"
        };

        var hasher = new PasswordHasher<User>();
        user.PasswordHash = hasher.HashPassword(
            user,
            "Password@123");

        repository.Setup(r => r.GetByEmailAsync("test@gmail.com"))
            .ReturnsAsync(user);

        var service = CreateService();

        var request = new LoginRequestDto
        {
            Email = "  TEST@GMAIL.COM  ",
            Password = "Password@123"
        };

        var result = await service.LoginAsync(request);

        Assert.NotNull(result);

        repository.Verify(
            r => r.GetByEmailAsync("test@gmail.com"),
            Times.Once);
    }


    [Fact]
    public async Task Register_GeneratesJwtWithCorrectClaims()
    {
        repository.Setup(r => r.EmailExistsAsync(It.IsAny<string>()))
            .ReturnsAsync(false);

        repository.Setup(r => r.AddAsync(It.IsAny<User>()))
            .Callback<User>(user => user.UserId = 25)
            .Returns(Task.CompletedTask);

        var service = CreateService();

        var request = new RegisterRequestDto
        {
            FullName = "Test User",
            Email = "test@gmail.com",
            Password = "Password@123"
        };

        var result = await service.RegisterAsync(request);

        var handler = new JwtSecurityTokenHandler
        {
            MapInboundClaims = false
        };

        var token = handler.ReadJwtToken(result.Token);

        Assert.Equal("ECommerceTest", token.Issuer);
        Assert.Contains("ECommerceTestUsers", token.Audiences);

        Assert.Equal("25",
    token.Claims.First(c =>
        c.Type == ClaimTypes.NameIdentifier).Value);

        Assert.Equal("Test User",
            token.Claims.First(c =>
                c.Type == ClaimTypes.Name).Value);

        Assert.Equal("test@gmail.com",
            token.Claims.First(c =>
                c.Type == ClaimTypes.Email).Value);

        Assert.Equal("Customer",
            token.Claims.First(c =>
                c.Type == ClaimTypes.Role).Value);
        Assert.True(token.ValidTo > DateTime.UtcNow);
    }

}
