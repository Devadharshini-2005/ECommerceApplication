
using System.Security.Claims;
using ECommerce.Api.DTOs.Orders;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Customer")]
public class OrdersController(IOrderService orderService) : ControllerBase
{
    // POST: api/Orders/checkout
    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(
        [FromBody] CheckoutRequestDto request)
    {
        var userId = GetUserId();

        try
        {
            var order = await orderService.CheckoutAsync(userId, request);

            return CreatedAtAction(
                nameof(GetOrder),
                new { id = order.OrderId },
                order);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/Orders
    [HttpGet]
    public async Task<IActionResult> GetOrderHistory()
    {
        var userId = GetUserId();

        var orders = await orderService.GetOrderHistoryAsync(userId);

        return Ok(orders);
    }

    // GET: api/Orders/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOrder(int id)
    {
        var userId = GetUserId();

        var order = await orderService.GetOrderByIdAsync(userId, id);

        if (order is null)
            return NotFound(new { message = "Order not found." });

        return Ok(order);
    }

    // PUT: api/Orders/{id}/cancel
    [HttpPut("{id:int}/cancel")]
    public async Task<IActionResult> CancelOrder(int id)
    {
        var userId = GetUserId();

        try
        {
            var cancelled = await orderService.CancelOrderAsync(
                userId, id);

            if (!cancelled)
                return NotFound(new { message = "Order not found." });

            return Ok(new { message = "Order cancelled successfully." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    private int GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return int.TryParse(userId, out var id) ? id : 0;
    }
}
