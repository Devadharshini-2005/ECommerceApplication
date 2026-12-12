
using ECommerce.Api.Entities;

namespace ECommerce.Api.Repositories.Interfaces;

public interface IOrderRepository
{
    // Retrieve customer's cart with products
    Task<Cart?> GetCartByUserIdAsync(int userId);

    // Create a new order
    Task AddOrderAsync(Order order);

    // Retrieve an order with its items and payment
    Task<Order?> GetOrderByIdAsync(int orderId);

    // Retrieve all orders belonging to a customer
    Task<List<Order>> GetOrdersByUserIdAsync(int userId);

    // Retrieve all orders with customer, item, and payment details
    Task<List<Order>> GetAllOrdersAsync();

    // Save database changes
    Task SaveChangesAsync();
}
