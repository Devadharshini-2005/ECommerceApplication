using ECommerce.Api.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ECommerce.Tests;

public class DbSeederTests
{
    [Fact]
    public async Task SeedAsync_WithInMemoryProvider_StopsAtMigrationBecauseMigrationsAreRelationalOnly()
    {
        var options = new DbContextOptionsBuilder<ECommerceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var context = new ECommerceDbContext(options);

        await Assert.ThrowsAsync<InvalidOperationException>(() => DbSeeder.SeedAsync(context));

        Assert.Empty(await context.Users.ToListAsync());
    }
}
