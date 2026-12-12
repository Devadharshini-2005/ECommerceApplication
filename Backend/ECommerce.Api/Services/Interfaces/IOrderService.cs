
using ECommerce.Api.DTOs.Orders;

namespace ECommerce.Api.Services.Interfaces;

public interface IOrderService
{
    // Place an order using the customer's cart
    Task<OrderResponseDto> CheckoutAsync(
        int userId,
        CheckoutRequestDto request);

    // Get a specific order belonging to the customer
    Task<OrderResponseDto?> GetOrderByIdAsync(
        int userId,
        int orderId);

    // Get the customer's order history
    Task<List<OrderResponseDto>> GetOrderHistoryAsync(
        int userId);

    // Admin order management
    Task<List<AdminOrderResponseDto>> GetAllOrdersForAdminAsync();

    Task<AdminOrderResponseDto?> GetOrderForAdminAsync(int orderId);

    Task<AdminOrderResponseDto?> UpdateOrderStatusAsync(
        int orderId,
        string status);

    // Cancel an eligible order
    Task<bool> CancelOrderAsync(
        int userId,
        int orderId);
}
