using ECommerce.Api.Controllers;
using ECommerce.Api.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace ECommerce.Tests;

public class HealthControllerTests
{
    [Fact]
    public async Task Get_ReturnsOk_WhenDatabaseIsConnected()
    {
        var options = new DbContextOptionsBuilder<ECommerceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var context = new ECommerceDbContext(options);
        var controller = new HealthController(context, NullLogger<HealthController>.Instance);

        var result = await controller.Get(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(StatusCodes.Status200OK, ok.StatusCode ?? StatusCodes.Status200OK);
        Assert.Equal("Running", GetProperty(ok.Value!, "ApiStatus"));
        Assert.Equal("Connected", GetProperty(ok.Value!, "DatabaseStatus"));
        Assert.IsType<DateTime>(GetProperty(ok.Value!, "Time"));
    }

    [Fact]
    public async Task Get_ReturnsServiceUnavailable_WhenDatabaseCheckThrows()
    {
        var options = new DbContextOptionsBuilder<ECommerceDbContext>().Options;
        await using var context = new ECommerceDbContext(options);
        var controller = new HealthController(context, NullLogger<HealthController>.Instance);

        var result = await controller.Get(CancellationToken.None);

        var unavailable = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status503ServiceUnavailable, unavailable.StatusCode);
        Assert.Equal("Running", GetProperty(unavailable.Value!, "ApiStatus"));
        Assert.Equal("Disconnected", GetProperty(unavailable.Value!, "DatabaseStatus"));
    }

    private static object? GetProperty(object value, string name) => value.GetType().GetProperty(name)!.GetValue(value);
}
