export interface Product {
  productId: number;
  productName: string;
  description?: string | null;
  sku: string;
  price: number;
  stockQuantity: number;
  createdAt: string;
  categoryId: number;
  categoryName: string;
  isActive: boolean;
}

export interface CreateProductRequest {
  productName: string;
  description?: string | null;
  sku: string;
  price: number;
  stockQuantity: number;
  categoryId: number;
  isActive: boolean;
}

export interface UpdateProductRequest {
  productName: string;
  description?: string | null;
  sku: string;
  price: number;
  stockQuantity: number;
  categoryId: number;
  isActive: boolean;
}