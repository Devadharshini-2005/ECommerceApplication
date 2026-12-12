using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ECommerce.Api.DTOs.Auth;
using Xunit;

namespace ECommerce.Tests.Integration;

public class AuthorizationIntegrationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthorizationIntegrationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Profile_ReturnsUnauthorized_WhenRequestIsAnonymous()
    {
        using var response = await _client.GetAsync("/api/account/profile");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CustomerDashboard_ReturnsOk_WhenCustomerTokenIsProvided()
    {
        var token = await RegisterAndGetTokenAsync("customer-dashboard");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await _client.GetAsync("/api/account/customer");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task AdminDashboard_ReturnsForbidden_WhenCustomerTokenIsProvided()
    {
        var token = await RegisterAndGetTokenAsync("admin-dashboard");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await _client.GetAsync("/api/account/admin");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CategoryCreation_ReturnsUnauthorized_WhenRequestIsAnonymous()
    {
        using var response = await _client.PostAsJsonAsync("/api/categories", new
        {
            categoryName = $"Anonymous-{Guid.NewGuid():N}",
            description = "Should not be created"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private async Task<string> RegisterAndGetTokenAsync(string name)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequestDto
        {
            FullName = name,
            Email = $"{name}-{Guid.NewGuid():N}@example.com",
            Password = "Password123!"
        });

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        return result!.Token;
    }
}
