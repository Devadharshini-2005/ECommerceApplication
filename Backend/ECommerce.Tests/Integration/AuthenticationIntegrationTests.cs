using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ECommerce.Api.DTOs.Auth;
using Xunit;

namespace ECommerce.Tests.Integration;

public class AuthenticationIntegrationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthenticationIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_ReturnsOkWithCustomerToken_WhenRequestIsValid()
    {
        var email = $"customer-{Guid.NewGuid():N}@example.com";
        var request = new RegisterRequestDto
        {
            FullName = "Integration Customer",
            Email = email,
            Password = "Password123!"
        };

        using var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(result);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
        Assert.Equal(email, result.Email);
        Assert.Equal("Customer", result.Role);
    }

    [Fact]
    public async Task Register_ReturnsConflict_WhenEmailAlreadyExists()
    {
        var email = $"duplicate-{Guid.NewGuid():N}@example.com";
        var request = new RegisterRequestDto
        {
            FullName = "Duplicate Customer",
            Email = email,
            Password = "Password123!"
        };

        var firstResponse = await _client.PostAsJsonAsync("/api/auth/register", request);
        using var duplicateResponse = await _client.PostAsJsonAsync("/api/auth/register", request);

        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicateResponse.StatusCode);
        var body = await duplicateResponse.Content.ReadAsStringAsync();
        Assert.Contains("Email already registered", body);
    }

    [Fact]
    public async Task Login_ReturnsToken_WhenCredentialsAreValid()
    {
        var email = $"login-{Guid.NewGuid():N}@example.com";
        var password = "Password123!";
        var registration = new RegisterRequestDto
        {
            FullName = "Login Customer",
            Email = email,
            Password = password
        };

        await _client.PostAsJsonAsync("/api/auth/register", registration);
        using var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequestDto
        {
            Email = email,
            Password = password
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(result);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
        Assert.Equal("Customer", result.Role);
        Assert.True(result.ExpiresAt > DateTime.UtcNow);
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WhenCredentialsAreInvalid()
    {
        var email = $"invalid-login-{Guid.NewGuid():N}@example.com";
        await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequestDto
        {
            FullName = "Invalid Login Customer",
            Email = email,
            Password = "Password123!"
        });

        using var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequestDto
        {
            Email = email,
            Password = "WrongPassword123!"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(body);
        Assert.Equal("Invalid email or password.", document.RootElement.GetProperty("message").GetString());
    }
}
