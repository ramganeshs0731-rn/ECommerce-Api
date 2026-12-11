using ECommerce.Api.Data;
using ECommerce.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public class DashboardRepository(ApplicationDbContext dbContext) : IDashboardRepository
{
    public async Task<DashboardSummaryResponse> GetSummaryAsync(CancellationToken ct = default)
    {
        var totalSales = await dbContext.Orders
            .AsNoTracking()
            .Where(o => o.OrderStatus != "Cancelled")
            .SumAsync(o => (decimal?)o.TotalAmount, ct) ?? 0m;

        var totalOrders = await dbContext.Orders
            .AsNoTracking()
            .CountAsync(ct);

        var totalProducts = await dbContext.Products
            .AsNoTracking()
            .CountAsync(ct);

        var totalCustomers = await dbContext.Users
            .AsNoTracking()
            .CountAsync(u => u.Role == "Customer", ct);

        var lowStockCount = await dbContext.Inventories
            .AsNoTracking()
            .CountAsync(i => i.AvailableStock > 0 && i.AvailableStock <= i.ReorderLevel, ct);

        var outOfStockCount = await dbContext.Inventories
            .AsNoTracking()
            .CountAsync(i => i.AvailableStock == 0, ct);

        return new DashboardSummaryResponse(
            totalSales,
            totalOrders,
            totalProducts,
            totalCustomers,
            lowStockCount,
            outOfStockCount
        );
    }

    public async Task<IReadOnlyList<OrderStatusSummaryItem>> GetOrderStatusBreakdownAsync(CancellationToken ct = default)
    {
        return await dbContext.Orders
            .AsNoTracking()
            .GroupBy(o => o.OrderStatus)
            .Select(g => new OrderStatusSummaryItem(
                g.Key,
                g.Count(),
                g.Where(o => o.OrderStatus != "Cancelled").Sum(o => (decimal?)o.TotalAmount) ?? 0m
            ))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<ProductSalesReportItem>> GetProductSalesAsync(CancellationToken ct = default)
    {
        var validSalesByProduct = await (
            from oi in dbContext.OrderItems.AsNoTracking()
            join o in dbContext.Orders.AsNoTracking() on oi.OrderId equals o.OrderId
            where o.OrderStatus != "Cancelled"
            group new { oi, o.OrderId } by oi.ProductId into g
            select new
            {
                ProductId = g.Key,
                OrderCount = g.Select(x => x.OrderId).Distinct().Count(),
                UnitsSold = g.Sum(x => (int?)x.oi.Quantity) ?? 0,
                TotalSales = g.Sum(x => (decimal?)(x.oi.Quantity * x.oi.UnitPrice)) ?? 0m
            }
        ).ToListAsync(ct);

        var salesLookup = validSalesByProduct.ToDictionary(x => x.ProductId);

        var products = await dbContext.Products
            .AsNoTracking()
            .Select(p => new { p.ProductId, p.ProductName })
            .ToListAsync(ct);

        return products
            .Select(p =>
            {
                salesLookup.TryGetValue(p.ProductId, out var stats);
                return new ProductSalesReportItem(
                    p.ProductId,
                    p.ProductName,
                    stats?.OrderCount ?? 0,
                    stats?.UnitsSold ?? 0,
                    stats?.TotalSales ?? 0m
                );
            })
            .OrderByDescending(x => x.TotalSales)
            .ThenBy(x => x.ProductName)
            .ToList();
    }

    public async Task<IReadOnlyList<InventoryItemResponse>> GetLowOrOutOfStockItemsAsync(CancellationToken ct = default)
    {
        return await (
            from inv in dbContext.Inventories.AsNoTracking()
            join prod in dbContext.Products.AsNoTracking() on inv.ProductId equals prod.ProductId
            where inv.AvailableStock <= inv.ReorderLevel
            orderby inv.AvailableStock
            select new InventoryItemResponse(
                inv.InventoryId,
                prod.ProductId,
                prod.ProductName,
                prod.SKU,
                inv.AvailableStock,
                inv.ReorderLevel,
                inv.AvailableStock == 0 ? "OutOfStock" : "LowStock",
                inv.LastUpdated
            )
        )
        .ToListAsync(ct);
    }
}