using ECommerce.Api.DTOs;

namespace ECommerce.Api.Repositories;

public interface IDashboardRepository
{
    Task<DashboardSummaryResponse> GetSummaryAsync(CancellationToken ct = default);
    Task<IReadOnlyList<OrderStatusSummaryItem>> GetOrderStatusBreakdownAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ProductSalesReportItem>> GetProductSalesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<InventoryItemResponse>> GetLowOrOutOfStockItemsAsync(CancellationToken ct = default);
}