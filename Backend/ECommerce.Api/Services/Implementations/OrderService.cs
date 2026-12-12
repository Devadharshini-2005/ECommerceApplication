
using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Orders;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Services.Implementations;

public class OrderService(
    ECommerceDbContext context,
    IOrderRepository orderRepository,
    ILogger<OrderService> logger) : IOrderService
{
    private static OrderResponseDto Map(Order order)
    {
        var response = new OrderResponseDto();
        PopulateOrderResponse(order, response);
        return response;
    }

    private static AdminOrderResponseDto MapForAdmin(Order order)
    {
        var response = new AdminOrderResponseDto
        {
            CustomerName = order.User?.FullName ?? string.Empty,
            CustomerEmail = order.User?.Email ?? string.Empty
        };
        PopulateOrderResponse(order, response);
        return response;
    }

    private static void PopulateOrderResponse(
        Order order,
        OrderResponseDto response)
    {
        response.OrderId = order.OrderId;
        response.OrderDate = order.OrderDate;
        response.Status = order.Status;
        response.ShippingFullName = order.ShippingFullName;
        response.PhoneNumber = order.PhoneNumber;
        response.AddressLine1 = order.AddressLine1;
        response.AddressLine2 = order.AddressLine2;
        response.City = order.City;
        response.State = order.State;
        response.PostalCode = order.PostalCode;
        response.Country = order.Country;
        response.Subtotal = order.Subtotal;
        response.ShippingFee = order.ShippingFee;
        response.TotalAmount = order.TotalAmount;
        response.Items = order.OrderItems.Select(item =>
            new OrderItemResponseDto
            {
                OrderItemId = item.OrderItemId,
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity,
                Subtotal = item.UnitPrice * item.Quantity
            }).ToList();
        response.PaymentMethod = order.Payment?.PaymentMethod ?? string.Empty;
        response.PaymentStatus = order.Payment?.PaymentStatus ?? string.Empty;
        response.TransactionReference = order.Payment?.TransactionReference;
    }

    // CHECKOUT
    public async Task<OrderResponseDto> CheckoutAsync(
        int userId,
        CheckoutRequestDto request)
    {
        logger.LogInformation(
            "Checkout started for User {UserId}",
            userId);

        await using var transaction =
            await context.Database.BeginTransactionAsync();

        try
        {
            var cart = await orderRepository.GetCartByUserIdAsync(userId);

            if (cart is null || !cart.CartItems.Any())
            {
                logger.LogWarning(
                    "Checkout rejected because cart is empty for User {UserId}",
                    userId);

                throw new InvalidOperationException(
                    "Your cart is empty.");
            }

            decimal subtotal = 0;

            foreach (var item in cart.CartItems)
            {
                var product = item.Product;

                if (product is null || !product.IsActive)
                {
                    logger.LogWarning(
                        "Checkout rejected due to unavailable product for User {UserId}",
                        userId);

                    throw new InvalidOperationException(
                        "A product in your cart is unavailable.");
                }

                if (item.Quantity > product.StockQuantity)
                {
                    logger.LogWarning(
                        "Checkout rejected due to insufficient stock. ProductId: {ProductId}, Requested: {RequestedQuantity}, Available: {AvailableStock}",
                        product.ProductId,
                        item.Quantity,
                        product.StockQuantity);

                    throw new InvalidOperationException(
                        $"Insufficient stock for {product.ProductName}.");
                }

                subtotal += product.Price * item.Quantity;
            }

            const decimal shippingFee = 50m;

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

                product.StockQuantity -= item.Quantity;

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

            await orderRepository.AddOrderAsync(order);

            cart.CartItems.Clear();
            cart.UpdatedAt = DateTime.UtcNow;

            await orderRepository.SaveChangesAsync();

            await transaction.CommitAsync();

            logger.LogInformation(
                "Checkout completed successfully. OrderId: {OrderId}, UserId: {UserId}, TotalAmount: {TotalAmount}",
                order.OrderId,
                userId,
                order.TotalAmount);

            return Map(order);
        }
        catch (Exception exception)
        {
            await transaction.RollbackAsync();

            logger.LogError(
                exception,
                "Checkout failed for User {UserId}",
                userId);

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
            logger.LogWarning(
                "Order lookup failed or access denied. OrderId: {OrderId}, UserId: {UserId}",
                orderId,
                userId);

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

        logger.LogInformation(
            "Retrieved {OrderCount} orders for User {UserId}",
            orders.Count,
            userId);

        return orders.Select(Map).ToList();
    }

    public async Task<List<AdminOrderResponseDto>> GetAllOrdersForAdminAsync()
    {
        var orders = await orderRepository.GetAllOrdersAsync();
        return orders.Select(MapForAdmin).ToList();
    }

    public async Task<AdminOrderResponseDto?> GetOrderForAdminAsync(int orderId)
    {
        var order = await orderRepository.GetOrderByIdAsync(orderId);
        return order is null ? null : MapForAdmin(order);
    }

    public async Task<AdminOrderResponseDto?> UpdateOrderStatusAsync(
        int orderId,
        string status)
    {
        var order = await orderRepository.GetOrderByIdAsync(orderId);
        if (order is null)
        {
            return null;
        }

        if (!IsAllowedAdminStatusTransition(order.Status, status))
        {
            throw new InvalidOperationException(
                $"Order status cannot change from {order.Status} to {status}.");
        }

        if (status == "Cancelled")
        {
            var cancelled = await CancelOrderAsync(order.UserId, orderId);
            if (!cancelled)
            {
                return null;
            }
        }
        else
        {
            order.Status = status;
            await orderRepository.SaveChangesAsync();
        }

        return MapForAdmin(order);
    }

    private static bool IsAllowedAdminStatusTransition(
        string currentStatus,
        string newStatus) =>
        (currentStatus, newStatus) switch
        {
            ("Pending", "Confirmed" or "Cancelled") => true,
            ("Confirmed", "Processing" or "Cancelled") => true,
            ("Processing", "Shipped") => true,
            ("Shipped", "Delivered") => true,
            _ => false
        };

    // CANCEL ORDER
    public async Task<bool> CancelOrderAsync(
        int userId,
        int orderId)
    {
        logger.LogInformation(
            "Order cancellation requested. OrderId: {OrderId}, UserId: {UserId}",
            orderId,
            userId);

        await using var transaction =
            await context.Database.BeginTransactionAsync();

        try
        {
            var order = await context.Orders
                .Include(o => o.OrderItems)
                .Include(o => o.Payment)
                .FirstOrDefaultAsync(o =>
                    o.OrderId == orderId &&
                    o.UserId == userId);

            if (order is null)
            {
                logger.LogWarning(
                    "Order cancellation failed because order was not found. OrderId: {OrderId}, UserId: {UserId}",
                    orderId,
                    userId);

                return false;
            }

            if (order.Status is not ("Pending" or "Confirmed"))
            {
                logger.LogWarning(
                    "Order cancellation rejected. OrderId: {OrderId}, CurrentStatus: {Status}",
                    orderId,
                    order.Status);

                throw new InvalidOperationException(
                    "This order cannot be cancelled.");
            }

            foreach (var item in order.OrderItems)
            {
                var product = await context.Products
                    .FirstOrDefaultAsync(p =>
                        p.ProductId == item.ProductId);

                if (product is not null)
                {
                    product.StockQuantity += item.Quantity;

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

            order.Status = "Cancelled";

            if (order.Payment is not null &&
                order.Payment.PaymentStatus == "Successful")
            {
                order.Payment.PaymentStatus = "Refunded";
            }

            await context.SaveChangesAsync();

            await transaction.CommitAsync();

            logger.LogInformation(
                "Order cancelled successfully. OrderId: {OrderId}, UserId: {UserId}",
                orderId,
                userId);

            return true;
        }
        catch (Exception exception)
        {
            await transaction.RollbackAsync();

            logger.LogError(
                exception,
                "Order cancellation failed. OrderId: {OrderId}, UserId: {UserId}",
                orderId,
                userId);

            throw;
        }
    }
}
