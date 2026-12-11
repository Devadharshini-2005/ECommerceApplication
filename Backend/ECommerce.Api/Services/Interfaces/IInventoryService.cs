using ECommerce.Api.DTOs.Inventory;

namespace ECommerce.Api.Services.Interfaces;

public interface IInventoryService
{
    Task<InventoryResponseDto> AdjustStockAsync(
        StockAdjustmentRequestDto request);

    Task<List<InventoryResponseDto>> GetAllMovementsAsync();

    Task<List<InventoryResponseDto>> GetMovementsByProductIdAsync(
        int productId);
}