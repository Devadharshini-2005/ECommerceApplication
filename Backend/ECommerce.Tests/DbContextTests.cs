using ECommerce.Api.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ECommerce.Tests;

public class DbContextTests
{
    [Fact]
    public void Context_ExposesDayOneSets()
    {
        var options = new DbContextOptionsBuilder<ECommerceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using var context = new ECommerceDbContext(options);

        Assert.NotNull(context.Users);
        Assert.NotNull(context.Categories);
        Assert.NotNull(context.Products);
    }
}
