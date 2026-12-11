using ECommerce.Api.DTOs.Dashboard;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Interfaces;

namespace ECommerce.Api.Services.Implementations;

public class DashboardService(IDashboardRepository dashboardRepository)
    : IDashboardService
{
    public async Task<DashboardSummaryDto> GetSummaryAsync()
    {
        return await dashboardRepository.GetSummaryAsync();
    }
}