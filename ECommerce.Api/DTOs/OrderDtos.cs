namespace ECommerce.Api.DTOs;

public record CheckoutRequest(
    string DeliveryAddress,
    string PaymentMethod = "Card",
    bool SimulatePaymentSuccess = true
);

public record OrderItemResponse(
    int OrderItemId,
    int ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal Subtotal
);

public record PaymentResponse(
    int PaymentId,
    string PaymentMethod,
    decimal Amount,
    string PaymentStatus
);

public record OrderResponse(
    int OrderId,
    int UserId,
    DateTime OrderDate,
    decimal TotalAmount,
    string OrderStatus,
    string DeliveryAddress,
    IReadOnlyList<OrderItemResponse> Items,
    IReadOnlyList<PaymentResponse> Payments
);

public record OrderSummaryResponse(
    int OrderId,
    DateTime OrderDate,
    decimal TotalAmount,
    string OrderStatus,
    string DeliveryAddress,
    int ItemCount,
    string? PaymentStatus
);

public record UpdateOrderStatusRequest(string OrderStatus);