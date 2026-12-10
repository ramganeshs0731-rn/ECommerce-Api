using ECommerce.Api.DTOs;

namespace ECommerce.Api.Services;

public interface IOrderService
{
    Task<OrderResponse> CheckoutAsync(int userId, CheckoutRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderSummaryResponse>> GetOrdersForUserAsync(int userId, CancellationToken cancellationToken = default);
    Task<OrderResponse?> GetOrderDetailsAsync(int orderId, int userId, bool isAdmin, CancellationToken cancellationToken = default);
    Task<OrderResponse?> CancelOrderAsync(int orderId, int userId, bool isAdmin, CancellationToken cancellationToken = default);
    Task<OrderResponse?> UpdateStatusAsync(int orderId, string newStatus, CancellationToken cancellationToken = default);
}