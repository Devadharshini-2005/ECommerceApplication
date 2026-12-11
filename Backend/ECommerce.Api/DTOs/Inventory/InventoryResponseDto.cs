namespace ECommerce.Api.DTOs.Inventory;

public class InventoryResponseDto
{
    public int InventoryId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int QuantityChanged { get; set; }
    public int StockAfter { get; set; }
    public string MovementType { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}