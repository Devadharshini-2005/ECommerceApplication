using ECommerce.Api.Controllers;
using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Dashboard;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Implementations;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Implementations;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace ECommerce.Tests;

public class DashboardTests
{
    [Fact]
    public async Task DashboardRepository_ReturnsAllAggregatesAndLowStockBoundary()
    {
        await using var context = CreateContext();
        context.Products.AddRange(
            new Product { ProductId = 1, ProductName = "Active low", IsActive = true, StockQuantity = 5 },
            new Product { ProductId = 2, ProductName = "Active high", IsActive = true, StockQuantity = 6 },
            new Product { ProductId = 3, ProductName = "Inactive low", IsActive = false, StockQuantity = 1 });
        context.Categories.AddRange(new Category { CategoryId = 1, CategoryName = "A" }, new Category { CategoryId = 2, CategoryName = "B" });
        context.Users.AddRange(
            new User { UserId = 1, FullName = "Customer", Email = "c@example.com", Role = "Customer", PasswordHash = "hash" },
            new User { UserId = 2, FullName = "Admin", Email = "a@example.com", Role = "Admin", PasswordHash = "hash" });
        context.Orders.AddRange(
            new Order { OrderId = 1, UserId = 1, Status = "Pending", Subtotal = 10, ShippingFee = 50, TotalAmount = 60 },
            new Order { OrderId = 2, UserId = 1, Status = "Confirmed", Subtotal = 20, ShippingFee = 50, TotalAmount = 70 });
        context.Payments.AddRange(
            new Payment { PaymentId = 1, OrderId = 1, Amount = 60, PaymentMethod = "Card", PaymentStatus = "Successful" },
            new Payment { PaymentId = 2, OrderId = 2, Amount = 70, PaymentMethod = "CashOnDelivery", PaymentStatus = "Pending" });
        await context.SaveChangesAsync();

        var result = await new DashboardRepository(context).GetSummaryAsync();

        Assert.Equal(3, result.TotalProducts);
        Assert.Equal(2, result.ActiveProducts);
        Assert.Equal(2, result.TotalCategories);
        Assert.Equal(1, result.TotalCustomers);
        Assert.Equal(2, result.TotalOrders);
        Assert.Equal(1, result.PendingOrders);
        Assert.Equal(1, result.LowStockProducts);
        Assert.Equal(60m, result.TotalRevenue);
    }

    [Fact]
    public async Task DashboardRepository_ReturnsZeroes_WhenDatabaseIsEmpty()
    {
        await using var context = CreateContext();

        var result = await new DashboardRepository(context).GetSummaryAsync();

        Assert.Equal(0, result.TotalProducts);
        Assert.Equal(0, result.ActiveProducts);
        Assert.Equal(0, result.TotalCategories);
        Assert.Equal(0, result.TotalCustomers);
        Assert.Equal(0, result.TotalOrders);
        Assert.Equal(0, result.PendingOrders);
        Assert.Equal(0, result.LowStockProducts);
        Assert.Equal(0m, result.TotalRevenue);
    }

    [Fact]
    public async Task DashboardRepository_CountsOnlySuccessfulPaymentAmountsAsRevenue()
    {
        await using var context = CreateContext();
        context.Orders.AddRange(
            new Order { OrderId = 1, UserId = 1, Status = "Confirmed", TotalAmount = 100 },
            new Order { OrderId = 2, UserId = 1, Status = "Confirmed", TotalAmount = 200 },
            new Order { OrderId = 3, UserId = 1, Status = "Cancelled", TotalAmount = 300 },
            new Order { OrderId = 4, UserId = 1, Status = "Confirmed", TotalAmount = 400 });
        context.Payments.AddRange(
            new Payment { OrderId = 1, Amount = 100, PaymentMethod = "Card", PaymentStatus = "Successful" },
            new Payment { OrderId = 2, Amount = 200, PaymentMethod = "CashOnDelivery", PaymentStatus = "Pending" },
            new Payment { OrderId = 3, Amount = 300, PaymentMethod = "UPI", PaymentStatus = "Refunded" },
            new Payment { OrderId = 4, Amount = 400, PaymentMethod = "Card", PaymentStatus = "Failed" });
        await context.SaveChangesAsync();

        var result = await new DashboardRepository(context).GetSummaryAsync();

        Assert.Equal(100m, result.TotalRevenue);
    }

    [Fact]
    public async Task DashboardService_ReturnsRepositorySummary()
    {
        var summary = new DashboardSummaryDto { TotalProducts = 3, TotalRevenue = 100m };
        var repository = new Mock<IDashboardRepository>();
        repository.Setup(r => r.GetSummaryAsync()).ReturnsAsync(summary);

        var result = await new DashboardService(repository.Object).GetSummaryAsync();

        Assert.Same(summary, result);
        repository.Verify(r => r.GetSummaryAsync(), Times.Once);
    }

    [Fact]
    public async Task DashboardController_ReturnsOkWithSummary()
    {
        var summary = new DashboardSummaryDto { TotalOrders = 2 };
        var service = new Mock<IDashboardService>();
        service.Setup(s => s.GetSummaryAsync()).ReturnsAsync(summary);

        var result = await new DashboardController(service.Object).GetSummary();

        Assert.Same(summary, Assert.IsType<OkObjectResult>(result).Value);
    }

    private static ECommerceDbContext CreateContext() => new(
        new DbContextOptionsBuilder<ECommerceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
}
