using ECommerce.Api.DTOs;

namespace ECommerce.Api.Services;

public interface ICartService
{
    Task<CartResponse> GetCartAsync(int userId, CancellationToken ct = default);
    Task<CartResponse> AddItemAsync(int userId, AddToCartRequest request, CancellationToken ct = default);
    Task<CartResponse> UpdateItemQuantityAsync(int userId, int productId, UpdateCartItemRequest request, CancellationToken ct = default);
    Task<CartResponse> RemoveItemAsync(int userId, int productId, CancellationToken ct = default);
}