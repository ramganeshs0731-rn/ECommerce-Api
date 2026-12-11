using ECommerce.Api.DTOs;
using ECommerce.Api.Repositories;
using ECommerce.Api.Services;
using Moq;
using Xunit;

namespace ECommerce.Tests;

public class DashboardServiceTests
{
    private readonly Mock<IDashboardRepository> _repoMock = new();

    [Fact]
    public async Task GetSummaryAsync_ReturnsAggregatedMetrics()
    {
        var expected = new DashboardSummaryResponse(
            TotalSales: 1599.00m,
            TotalOrders: 1,
            TotalProducts: 2,
            TotalCustomers: 2,
            LowStockCount: 0,
            OutOfStockCount: 0
        );

        _repoMock.Setup(r => r.GetSummaryAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var service = new DashboardService(_repoMock.Object);
        var result = await service.GetSummaryAsync();

        Assert.Equal(1599.00m, result.TotalSales);
        Assert.Equal(1, result.TotalOrders);
        Assert.Equal(2, result.TotalProducts);
        Assert.Equal(2, result.TotalCustomers);
    }

    [Fact]
    public async Task GetReportAsync_CombinesSummaryStatusesSalesAndLowStock()
    {
        var summary = new DashboardSummaryResponse(1599.00m, 1, 2, 2, 1, 0);
        var statuses = new List<OrderStatusSummaryItem> { new("Confirmed", 1, 1599.00m) };
        var productSales = new List<ProductSalesReportItem> { new(4, "C# in Depth", 1, 1, 1599.00m) };
        var lowStock = new List<InventoryItemResponse>
        {
            new(2, 4, "C# in Depth", "SKU-CS-002", 4, 10, "LowStock", DateTime.UtcNow)
        };

        _repoMock.Setup(r => r.GetSummaryAsync(It.IsAny<CancellationToken>())).ReturnsAsync(summary);
        _repoMock.Setup(r => r.GetOrderStatusBreakdownAsync(It.IsAny<CancellationToken>())).ReturnsAsync(statuses);
        _repoMock.Setup(r => r.GetProductSalesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(productSales);
        _repoMock.Setup(r => r.GetLowOrOutOfStockItemsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(lowStock);

        var service = new DashboardService(_repoMock.Object);
        var report = await service.GetReportAsync();

        Assert.Equal(1599.00m, report.Summary.TotalSales);
        Assert.Single(report.OrderStatusBreakdown);
        Assert.Single(report.ProductSales);
        Assert.Single(report.LowStockItems);
    }
}