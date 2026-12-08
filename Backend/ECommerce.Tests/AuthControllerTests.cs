using ECommerce.Api.Controllers;
using ECommerce.Api.DTOs.Auth;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace ECommerce.Tests;

public class AuthControllerTests
{
    private readonly Mock<IAuthService> service = new();

    [Fact]
    public async Task Register_ReturnsOkWithResponse_WhenRegistrationSucceeds()
    {
        var request = new RegisterRequestDto { FullName = "Test User", Email = "test@example.com", Password = "Password@123" };
        var response = new AuthResponseDto { UserId = 1, FullName = request.FullName, Email = request.Email, Role = "Customer", Token = "token" };
        service.Setup(s => s.RegisterAsync(request)).ReturnsAsync(response);
        var controller = new AuthController(service.Object);

        var result = await controller.Register(request);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(response, ok.Value);
        service.Verify(s => s.RegisterAsync(request), Times.Once);
    }

    [Fact]
    public async Task Register_ReturnsConflict_WhenServiceRejectsDuplicate()
    {
        var request = new RegisterRequestDto { FullName = "Test User", Email = "test@example.com", Password = "Password@123" };
        service.Setup(s => s.RegisterAsync(request)).ThrowsAsync(new InvalidOperationException("Email already exists"));
        var controller = new AuthController(service.Object);

        var result = await controller.Register(request);

        var conflict = Assert.IsType<ConflictObjectResult>(result);
        Assert.Equal(409, conflict.StatusCode);
        Assert.Equal("Email already exists", conflict.Value!.GetType().GetProperty("message")!.GetValue(conflict.Value));
    }

    [Fact]
    public async Task Login_ReturnsOkWithResponse_WhenCredentialsAreValid()
    {
        var request = new LoginRequestDto { Email = "test@example.com", Password = "Password@123" };
        var response = new AuthResponseDto { UserId = 1, Email = request.Email, Token = "token" };
        service.Setup(s => s.LoginAsync(request)).ReturnsAsync(response);
        var controller = new AuthController(service.Object);

        var result = await controller.Login(request);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(response, ok.Value);
        service.Verify(s => s.LoginAsync(request), Times.Once);
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WhenCredentialsAreInvalid()
    {
        var request = new LoginRequestDto { Email = "test@example.com", Password = "wrong" };
        service.Setup(s => s.LoginAsync(request)).ReturnsAsync((AuthResponseDto?)null);
        var controller = new AuthController(service.Object);

        var result = await controller.Login(request);

        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
        Assert.Equal("Invalid email or password.", unauthorized.Value!.GetType().GetProperty("message")!.GetValue(unauthorized.Value));
    }
}
