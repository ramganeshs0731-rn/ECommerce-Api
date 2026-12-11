namespace ECommerce.Api.DTOs;

public record InventoryItemResponse(
    int InventoryId,
    int ProductId,
    string ProductName,
    string SKU,
    int AvailableStock,
    int ReorderLevel,
    string StockStatus,
    DateTime LastUpdated
);

public record AdjustStockRequest(
    int QuantityDelta,
    int? ReorderLevel = null
);

public record SetStockRequest(
    int AvailableStock,
    int? ReorderLevel = null
);