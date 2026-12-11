using System.Security.Claims;
using ECommerce.Api.Controllers;
using ECommerce.Api.DTOs.Orders;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace ECommerce.Tests;

public class OrdersControllerTests
{
    private readonly Mock<IOrderService> service = new();

    [Fact]
    public async Task Checkout_ReturnsCreatedAtActionAndUsesAuthenticatedUserId()
    {
        var request = new CheckoutRequestDto { ShippingFullName = "Customer", PaymentMethod = "Card" };
        var order = new OrderResponseDto { OrderId = 12 };
        service.Setup(s => s.CheckoutAsync(42, request)).ReturnsAsync(order);

        var result = await CreateController(42).Checkout(request);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(OrdersController.GetOrder), created.ActionName);
        Assert.Equal(12, created.RouteValues!["id"]);
        Assert.Same(order, created.Value);
        service.Verify(s => s.CheckoutAsync(42, request), Times.Once);
    }

    [Fact]
    public async Task Checkout_ReturnsBadRequest_WhenServiceRejectsCheckout()
    {
        var request = new CheckoutRequestDto { ShippingFullName = "Customer", PaymentMethod = "Card" };
        service.Setup(s => s.CheckoutAsync(42, request)).ThrowsAsync(new InvalidOperationException("Your cart is empty."));

        var result = await CreateController(42).Checkout(request);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Your cart is empty.", GetProperty(badRequest.Value!, "message"));
    }

    [Fact]
    public async Task GetOrderHistory_ReturnsOkWithOrders()
    {
        var orders = new List<OrderResponseDto> { new() { OrderId = 1 } };
        service.Setup(s => s.GetOrderHistoryAsync(42)).ReturnsAsync(orders);

        var result = await CreateController(42).GetOrderHistory();

        Assert.Same(orders, Assert.IsType<OkObjectResult>(result).Value);
    }

    [Fact]
    public async Task GetOrder_ReturnsNotFound_WhenOrderIsNotOwnedOrMissing()
    {
        service.Setup(s => s.GetOrderByIdAsync(42, 9)).ReturnsAsync((OrderResponseDto?)null);

        var result = await CreateController(42).GetOrder(9);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Order not found.", GetProperty(notFound.Value!, "message"));
    }

    [Fact]
    public async Task GetOrder_ReturnsOk_WhenOrderBelongsToCustomer()
    {
        var order = new OrderResponseDto { OrderId = 9 };
        service.Setup(s => s.GetOrderByIdAsync(42, 9)).ReturnsAsync(order);

        var result = await CreateController(42).GetOrder(9);

        Assert.Same(order, Assert.IsType<OkObjectResult>(result).Value);
    }

    [Fact]
    public async Task CancelOrder_ReturnsOk_WhenCancellationSucceeds()
    {
        service.Setup(s => s.CancelOrderAsync(42, 9)).ReturnsAsync(true);

        var result = await CreateController(42).CancelOrder(9);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Order cancelled successfully.", GetProperty(ok.Value!, "message"));
    }

    [Fact]
    public async Task CancelOrder_ReturnsNotFound_WhenOrderDoesNotExist()
    {
        service.Setup(s => s.CancelOrderAsync(42, 9)).ReturnsAsync(false);

        var result = await CreateController(42).CancelOrder(9);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Order not found.", GetProperty(notFound.Value!, "message"));
    }

    [Fact]
    public async Task CancelOrder_ReturnsBadRequest_WhenCancellationIsRejected()
    {
        service.Setup(s => s.CancelOrderAsync(42, 9)).ThrowsAsync(new InvalidOperationException("This order cannot be cancelled."));

        var result = await CreateController(42).CancelOrder(9);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("This order cannot be cancelled.", GetProperty(badRequest.Value!, "message"));
    }

    private OrdersController CreateController(int userId)
    {
        return new OrdersController(service.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, userId.ToString())
                    }, "Test"))
                }
            }
        };
    }

    private static object? GetProperty(object value, string name) => value.GetType().GetProperty(name)!.GetValue(value);
}
