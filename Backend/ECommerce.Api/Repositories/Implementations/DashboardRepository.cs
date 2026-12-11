using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Dashboard;
using ECommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories.Implementations;

public class DashboardRepository(ECommerceDbContext context)
    : IDashboardRepository
{
    private const int LowStockThreshold = 5;

    public async Task<DashboardSummaryDto> GetSummaryAsync()
    {
        var totalProducts = await context.Products.CountAsync();

        var activeProducts = await context.Products
            .CountAsync(p => p.IsActive);

        var totalCategories = await context.Categories.CountAsync();

        var totalCustomers = await context.Users
            .CountAsync(u => u.Role == "Customer");

        var totalOrders = await context.Orders.CountAsync();

        var pendingOrders = await context.Orders
            .CountAsync(o => o.Status == "Pending");

        var lowStockProducts = await context.Products
            .CountAsync(p => p.IsActive &&
                             p.StockQuantity <= LowStockThreshold);

        var totalRevenue = await context.Payments
            .Where(p => p.PaymentStatus == "Successful")
            .SumAsync(p => (decimal?)p.Amount) ?? 0m;

        return new DashboardSummaryDto
        {
            TotalProducts = totalProducts,
            ActiveProducts = activeProducts,
            TotalCategories = totalCategories,
            TotalCustomers = totalCustomers,
            TotalOrders = totalOrders,
            PendingOrders = pendingOrders,
            LowStockProducts = lowStockProducts,
            TotalRevenue = totalRevenue
        };
    }
}