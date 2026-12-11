
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.Entities;

public class Inventory
{
    public int InventoryId { get; set; }

    public int ProductId { get; set; }

    // Positive = stock added; negative = stock removed.
    public int QuantityChanged { get; set; }

    // Product stock after this movement.
    public int StockAfter { get; set; }

    // StockIn, StockOut or Adjustment.
    [Required]
    [StringLength(30)]
    public string MovementType { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Product? Product { get; set; }
}
