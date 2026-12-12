
using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Orders;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Services.Implementations;

public class OrderService(
    ECommerceDbContext context,
    IOrderRepository orderRepository) : IOrderService
{
    private static OrderResponseDto Map(Order order)
    {
        return new OrderResponseDto
        {
            OrderId = order.OrderId,
            OrderDate = order.OrderDate,
            Status = order.Status,

            ShippingFullName = order.ShippingFullName,
            PhoneNumber = order.PhoneNumber,
            AddressLine1 = order.AddressLine1,
            AddressLine2 = order.AddressLine2,
            City = order.City,
            State = order.State,
            PostalCode = order.PostalCode,
            Country = order.Country,

            Subtotal = order.Subtotal,
            ShippingFee = order.ShippingFee,
            TotalAmount = order.TotalAmount,

            Items = order.OrderItems.Select(item =>
                new OrderItemResponseDto
                {
                    OrderItemId = item.OrderItemId,
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    Subtotal = item.UnitPrice * item.Quantity
                }).ToList(),

            PaymentMethod = order.Payment?.PaymentMethod ?? string.Empty,
            PaymentStatus = order.Payment?.PaymentStatus ?? string.Empty,
            TransactionReference = order.Payment?.TransactionReference
        };
    }

    // CHECKOUT
    public async Task<OrderResponseDto> CheckoutAsync(
        int userId,
        CheckoutRequestDto request)
    {
        await using var transaction =
            await context.Database.BeginTransactionAsync();

        try
        {
            // Retrieve the user's cart with its products.
            var cart = await orderRepository.GetCartByUserIdAsync(userId);

            if (cart is null || !cart.CartItems.Any())
            {
                throw new InvalidOperationException(
                    "Your cart is empty.");
            }

            decimal subtotal = 0;

            // Validate products and calculate subtotal using database prices.
            foreach (var item in cart.CartItems)
            {
                var product = item.Product;

                if (product is null || !product.IsActive)
                {
                    throw new InvalidOperationException(
                        "A product in your cart is unavailable.");
                }

                if (item.Quantity > product.StockQuantity)
                {
                    throw new InvalidOperationException(
                        $"Insufficient stock for {product.ProductName}.");
                }

                subtotal += product.Price * item.Quantity;
            }

            const decimal shippingFee = 50m;

            // Create the order.
            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,

                ShippingFullName = request.ShippingFullName,
                PhoneNumber = request.PhoneNumber,
                AddressLine1 = request.AddressLine1,
                AddressLine2 = request.AddressLine2,
                City = request.City,
                State = request.State,
                PostalCode = request.PostalCode,
                Country = request.Country,

                Subtotal = subtotal,
                ShippingFee = shippingFee,
                TotalAmount = subtotal + shippingFee,
                Status = "Confirmed"
            };

            // Create order items, deduct stock and record inventory movements.
            foreach (var item in cart.CartItems)
            {
                var product = item.Product!;

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    UnitPrice = product.Price,
                    Quantity = item.Quantity
                });

                // Deduct purchased quantity.
                product.StockQuantity -= item.Quantity;

                // Record stock deduction.
                context.Inventories.Add(new Inventory
                {
                    ProductId = product.ProductId,
                    QuantityChanged = -item.Quantity,
                    StockAfter = product.StockQuantity,
                    MovementType = "StockOut",
                    Notes = "Stock deducted for checkout.",
                    CreatedAt = DateTime.UtcNow
                });
            }

            // Create payment.
            var isCashOnDelivery =
                request.PaymentMethod == "CashOnDelivery";

            order.Payment = new Payment
            {
                PaymentMethod = request.PaymentMethod,
                Amount = order.TotalAmount,

                PaymentStatus = isCashOnDelivery
                    ? "Pending"
                    : "Successful",

                TransactionReference = isCashOnDelivery
                    ? null
                    : $"SIM-{Guid.NewGuid():N}",

                CreatedAt = DateTime.UtcNow,

                PaidAt = isCashOnDelivery
                    ? null
                    : DateTime.UtcNow
            };

            // Add order.
            await orderRepository.AddOrderAsync(order);

            // Clear cart after successful order creation.
            cart.CartItems.Clear();
            cart.UpdatedAt = DateTime.UtcNow;

            // Save order, payment, stock and inventory changes together.
            await orderRepository.SaveChangesAsync();

            await transaction.CommitAsync();

            return Map(order);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    // GET SINGLE ORDER
    public async Task<OrderResponseDto?> GetOrderByIdAsync(
        int userId,
        int orderId)
    {
        var order = await orderRepository.GetOrderByIdAsync(orderId);

        if (order is null || order.UserId != userId)
        {
            return null;
        }

        return Map(order);
    }

    // GET ORDER HISTORY
    public async Task<List<OrderResponseDto>> GetOrderHistoryAsync(
        int userId)
    {
        var orders =
            await orderRepository.GetOrdersByUserIdAsync(userId);

        return orders.Select(Map).ToList();
    }

    // CANCEL ORDER
    public async Task<bool> CancelOrderAsync(
        int userId,
        int orderId)
    {
        await using var transaction =
            await context.Database.BeginTransactionAsync();

        try
        {
            // Retrieve order with its items and payment.
            var order = await context.Orders
                .Include(o => o.OrderItems)
                .Include(o => o.Payment)
                .FirstOrDefaultAsync(o =>
                    o.OrderId == orderId &&
                    o.UserId == userId);

            if (order is null)
            {
                return false;
            }

            // Only pending or confirmed orders can be cancelled.
            if (order.Status is not ("Pending" or "Confirmed"))
            {
                throw new InvalidOperationException(
                    "This order cannot be cancelled.");
            }

            // Restore product stock and record inventory movements.
            foreach (var item in order.OrderItems)
            {
                var product = await context.Products
                    .FirstOrDefaultAsync(p =>
                        p.ProductId == item.ProductId);

                if (product is not null)
                {
                    // Restore purchased quantity.
                    product.StockQuantity += item.Quantity;

                    // Record stock restoration.
                    context.Inventories.Add(new Inventory
                    {
                        ProductId = product.ProductId,
                        QuantityChanged = item.Quantity,
                        StockAfter = product.StockQuantity,
                        MovementType = "StockIn",
                        Notes = $"Stock restored for cancelled order #{order.OrderId}.",
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            // Update order status.
            order.Status = "Cancelled";

            // Update payment status when payment was successful.
            if (order.Payment is not null &&
                order.Payment.PaymentStatus == "Successful")
            {
                order.Payment.PaymentStatus = "Refunded";
            }

            // Save stock, inventory and order changes together.
            await context.SaveChangesAsync();

            await transaction.CommitAsync();

            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
