using ECommerce.Api.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ECommerce.Tests;

public class DatabaseConnectionTests
{
    [Fact]
    public async Task SqlServerConnection_WhenOptedIn_IsReachable()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("ECOMMERCE_TEST_SQL"), "true",
                StringComparison.OrdinalIgnoreCase))
        {
            return; // SQL integration test is opt-in; regular test suite remains portable.
        }

        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? throw new InvalidOperationException("Set ConnectionStrings__DefaultConnection.");

        var options = new DbContextOptionsBuilder<ECommerceDbContext>()
            .UseSqlServer(connection).Options;
        await using var context = new ECommerceDbContext(options);

        Assert.True(await context.Database.CanConnectAsync());
    }
}
