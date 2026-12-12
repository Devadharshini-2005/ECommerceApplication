using ECommerce.Api.Controllers;
using ECommerce.Api.DTOs.Orders;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace ECommerce.Tests;

public class AdminOrdersControllerTests
{
    private readonly Mock<IOrderService> service = new();

    [Fact]
    public async Task GetAllOrders_ReturnsServiceResults()
    {
        var orders = new List<AdminOrderResponseDto>
        {
            new() { OrderId = 1, CustomerName = "Customer" }
        };
        service.Setup(item => item.GetAllOrdersForAdminAsync())
            .ReturnsAsync(orders);

        var result = await new AdminOrdersController(service.Object)
            .GetAllOrders();

        Assert.Same(orders, Assert.IsType<OkObjectResult>(result).Value);
    }

    [Fact]
    public async Task GetOrder_ReturnsNotFoundWhenMissing()
    {
        service.Setup(item => item.GetOrderForAdminAsync(5))
            .ReturnsAsync((AdminOrderResponseDto?)null);

        var result = await new AdminOrdersController(service.Object)
            .GetOrder(5);

        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task UpdateOrderStatus_ReturnsUpdatedOrder()
    {
        var request = new UpdateOrderStatusRequestDto { Status = "Processing" };
        var order = new AdminOrderResponseDto { OrderId = 5, Status = "Processing" };
        service.Setup(item => item.UpdateOrderStatusAsync(5, "Processing"))
            .ReturnsAsync(order);

        var result = await new AdminOrdersController(service.Object)
            .UpdateOrderStatus(5, request);

        Assert.Same(order, Assert.IsType<OkObjectResult>(result).Value);
    }

    [Fact]
    public async Task UpdateOrderStatus_ReturnsBadRequestForInvalidTransition()
    {
        service.Setup(item => item.UpdateOrderStatusAsync(5, "Delivered"))
            .ThrowsAsync(new InvalidOperationException("Invalid transition."));

        var result = await new AdminOrdersController(service.Object)
            .UpdateOrderStatus(
                5,
                new UpdateOrderStatusRequestDto { Status = "Delivered" });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void ControllerRequiresAdminRole()
    {
        var route = Assert.Single(
            typeof(AdminOrdersController)
                .GetCustomAttributes(typeof(RouteAttribute), inherit: true)
                .Cast<RouteAttribute>());
        var authorization = Assert.Single(
            typeof(AdminOrdersController)
                .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
                .Cast<AuthorizeAttribute>());

        Assert.Equal("api/admin/orders", route.Template);
        Assert.Equal("Admin", authorization.Roles);
    }
}
