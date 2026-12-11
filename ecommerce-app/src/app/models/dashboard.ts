import { InventoryItem } from './inventory';

export interface DashboardSummary {
  totalSales: number;
  totalOrders: number;
  totalProducts: number;
  totalCustomers: number;
  lowStockCount: number;
  outOfStockCount: number;
}

export interface OrderStatusSummaryItem {
  orderStatus: string;
  orderCount: number;
  totalAmount: number;
}

export interface ProductSalesReportItem {
  productId: number;
  productName: string;
  orderCount: number;
  unitsSold: number;
  totalSales: number;
}

export interface DashboardReport {
  summary: DashboardSummary;
  orderStatusBreakdown: OrderStatusSummaryItem[];
  productSales: ProductSalesReportItem[];
  lowStockItems: InventoryItem[];
}