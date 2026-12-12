using ECommerce.Api.Data;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Implementations;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ECommerce.Tests;

public class CartOrderRepositoryTests
{
    [Fact]
    public async Task CartRepository_GetByUserId_LoadsOnlyThatUsersCartAndProductNavigation()
    {
        await using var context = CreateContext();
        var category = new Category { CategoryName = "Electronics" };
        var product = new Product { ProductName = "Phone", Price = 10m, StockQuantity = 5, Category = category, IsActive = true };
        context.Products.Add(product);
        context.Carts.AddRange(
            new Cart { CartId = 1, UserId = 10, CartItems = new List<CartItem> { new() { Product = product, Quantity = 2 } } },
            new Cart { CartId = 2, UserId = 20 });
        await context.SaveChangesAsync();

        var result = await new CartRepository(context).GetByUserIdAsync(10);

        Assert.NotNull(result);
        Assert.Equal(10, result.UserId);
        var item = Assert.Single(result.CartItems);
        Assert.Equal("Phone", item.Product!.ProductName);
    }

    [Fact]
    public async Task CartRepository_CreateAddAndRemovePersistChanges()
    {
        await using var context = CreateContext();
        var repository = new CartRepository(context);
        var cart = await repository.CreateAsync(new Cart { UserId = 10 });
        var item = new CartItem { CartId = cart.CartId, ProductId = 5, Quantity = 2 };

        await repository.AddItemAsync(item);
        await repository.SaveChangesAsync();
        Assert.NotNull(await context.CartItems.FindAsync(item.CartItemId));

        await repository.RemoveItemAsync(item);
        await repository.SaveChangesAsync();

        Assert.Null(await context.CartItems.FindAsync(item.CartItemId));
    }

    [Fact]
    public async Task OrderRepository_GetOrderById_LoadsItemsAndPayment()
    {
        await using var context = CreateContext();
        var customer = new User
        {
            UserId = 10,
            FullName = "Customer",
            Email = "customer@example.com",
            PasswordHash = "hash",
            Role = "Customer"
        };
        context.Users.Add(customer);
        context.Orders.Add(new Order
        {
            OrderId = 1,
            UserId = 10,
            User = customer,
            Status = "Confirmed",
            Subtotal = 10m,
            ShippingFee = 50m,
            TotalAmount = 60m,
            OrderItems = new List<OrderItem> { new() { ProductId = 3, ProductName = "Phone", UnitPrice = 10m, Quantity = 1 } },
            Payment = new Payment { PaymentMethod = "Card", PaymentStatus = "Successful", Amount = 60m }
        });
        await context.SaveChangesAsync();

        var result = await new OrderRepository(context).GetOrderByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Phone", Assert.Single(result.OrderItems).ProductName);
        Assert.Equal("Successful", result.Payment!.PaymentStatus);
    }

    [Fact]
    public async Task OrderRepository_GetOrdersByUserId_FiltersAndOrdersByNewestFirst()
    {
        await using var context = CreateContext();
        context.Orders.AddRange(
            new Order { OrderId = 1, UserId = 10, OrderDate = new DateTime(2026, 1, 1), Status = "Pending" },
            new Order { OrderId = 2, UserId = 10, OrderDate = new DateTime(2026, 1, 2), Status = "Confirmed" },
            new Order { OrderId = 3, UserId = 20, OrderDate = new DateTime(2026, 1, 3), Status = "Confirmed" });
        await context.SaveChangesAsync();

        var result = await new OrderRepository(context).GetOrdersByUserIdAsync(10);

        Assert.Equal(new[] { 2, 1 }, result.Select(order => order.OrderId));
        Assert.All(result, order => Assert.Equal(10, order.UserId));
    }

    [Fact]
    public async Task OrderRepository_GetAllOrders_LoadsCustomerItemsAndPaymentNewestFirst()
    {
        await using var context = CreateContext();
        var customer = new User
        {
            UserId = 10,
            FullName = "Customer",
            Email = "customer@example.com",
            PasswordHash = "hash",
            Role = "Customer"
        };
        context.Users.Add(customer);
        context.Orders.AddRange(
            new Order
            {
                OrderId = 1,
                UserId = 10,
                User = customer,
                OrderDate = new DateTime(2026, 1, 1),
                Status = "Confirmed",
                OrderItems = new List<OrderItem>
                {
                    new() { ProductId = 3, ProductName = "Phone", UnitPrice = 10m, Quantity = 1 }
                },
                Payment = new Payment
                {
                    PaymentMethod = "Card",
                    PaymentStatus = "Successful",
                    Amount = 60m
                }
            },
            new Order
            {
                OrderId = 2,
                UserId = 10,
                User = customer,
                OrderDate = new DateTime(2026, 1, 2),
                Status = "Shipped"
            });
        await context.SaveChangesAsync();

        var result = await new OrderRepository(context).GetAllOrdersAsync();

        Assert.Equal(new[] { 2, 1 }, result.Select(order => order.OrderId));
        Assert.Equal("Customer", result[1].User!.FullName);
        Assert.Equal("Phone", Assert.Single(result[1].OrderItems).ProductName);
        Assert.Equal("Successful", result[1].Payment!.PaymentStatus);
    }

    [Fact]
    public async Task OrderRepository_AddOrderAndSaveChanges_PersistsOrder()
    {
        await using var context = CreateContext();
        var repository = new OrderRepository(context);
        var order = new Order { UserId = 10, Status = "Pending", Subtotal = 10m, ShippingFee = 50m, TotalAmount = 60m };

        await repository.AddOrderAsync(order);
        await repository.SaveChangesAsync();

        Assert.NotNull(await context.Orders.FindAsync(order.OrderId));
    }

    private static ECommerceDbContext CreateContext() => new(
        new DbContextOptionsBuilder<ECommerceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
}
