using ECommerce.Api.DTOs;
using ECommerce.Api.Repositories;

namespace ECommerce.Api.Services;

public class DashboardService(IDashboardRepository dashboardRepository) : IDashboardService
{
    public async Task<DashboardSummaryResponse> GetSummaryAsync(CancellationToken ct = default)
    {
        return await dashboardRepository.GetSummaryAsync(ct);
    }

    public async Task<DashboardReportResponse> GetReportAsync(CancellationToken ct = default)
    {
        var summary = await dashboardRepository.GetSummaryAsync(ct);
        var orderStatusBreakdown = await dashboardRepository.GetOrderStatusBreakdownAsync(ct);
        var productSales = await dashboardRepository.GetProductSalesAsync(ct);
        var lowStockItems = await dashboardRepository.GetLowOrOutOfStockItemsAsync(ct);

        return new DashboardReportResponse(
            summary,
            orderStatusBreakdown,
            productSales,
            lowStockItems
        );
    }
}