namespace ECommerce.Api.Entities;

public class OrderItem
{
    public int OrderItemId { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    // Snapshot of product details at purchase time
    public string ProductName { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public Order? Order { get; set; }

    public Product? Product { get; set; }
}