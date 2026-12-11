using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Inventory;

public class StockAdjustmentRequestDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    // Positive for stock-in, negative for stock-out.
    [Required]
    public int QuantityChanged { get; set; }

    [Required]
    [RegularExpression("^(StockIn|StockOut|Adjustment)$")]
    public string MovementType { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Notes { get; set; }
}