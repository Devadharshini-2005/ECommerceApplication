namespace ECommerce.Api.DTOs.Orders;

public class AdminOrderResponseDto : OrderResponseDto
{
    public string CustomerName { get; set; } = string.Empty;

    public string CustomerEmail { get; set; } = string.Empty;
}
