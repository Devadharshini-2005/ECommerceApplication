using ECommerce.Api.Data;
using ECommerce.Api.Entities;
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
        Assert.NotNull(context.Carts);
        Assert.NotNull(context.CartItems);
        Assert.NotNull(context.Orders);
        Assert.NotNull(context.OrderItems);
        Assert.NotNull(context.Payments);
        Assert.NotNull(context.Inventories);
    }

    [Fact]
    public void Model_ConfiguresKeysIndexesAndRelationships()
    {
        var options = new DbContextOptionsBuilder<ECommerceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using var context = new ECommerceDbContext(options);

        var cart = context.Model.FindEntityType(typeof(Cart))!;
        var cartUserIndex = Assert.Single(cart.GetIndexes(), index => index.Properties.Single().Name == nameof(Cart.UserId));
        Assert.True(cartUserIndex.IsUnique);

        var cartUserForeignKey = Assert.Single(cart.GetForeignKeys(), foreignKey => foreignKey.Properties.Single().Name == nameof(Cart.UserId));
        Assert.Equal(DeleteBehavior.Cascade, cartUserForeignKey.DeleteBehavior);

        var product = context.Model.FindEntityType(typeof(Product))!;
        var productCategoryForeignKey = Assert.Single(product.GetForeignKeys(), foreignKey => foreignKey.Properties.Single().Name == nameof(Product.CategoryId));
        Assert.Equal(DeleteBehavior.Restrict, productCategoryForeignKey.DeleteBehavior);

        var payment = context.Model.FindEntityType(typeof(Payment))!;
        var paymentOrderIndex = Assert.Single(payment.GetIndexes(), index => index.Properties.Single().Name == nameof(Payment.OrderId));
        Assert.True(paymentOrderIndex.IsUnique);
    }
}
