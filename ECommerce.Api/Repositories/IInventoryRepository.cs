using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;

namespace ECommerce.Api.Repositories;

public interface IInventoryRepository
{
    Task<IReadOnlyList<InventoryItemResponse>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<InventoryItemResponse>> GetByStockStatusAsync(string status, CancellationToken ct = default);
    Task<(Inventory? Inventory, Product? Product)> GetTrackedByProductIdAsync(int productId, CancellationToken ct = default);
    Task AddInventoryAsync(Inventory inventory, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}