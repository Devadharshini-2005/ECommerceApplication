
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.Entities;

public class Product
{
    public int ProductId { get; set; }

    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string ProductName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0", "999999999")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }

    public bool IsActive { get; set; } = true;

    public int CategoryId { get; set; }

    public Category? Category { get; set; }
    public ICollection<Inventory> InventoryTransactions { get; set; }
        = new List<Inventory>();

}
