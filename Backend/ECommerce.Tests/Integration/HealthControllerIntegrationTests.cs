
using System.Net;
using System.Text.Json;
using Xunit;

namespace ECommerce.Tests.Integration;

public class HealthControllerIntegrationTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public HealthControllerIntegrationTests(
        CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetHealth_ReturnsRunningApiStatus()
    {
        using var client = _factory.CreateClient();

        using var response = await client.GetAsync("/api/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("Running", document.RootElement.GetProperty("apiStatus").GetString());
    }

    [Fact]
    public async Task GetHealth_ReturnsOk_WhenDatabaseIsConnected()
    {
        // Arrange
        await _factory.InitializeDatabaseAsync();

        using var client = _factory.CreateClient();

        // Act
        using var response = await client.GetAsync("/api/health");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(content);

        var root = document.RootElement;

        Assert.Equal(
            "Running",
            root.GetProperty("apiStatus").GetString());

        Assert.Equal(
            "Connected",
            root.GetProperty("databaseStatus").GetString());

        Assert.True(root.TryGetProperty("time", out _));
    }
}
