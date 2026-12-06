using ECommerce.Api.Data;
using ECommerce.Api.Entities;
using ECommerce.Api.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ECommerce.Tests;

public class ProductServiceTests
{
    [Fact]
    public async Task GetAllAsync_ReturnsProductsInNameOrder()
    {
        var options = new DbContextOptionsBuilder<ECommerceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var context = new ECommerceDbContext(options);
        context.Products.AddRange(
            new Product { ProductName = "Tablet", Price = 100, StockQuantity = 2, CategoryId = 1 },
            new Product { ProductName = "Laptop", Price = 200, StockQuantity = 3, CategoryId = 1 });
        await context.SaveChangesAsync();

        var service = new ProductService(context);
        var result = await service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Laptop", result[0].ProductName);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEmptyListWhenNoProductsExist()
    {
        var options = new DbContextOptionsBuilder<ECommerceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var context = new ECommerceDbContext(options);

        var result = await new ProductService(context).GetAllAsync();

        Assert.Empty(result);
    }
}
