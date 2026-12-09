
using System.Security.Claims;
using ECommerce.Api.DTOs.Cart;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Customer")]
public class CartController(ICartService service) : ControllerBase
{
    private int GetUserId()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out var id))
            throw new UnauthorizedAccessException(
                "Invalid user identity.");

        return id;
    }

    // Customer: View own cart
    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var result = await service.GetCartAsync(GetUserId());
        return Ok(result);
    }

    // Customer: Add product to cart
    [HttpPost]
    public async Task<IActionResult> AddToCart(
        AddToCartRequestDto request)
    {
        try
        {
            var result = await service.AddToCartAsync(
                GetUserId(), request);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // Customer: Update cart item quantity
    [HttpPut("items/{id:int}")]
    public async Task<IActionResult> UpdateCartItem(
        int id,
        UpdateCartItemRequestDto request)
    {
        try
        {
            var result = await service.UpdateCartItemAsync(
                GetUserId(), id, request);

            return result is null
                ? NotFound(new { message = "Cart item not found." })
                : Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // Customer: Remove cart item
    [HttpDelete("items/{id:int}")]
    public async Task<IActionResult> RemoveCartItem(int id)
    {
        var removed = await service.RemoveCartItemAsync(
            GetUserId(), id);

        return removed
            ? NoContent()
            : NotFound(new { message = "Cart item not found." });
    }
}
