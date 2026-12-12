using ECommerce.Api.DTOs.Orders;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[Route("api/admin/orders")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminOrdersController(IOrderService orderService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllOrders()
    {
        var orders = await orderService.GetAllOrdersForAdminAsync();
        return Ok(orders);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOrder(int id)
    {
        var order = await orderService.GetOrderForAdminAsync(id);
        return order is null
            ? NotFound(new { message = "Order not found." })
            : Ok(order);
    }

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateOrderStatus(
        int id,
        [FromBody] UpdateOrderStatusRequestDto request)
    {
        try
        {
            var order = await orderService.UpdateOrderStatusAsync(
                id,
                request.Status);

            return order is null
                ? NotFound(new { message = "Order not found." })
                : Ok(order);
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }
}
