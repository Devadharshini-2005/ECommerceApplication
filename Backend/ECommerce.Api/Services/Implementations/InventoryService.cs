using ECommerce.Api.DTOs.Inventory;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Interfaces;

namespace ECommerce.Api.Services.Implementations;

public class InventoryService(
    IInventoryRepository inventoryRepository) : IInventoryService
{
    public async Task<InventoryResponseDto> AdjustStockAsync(
        StockAdjustmentRequestDto request)
    {
        var product = await inventoryRepository.GetProductByIdAsync(
            request.ProductId);

        if (product is null)
            throw new InvalidOperationException("Product not found.");

        if (!product.IsActive)
            throw new InvalidOperationException("Product is inactive.");

        if (request.QuantityChanged == 0)
            throw new InvalidOperationException(
                "Quantity change cannot be zero.");

        if (request.MovementType == "StockIn" &&
            request.QuantityChanged < 0)
            throw new InvalidOperationException(
                "StockIn quantity must be positive.");

        if (request.MovementType == "StockOut" &&
            request.QuantityChanged > 0)
            throw new InvalidOperationException(
                "StockOut quantity must be negative.");

        var newStock = product.StockQuantity + request.QuantityChanged;

        if (newStock < 0)
            throw new InvalidOperationException(
                "Insufficient stock. Stock cannot become negative.");

        product.StockQuantity = newStock;

        var movement = new Inventory
        {
            ProductId = product.ProductId,
            QuantityChanged = request.QuantityChanged,
            StockAfter = newStock,
            MovementType = request.MovementType,
            Notes = request.Notes,
            CreatedAt = DateTime.UtcNow
        };

        await inventoryRepository.AddMovementAsync(movement);
        await inventoryRepository.SaveChangesAsync();

        return Map(movement, product.ProductName);
    }

    public async Task<List<InventoryResponseDto>> GetAllMovementsAsync()
    {
        var movements =
            await inventoryRepository.GetAllMovementsAsync();

        return movements.Select(x =>
            Map(x, x.Product?.ProductName ?? string.Empty)).ToList();
    }

    public async Task<List<InventoryResponseDto>>
        GetMovementsByProductIdAsync(int productId)
    {
        var movements =
            await inventoryRepository.GetMovementsByProductIdAsync(productId);

        return movements.Select(x =>
            Map(x, x.Product?.ProductName ?? string.Empty)).ToList();
    }

    private static InventoryResponseDto Map(
        Inventory inventory,
        string productName)
    {
        return new InventoryResponseDto
        {
            InventoryId = inventory.InventoryId,
            ProductId = inventory.ProductId,
            ProductName = productName,
            QuantityChanged = inventory.QuantityChanged,
            StockAfter = inventory.StockAfter,
            MovementType = inventory.MovementType,
            Notes = inventory.Notes,
            CreatedAt = inventory.CreatedAt
        };
    }
}