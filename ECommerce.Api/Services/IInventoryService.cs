using ECommerce.Api.DTOs;

namespace ECommerce.Api.Services;

public interface IInventoryService
{
    Task<IReadOnlyList<InventoryItemResponse>> GetAllInventoryAsync(CancellationToken ct = default);
    Task<IReadOnlyList<InventoryItemResponse>> GetLowStockAsync(CancellationToken ct = default);
    Task<IReadOnlyList<InventoryItemResponse>> GetOutOfStockAsync(CancellationToken ct = default);
    Task<InventoryItemResponse> AdjustStockAsync(int productId, AdjustStockRequest request, CancellationToken ct = default);
    Task<InventoryItemResponse> SetStockAsync(int productId, SetStockRequest request, CancellationToken ct = default);
}