using ECommerce.Api.Data;
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public class InventoryRepository(ApplicationDbContext dbContext) : IInventoryRepository
{
    public async Task<IReadOnlyList<InventoryItemResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await LoadInventoryItemsAsync(ct);

        return items
            .OrderBy(x => x.ProductName)
            .ToList();
    }

    public async Task<IReadOnlyList<InventoryItemResponse>> GetByStockStatusAsync(
        string status,
        CancellationToken ct = default)
    {
        var items = await LoadInventoryItemsAsync(ct);

        return status switch
        {
            "OutOfStock" => items
                .Where(x => x.AvailableStock == 0)
                .OrderBy(x => x.ProductName)
                .ToList(),
            "LowStock" => items
                .Where(x => x.AvailableStock > 0 && x.AvailableStock <= x.ReorderLevel)
                .OrderBy(x => x.AvailableStock)
                .ThenBy(x => x.ProductName)
                .ToList(),
            _ => items
                .OrderBy(x => x.ProductName)
                .ToList()
        };
    }

    public async Task<(Inventory? Inventory, Product? Product)> GetTrackedByProductIdAsync(
        int productId,
        CancellationToken ct = default)
    {
        var product = await dbContext.Products
            .FirstOrDefaultAsync(p => p.ProductId == productId, ct);

        if (product is null)
        {
            return (null, null);
        }

        var inventory = await dbContext.Inventories
            .FirstOrDefaultAsync(i => i.ProductId == productId, ct);

        return (inventory, product);
    }

    public async Task AddInventoryAsync(Inventory inventory, CancellationToken ct = default)
    {
        await dbContext.Inventories.AddAsync(inventory, ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        await dbContext.SaveChangesAsync(ct);
    }

    private async Task<List<InventoryItemResponse>> LoadInventoryItemsAsync(CancellationToken ct)
    {
        var inventories = await dbContext.Inventories
            .AsNoTracking()
            .ToListAsync(ct);

        var products = await dbContext.Products
            .AsNoTracking()
            .ToDictionaryAsync(p => p.ProductId, ct);

        return inventories
            .Select(inv =>
            {
                products.TryGetValue(inv.ProductId, out var prod);

                return new InventoryItemResponse(
                    inv.InventoryId,
                    inv.ProductId,
                    prod?.ProductName ?? string.Empty,
                    prod?.SKU ?? string.Empty,
                    inv.AvailableStock,
                    inv.ReorderLevel,
                    inv.AvailableStock == 0
                        ? "OutOfStock"
                        : inv.AvailableStock <= inv.ReorderLevel
                            ? "LowStock"
                            : "Healthy",
                    inv.LastUpdated
                );
            })
            .ToList();
    }
}