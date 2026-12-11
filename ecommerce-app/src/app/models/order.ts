export interface CheckoutRequest {
  deliveryAddress: string;
  paymentMethod: string;
  simulatePaymentSuccess: boolean;
}

export interface OrderItemResponse {
  orderItemId: number;
  productId: number;
  productName: string;
  quantity: number;
  unitPrice: number;
  lineTotal: number;
}

export interface PaymentResponse {
  paymentId: number;
  paymentMethod: string;
  amount: number;
  paymentStatus: string;
}

export interface OrderResponse {
  orderId: number;
  userId: number;
  orderDate: string;
  totalAmount: number;
  orderStatus: string;
  deliveryAddress: string;
  items: OrderItemResponse[];
  payments: PaymentResponse[];
}

export interface OrderSummaryResponse {
  orderId: number;
  orderDate: string;
  totalAmount: number;
  orderStatus: string;
  deliveryAddress: string;
  totalItems: number;
  paymentStatus?: string | null;
}