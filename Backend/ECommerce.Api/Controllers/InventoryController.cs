using ECommerce.Api.DTOs.Inventory;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class InventoryController(
    IInventoryService inventoryService) : ControllerBase
{
    [HttpPost("adjust")]
    public async Task<IActionResult> AdjustStock(
        StockAdjustmentRequestDto request)
    {
        try
        {
            var result =
                await inventoryService.AdjustStockAsync(request);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAllMovements()
    {
        var result =
            await inventoryService.GetAllMovementsAsync();

        return Ok(result);
    }

    [HttpGet("product/{productId:int}")]
    public async Task<IActionResult> GetMovementsByProduct(
        int productId)
    {
        if (productId <= 0)
            return BadRequest(new { message = "Invalid product ID." });

        var result =
            await inventoryService.GetMovementsByProductIdAsync(productId);

        return Ok(result);
    }
}