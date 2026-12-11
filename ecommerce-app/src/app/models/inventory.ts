export type StockStatus = 'Healthy' | 'LowStock' | 'OutOfStock';

export interface InventoryItem {
  inventoryId: number;
  productId: number;
  productName: string;
  sku: string;
  availableStock: number;
  reorderLevel: number;
  stockStatus: StockStatus;
  lastUpdated: string;
}

export interface AdjustStockRequest {
  quantityDelta: number;
  reorderLevel?: number | null;
}

export interface SetStockRequest {
  availableStock: number;
  reorderLevel?: number | null;
}