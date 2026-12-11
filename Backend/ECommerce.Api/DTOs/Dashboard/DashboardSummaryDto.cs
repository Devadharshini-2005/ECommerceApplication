namespace ECommerce.Api.DTOs.Dashboard;

public class DashboardSummaryDto
{
    public int TotalProducts { get; set; }

    public int ActiveProducts { get; set; }

    public int TotalCategories { get; set; }

    public int TotalCustomers { get; set; }

    public int TotalOrders { get; set; }

    public int PendingOrders { get; set; }

    public int LowStockProducts { get; set; }

    public decimal TotalRevenue { get; set; }
}