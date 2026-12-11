namespace ECommerce.Api.DTOs;

public record DashboardSummaryResponse(
    decimal TotalSales,
    int TotalOrders,
    int TotalProducts,
    int TotalCustomers,
    int LowStockCount,
    int OutOfStockCount
);

public record OrderStatusSummaryItem(
    string OrderStatus,
    int OrderCount,
    decimal TotalAmount
);

public record ProductSalesReportItem(
    int ProductId,
    string ProductName,
    int OrderCount,
    int UnitsSold,
    decimal TotalSales
);

public record DashboardReportResponse(
    DashboardSummaryResponse Summary,
    IReadOnlyList<OrderStatusSummaryItem> OrderStatusBreakdown,
    IReadOnlyList<ProductSalesReportItem> ProductSales,
    IReadOnlyList<InventoryItemResponse> LowStockItems
);