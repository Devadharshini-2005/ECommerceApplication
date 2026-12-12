
using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Orders;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Implementations;
using ECommerce.Api.Services.Implementations;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace ECommerce.Tests;

public class OrderServiceTests
{
    [Fact]
    public async Task CheckoutAsync_WithCard_CreatesOrderSnapshotsItemsReducesStockAndClearsCart()
    {
        await using var fixture = await SqliteFixture.CreateAsync();

        var product = await fixture.SeedCartAsync(
            userId: 10, stock: 5, quantity: 2, price: 25m);

        var service = fixture.CreateService();

        var result = await service.CheckoutAsync(
            10, CreateCheckout("Card"));

        var order = await fixture.Context.Orders
            .Include(o => o.OrderItems)
            .Include(o => o.Payment)
            .SingleAsync();

        var cart = await fixture.Context.Carts
            .Include(c => c.CartItems)
            .SingleAsync();

        var storedProduct = await fixture.Context.Products
            .SingleAsync(p => p.ProductId == product.ProductId);

        var movement = await fixture.Context.Inventories
            .SingleAsync();

        Assert.Equal(10, order.UserId);
        Assert.Equal("Confirmed", order.Status);
        Assert.Equal(50m, order.Subtotal);
        Assert.Equal(50m, order.ShippingFee);
        Assert.Equal(100m, order.TotalAmount);

        Assert.Equal("Phone", order.OrderItems.Single().ProductName);
        Assert.Equal(25m, order.OrderItems.Single().UnitPrice);
        Assert.Equal(2, order.OrderItems.Single().Quantity);

        Assert.Equal("Card", order.Payment!.PaymentMethod);
        Assert.Equal("Successful", order.Payment.PaymentStatus);
        Assert.StartsWith("SIM-", order.Payment.TransactionReference);

        Assert.Equal(3, storedProduct.StockQuantity);
        Assert.Empty(cart.CartItems);
        Assert.Equal(order.OrderId, result.OrderId);

        // Verify checkout inventory movement.
        Assert.Equal(product.ProductId, movement.ProductId);
        Assert.Equal(-2, movement.QuantityChanged);
        Assert.Equal(3, movement.StockAfter);
        Assert.Equal("StockOut", movement.MovementType);
    }

    [Theory]
    [InlineData("UPI", "Successful")]
    [InlineData("Card", "Successful")]
    [InlineData("CashOnDelivery", "Pending")]
    public async Task CheckoutAsync_SetsPaymentStateForPaymentMethod(
        string method,
        string expectedStatus)
    {
        await using var fixture = await SqliteFixture.CreateAsync();

        await fixture.SeedCartAsync(
            userId: 10, stock: 5, quantity: 1, price: 20m);

        var result = await fixture.CreateService()
            .CheckoutAsync(10, CreateCheckout(method));

        Assert.Equal(method, result.PaymentMethod);
        Assert.Equal(expectedStatus, result.PaymentStatus);

        if (method == "CashOnDelivery")
        {
            Assert.Null(result.TransactionReference);
        }
        else
        {
            Assert.StartsWith("SIM-", result.TransactionReference);
        }
    }

    [Fact]
    public async Task CheckoutAsync_WithMultipleProducts_CalculatesSubtotalFromServerPrices()
    {
        await using var fixture = await SqliteFixture.CreateAsync();

        await fixture.SeedCartAsync(
            10, stock: 10, quantity: 2, price: 10m, name: "One");

        await fixture.SeedCartAsync(
            10, stock: 10, quantity: 3, price: 7m, name: "Two");

        var result = await fixture.CreateService()
            .CheckoutAsync(10, CreateCheckout("UPI"));

        Assert.Equal(41m, result.Subtotal);
        Assert.Equal(50m, result.ShippingFee);
        Assert.Equal(91m, result.TotalAmount);
        Assert.Equal(2, result.Items.Count);

        // Both products should have stock-out movements.
        var movements = await fixture.Context.Inventories
            .OrderBy(i => i.ProductId)
            .ToListAsync();

        Assert.Equal(2, movements.Count);
        Assert.All(movements, movement =>
            Assert.Equal("StockOut", movement.MovementType));
    }

    [Fact]
    public async Task CheckoutAsync_WithEmptyCart_ThrowsAndCreatesNoOrder()
    {
        await using var fixture = await SqliteFixture.CreateAsync();

        await fixture.SeedUserAsync(10);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => fixture.CreateService()
                .CheckoutAsync(10, CreateCheckout("Card")));

        Assert.Equal("Your cart is empty.", exception.Message);
        Assert.Empty(await fixture.Context.Orders.ToListAsync());
    }

    [Fact]
    public async Task CheckoutAsync_WithInactiveProduct_ThrowsAndLeavesStockUnchanged()
    {
        await using var fixture = await SqliteFixture.CreateAsync();

        var product = await fixture.SeedCartAsync(
            10, stock: 5, quantity: 1, price: 20m, isActive: false);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => fixture.CreateService()
                .CheckoutAsync(10, CreateCheckout("Card")));

        Assert.Equal(
            5,
            (await fixture.Context.Products.SingleAsync(
                p => p.ProductId == product.ProductId)).StockQuantity);

        Assert.Empty(await fixture.Context.Orders.ToListAsync());
        Assert.Empty(await fixture.Context.Inventories.ToListAsync());
    }

    [Fact]
    public async Task CheckoutAsync_WithInsufficientStock_ThrowsAndLeavesCartAndStockUnchanged()
    {
        await using var fixture = await SqliteFixture.CreateAsync();

        var product = await fixture.SeedCartAsync(
            10, stock: 1, quantity: 2, price: 20m);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => fixture.CreateService()
                .CheckoutAsync(10, CreateCheckout("Card")));

        Assert.Equal(
            1,
            (await fixture.Context.Products.SingleAsync(
                p => p.ProductId == product.ProductId)).StockQuantity);

        Assert.Single(
            (await fixture.Context.Carts
                .Include(c => c.CartItems)
                .SingleAsync()).CartItems);

        Assert.Empty(await fixture.Context.Orders.ToListAsync());
        Assert.Empty(await fixture.Context.Inventories.ToListAsync());
    }

    [Fact]
    public async Task GetOrderByIdAsync_ReturnsNullForAnotherCustomer()
    {
        await using var fixture = await SqliteFixture.CreateAsync();

        await fixture.SeedOrderAsync(userId: 20, status: "Confirmed");

        var order = await fixture.Context.Orders.SingleAsync();

        var result = await fixture.CreateService()
            .GetOrderByIdAsync(10, order.OrderId);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetOrderHistoryAsync_ReturnsMappedCustomerOrders()
    {
        await using var fixture = await SqliteFixture.CreateAsync();

        await fixture.SeedOrderAsync(10, "Confirmed");
        await fixture.SeedOrderAsync(10, "Pending");

        var result = await fixture.CreateService()
            .GetOrderHistoryAsync(10);

        Assert.Equal(2, result.Count);
        Assert.Contains(result, order => order.Status == "Confirmed");
        Assert.Contains(result, order => order.Status == "Pending");
    }

    [Fact]
    public async Task GetAllOrdersForAdminAsync_IncludesCustomerItemsAndPaymentDetails()
    {
        await using var fixture = await SqliteFixture.CreateAsync();
        await fixture.SeedOrderAsync(10, "Confirmed");
        await fixture.SeedOrderAsync(20, "Shipped");

        var result = await fixture.CreateService()
            .GetAllOrdersForAdminAsync();

        Assert.Equal(2, result.Count);
        Assert.All(result, order =>
        {
            Assert.Equal("Customer", order.CustomerName);
            Assert.NotEmpty(order.CustomerEmail);
            Assert.NotEmpty(order.Items);
            Assert.Equal("Successful", order.PaymentStatus);
        });
    }

    [Fact]
    public async Task GetOrderForAdminAsync_ReturnsNotFoundForMissingOrder()
    {
        await using var fixture = await SqliteFixture.CreateAsync();

        var result = await fixture.CreateService()
            .GetOrderForAdminAsync(999);

        Assert.Null(result);
    }

    [Theory]
    [InlineData("Pending", "Confirmed")]
    [InlineData("Confirmed", "Processing")]
    [InlineData("Processing", "Shipped")]
    [InlineData("Shipped", "Delivered")]
    public async Task UpdateOrderStatusAsync_AllowsOnlyNextForwardTransition(
        string currentStatus,
        string nextStatus)
    {
        await using var fixture = await SqliteFixture.CreateAsync();
        await fixture.SeedOrderAsync(10, currentStatus);
        var orderId = await fixture.Context.Orders
            .Select(order => order.OrderId)
            .SingleAsync();

        var updated = await fixture.CreateService()
            .UpdateOrderStatusAsync(orderId, nextStatus);

        Assert.NotNull(updated);
        Assert.Equal(nextStatus, updated.Status);
        Assert.Equal(nextStatus, (await fixture.Context.Orders
            .SingleAsync()).Status);
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_CancellationUsesExistingStockAndRefundBehavior()
    {
        await using var fixture = await SqliteFixture.CreateAsync();
        var product = await fixture.SeedOrderAsync(
            10,
            "Confirmed",
            stock: 3,
            itemQuantity: 2,
            paymentStatus: "Successful");
        var orderId = await fixture.Context.Orders
            .Select(order => order.OrderId)
            .SingleAsync();

        var updated = await fixture.CreateService()
            .UpdateOrderStatusAsync(orderId, "Cancelled");

        var storedProduct = await fixture.Context.Products
            .SingleAsync(item => item.ProductId == product.ProductId);

        Assert.NotNull(updated);
        Assert.Equal("Cancelled", updated.Status);
        Assert.Equal("Refunded", updated.PaymentStatus);
        Assert.Equal(5, storedProduct.StockQuantity);
    }

    [Theory]
    [InlineData("Confirmed", "Shipped")]
    [InlineData("Processing", "Confirmed")]
    [InlineData("Delivered", "Processing")]
    [InlineData("Cancelled", "Confirmed")]
    public async Task UpdateOrderStatusAsync_RejectsInvalidTransitions(
        string currentStatus,
        string newStatus)
    {
        await using var fixture = await SqliteFixture.CreateAsync();
        await fixture.SeedOrderAsync(10, currentStatus);
        var orderId = await fixture.Context.Orders
            .Select(order => order.OrderId)
            .SingleAsync();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => fixture.CreateService()
                .UpdateOrderStatusAsync(orderId, newStatus));

        Assert.Equal(currentStatus, (await fixture.Context.Orders
            .SingleAsync()).Status);
    }

    [Theory]
    [InlineData("Pending")]
    [InlineData("Confirmed")]
    public async Task CancelOrderAsync_WithCancelableOrder_RestoresStockAndRefundsSuccessfulPayment(
        string status)
    {
        await using var fixture = await SqliteFixture.CreateAsync();

        var product = await fixture.SeedOrderAsync(
            10,
            status,
            stock: 3,
            itemQuantity: 2,
            paymentStatus: "Successful");

        var order = await fixture.Context.Orders.SingleAsync();

        var result = await fixture.CreateService()
            .CancelOrderAsync(10, order.OrderId);

        var storedOrder = await fixture.Context.Orders
            .Include(o => o.Payment)
            .SingleAsync();

        var storedProduct = await fixture.Context.Products
            .SingleAsync(p => p.ProductId == product.ProductId);

        var movement = await fixture.Context.Inventories
            .SingleAsync();

        Assert.True(result);
        Assert.Equal("Cancelled", storedOrder.Status);
        Assert.Equal("Refunded", storedOrder.Payment!.PaymentStatus);
        Assert.Equal(5, storedProduct.StockQuantity);

        // Verify cancellation inventory movement.
        Assert.Equal(product.ProductId, movement.ProductId);
        Assert.Equal(2, movement.QuantityChanged);
        Assert.Equal(5, movement.StockAfter);
        Assert.Equal("StockIn", movement.MovementType);
        Assert.Contains(
            $"cancelled order #{order.OrderId}",
            movement.Notes!);
    }

    [Fact]
    public async Task CancelOrderAsync_ReturnsFalse_WhenOrderBelongsToAnotherCustomer()
    {
        await using var fixture = await SqliteFixture.CreateAsync();

        await fixture.SeedOrderAsync(20, "Pending");

        var order = await fixture.Context.Orders.SingleAsync();

        var result = await fixture.CreateService()
            .CancelOrderAsync(10, order.OrderId);

        Assert.False(result);
        Assert.Empty(await fixture.Context.Inventories.ToListAsync());
    }

    [Theory]
    [InlineData("Shipped")]
    [InlineData("Delivered")]
    [InlineData("Cancelled")]
    public async Task CancelOrderAsync_Throws_WhenOrderCannotBeCancelled(
        string status)
    {
        await using var fixture = await SqliteFixture.CreateAsync();

        await fixture.SeedOrderAsync(10, status);

        var order = await fixture.Context.Orders.SingleAsync();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => fixture.CreateService()
                .CancelOrderAsync(10, order.OrderId));

        Assert.Equal(
            "This order cannot be cancelled.",
            exception.Message);

        Assert.Empty(await fixture.Context.Inventories.ToListAsync());
    }

    private static CheckoutRequestDto CreateCheckout(string paymentMethod) => new()
    {
        ShippingFullName = "Test Customer",
        PhoneNumber = "9876543210",
        AddressLine1 = "1 Test Street",
        City = "Test City",
        State = "Test State",
        PostalCode = "123456",
        Country = "India",
        PaymentMethod = paymentMethod
    };

    private sealed class SqliteFixture : IAsyncDisposable
    {
        private readonly SqliteConnection connection;

        public ECommerceDbContext Context { get; }

        private SqliteFixture(
            SqliteConnection connection,
            ECommerceDbContext context)
        {
            this.connection = connection;
            Context = context;
        }

        public static async Task<SqliteFixture> CreateAsync()
        {
            var connection = new SqliteConnection("Data Source=:memory:");

            await connection.OpenAsync();

            var options = new DbContextOptionsBuilder<ECommerceDbContext>()
                .UseSqlite(connection)
                .Options;

            var context = new ECommerceDbContext(options);

            await context.Database.EnsureCreatedAsync();

            return new SqliteFixture(connection, context);
        }

        public async Task SeedUserAsync(int userId)
        {
            if (!await Context.Users.AnyAsync(u => u.UserId == userId))
            {
                Context.Users.Add(new User
                {
                    UserId = userId,
                    FullName = "Customer",
                    Email = $"{userId}@example.com",
                    PasswordHash = "hash",
                    Role = "Customer"
                });
            }

            await Context.SaveChangesAsync();
        }

        public async Task<Product> SeedCartAsync(
            int userId,
            int stock,
            int quantity,
            decimal price,
            string name = "Phone",
            bool isActive = true)
        {
            await SeedUserAsync(userId);

            var category = new Category
            {
                CategoryName = $"Category-{Guid.NewGuid()}"
            };

            var product = new Product
            {
                ProductName = name,
                Price = price,
                StockQuantity = stock,
                IsActive = isActive,
                Category = category
            };

            var cart = await Context.Carts
                .Include(c => c.CartItems)
                .SingleOrDefaultAsync(c => c.UserId == userId);

            if (cart is null)
            {
                cart = new Cart { UserId = userId };
                Context.Carts.Add(cart);
            }

            Context.Products.Add(product);

            await Context.SaveChangesAsync();

            cart.CartItems.Add(new CartItem
            {
                CartId = cart.CartId,
                ProductId = product.ProductId,
                Quantity = quantity
            });

            await Context.SaveChangesAsync();

            return product;
        }

        public async Task<Product> SeedOrderAsync(
            int userId,
            string status,
            int stock = 10,
            int itemQuantity = 1,
            string paymentStatus = "Successful")
        {
            await SeedUserAsync(userId);

            var category = new Category
            {
                CategoryName = $"Category-{Guid.NewGuid()}"
            };

            var product = new Product
            {
                ProductName = "Order Product",
                Price = 20m,
                StockQuantity = stock,
                IsActive = true,
                Category = category
            };

            var order = new Order
            {
                UserId = userId,
                Status = status,
                Subtotal = 20m * itemQuantity,
                ShippingFee = 50m,
                TotalAmount = 20m * itemQuantity + 50m
            };

            order.OrderItems.Add(new OrderItem
            {
                Product = product,
                ProductId = 0,
                ProductName = product.ProductName,
                UnitPrice = product.Price,
                Quantity = itemQuantity
            });

            order.Payment = new Payment
            {
                PaymentMethod = "Card",
                Amount = order.TotalAmount,
                PaymentStatus = paymentStatus,
                TransactionReference = "SIM-test"
            };

            Context.Orders.Add(order);

            await Context.SaveChangesAsync();

            return product;
        }

        public OrderService CreateService()
        {
            var logger = Mock.Of<ILogger<OrderService>>();

            return new OrderService(
                Context,
                new OrderRepository(Context),
                logger);
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await connection.DisposeAsync();
        }
    }
}
