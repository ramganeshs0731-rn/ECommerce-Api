using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories;

namespace ECommerce.Api.Services;

public class InventoryService(IInventoryRepository inventoryRepository) : IInventoryService
{
    public async Task<IReadOnlyList<InventoryItemResponse>> GetAllInventoryAsync(CancellationToken ct = default)
    {
        return await inventoryRepository.GetAllAsync(ct);
    }

    public async Task<IReadOnlyList<InventoryItemResponse>> GetLowStockAsync(CancellationToken ct = default)
    {
        return await inventoryRepository.GetByStockStatusAsync("LowStock", ct);
    }

    public async Task<IReadOnlyList<InventoryItemResponse>> GetOutOfStockAsync(CancellationToken ct = default)
    {
        return await inventoryRepository.GetByStockStatusAsync("OutOfStock", ct);
    }

    public async Task<InventoryItemResponse> AdjustStockAsync(
        int productId,
        AdjustStockRequest request,
        CancellationToken ct = default)
    {
        if (request.QuantityDelta == 0)
        {
            throw new ArgumentException("Quantity adjustment cannot be zero.", nameof(request));
        }

        if (request.ReorderLevel.HasValue && request.ReorderLevel.Value < 0)
        {
            throw new ArgumentException("Reorder level cannot be negative.", nameof(request));
        }

        var (inventory, product) = await inventoryRepository.GetTrackedByProductIdAsync(productId, ct);
        if (product is null)
        {
            throw new KeyNotFoundException($"Product with ID {productId} was not found.");
        }

        if (inventory is null)
        {
            inventory = new Inventory
            {
                ProductId = product.ProductId,
                AvailableStock = Math.Max(0, product.StockQuantity),
                ReorderLevel = 10,
                LastUpdated = DateTime.UtcNow
            };
            await inventoryRepository.AddInventoryAsync(inventory, ct);
        }

        var nextStock = inventory.AvailableStock + request.QuantityDelta;
        if (nextStock < 0)
        {
            throw new InvalidOperationException(
                $"Insufficient stock for '{product.ProductName}'. Available: {inventory.AvailableStock}, requested change: {request.QuantityDelta}.");
        }

        inventory.AvailableStock = nextStock;
        product.StockQuantity = nextStock;

        if (request.ReorderLevel.HasValue)
        {
            inventory.ReorderLevel = request.ReorderLevel.Value;
        }

        inventory.LastUpdated = DateTime.UtcNow;
        await inventoryRepository.SaveChangesAsync(ct);

        return MapToResponse(inventory, product);
    }

    public async Task<InventoryItemResponse> SetStockAsync(
        int productId,
        SetStockRequest request,
        CancellationToken ct = default)
    {
        if (request.AvailableStock < 0)
        {
            throw new ArgumentException("Available stock cannot be negative.", nameof(request));
        }

        if (request.ReorderLevel.HasValue && request.ReorderLevel.Value < 0)
        {
            throw new ArgumentException("Reorder level cannot be negative.", nameof(request));
        }

        var (inventory, product) = await inventoryRepository.GetTrackedByProductIdAsync(productId, ct);
        if (product is null)
        {
            throw new KeyNotFoundException($"Product with ID {productId} was not found.");
        }

        if (inventory is null)
        {
            inventory = new Inventory
            {
                ProductId = product.ProductId,
                AvailableStock = 0,
                ReorderLevel = 10,
                LastUpdated = DateTime.UtcNow
            };
            await inventoryRepository.AddInventoryAsync(inventory, ct);
        }

        inventory.AvailableStock = request.AvailableStock;
        product.StockQuantity = request.AvailableStock;

        if (request.ReorderLevel.HasValue)
        {
            inventory.ReorderLevel = request.ReorderLevel.Value;
        }

        inventory.LastUpdated = DateTime.UtcNow;
        await inventoryRepository.SaveChangesAsync(ct);

        return MapToResponse(inventory, product);
    }

    private static InventoryItemResponse MapToResponse(Inventory inventory, Product product)
    {
        var status = inventory.AvailableStock == 0
            ? "OutOfStock"
            : inventory.AvailableStock <= inventory.ReorderLevel
                ? "LowStock"
                : "Healthy";

        return new InventoryItemResponse(
            inventory.InventoryId,
            product.ProductId,
            product.ProductName,
            product.SKU,
            inventory.AvailableStock,
            inventory.ReorderLevel,
            status,
            inventory.LastUpdated
        );
    }
}