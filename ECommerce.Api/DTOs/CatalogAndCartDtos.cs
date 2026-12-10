namespace ECommerce.Api.DTOs;

public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize
);

public record AddToCartRequest(int ProductId, int Quantity);
public record UpdateCartItemRequest(int Quantity);

public record CartItemResponse(
    int CartItemId,
    int ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    int StockQuantity,
    decimal Subtotal
);

public record CartResponse(
    int CartId,
    IReadOnlyList<CartItemResponse> Items,
    int TotalItems,
    decimal TotalAmount
);