using ECommerce.Api.Data;
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Services;

public class CartService : ICartService
{
    private readonly ApplicationDbContext _db;

    public CartService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<CartResponse> GetCartAsync(int userId, CancellationToken cancellationToken = default)
    {
        var cart = await _db.Carts
            .AsNoTracking()
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CartId)
            .Select(c => new
            {
                c.CartId,
                Items = c.Items.Select(ci => new CartItemResponse(
                    ci.CartItemId,
                    ci.ProductId,
                    ci.Product != null ? ci.Product.ProductName : string.Empty,
                    ci.Product != null ? ci.Product.Price : 0m,
                    ci.Quantity,
                    ci.Product != null ? ci.Product.StockQuantity : 0,
                    (ci.Product != null ? ci.Product.Price : 0m) * ci.Quantity
                )).ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (cart is null)
        {
            return new CartResponse(0, Array.Empty<CartItemResponse>(), 0, 0m);
        }

        return new CartResponse(
            cart.CartId,
            cart.Items,
            cart.Items.Sum(x => x.Quantity),
            cart.Items.Sum(x => x.Subtotal)
        );
    }

    public async Task<CartResponse> AddItemAsync(int userId, AddToCartRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.", nameof(request.Quantity));
        }

        var product = await _db.Products
            .FirstOrDefaultAsync(p => p.ProductId == request.ProductId, cancellationToken)
            ?? throw new KeyNotFoundException("Product not found.");

        if (!product.IsActive)
        {
            throw new InvalidOperationException("Product is unavailable.");
        }

        var cart = await GetOrCreateCartEntityAsync(userId, cancellationToken);
        var existingItem = await _db.CartItems
            .FirstOrDefaultAsync(ci => ci.CartId == cart.CartId && ci.ProductId == request.ProductId, cancellationToken);

        var desiredQuantity = (existingItem?.Quantity ?? 0) + request.Quantity;

        if (desiredQuantity > product.StockQuantity)
        {
            throw new InvalidOperationException($"Only {product.StockQuantity} unit(s) available in stock.");
        }

        if (existingItem is null)
        {
            _db.CartItems.Add(new CartItem
            {
                CartId = cart.CartId,
                ProductId = product.ProductId,
                Quantity = request.Quantity,
                CreatedAt = DateTime.UtcNow
            });
        }
        else
        {
            existingItem.Quantity = desiredQuantity;
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);

        return await GetCartAsync(userId, cancellationToken);
    }

    public async Task<CartResponse> UpdateItemQuantityAsync(
        int userId,
        int productId,
        UpdateCartItemRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.", nameof(request.Quantity));
        }

        var cart = await GetOrCreateCartEntityAsync(userId, cancellationToken);
        var item = await _db.CartItems
            .FirstOrDefaultAsync(ci => ci.CartId == cart.CartId && ci.ProductId == productId, cancellationToken)
            ?? throw new KeyNotFoundException("Cart item not found.");

        var product = await _db.Products
            .FirstOrDefaultAsync(p => p.ProductId == productId, cancellationToken)
            ?? throw new KeyNotFoundException("Product not found.");

        if (!product.IsActive)
        {
            throw new InvalidOperationException("Product is unavailable.");
        }

        if (request.Quantity > product.StockQuantity)
        {
            throw new InvalidOperationException($"Only {product.StockQuantity} unit(s) available in stock.");
        }

        item.Quantity = request.Quantity;
        cart.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);

        return await GetCartAsync(userId, cancellationToken);
    }

    public async Task<CartResponse> RemoveItemAsync(int userId, int productId, CancellationToken cancellationToken = default)
    {
        var cart = await GetOrCreateCartEntityAsync(userId, cancellationToken);
        var item = await _db.CartItems
            .FirstOrDefaultAsync(ci => ci.CartId == cart.CartId && ci.ProductId == productId, cancellationToken)
            ?? throw new KeyNotFoundException("Cart item not found.");

        _db.CartItems.Remove(item);
        cart.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);

        return await GetCartAsync(userId, cancellationToken);
    }

    private async Task<Cart> GetOrCreateCartEntityAsync(int userId, CancellationToken cancellationToken)
    {
        var cart = await _db.Carts
            .OrderByDescending(c => c.CartId)
            .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

        if (cart is not null)
        {
            return cart;
        }

        cart = new Cart
        {
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _db.Carts.Add(cart);
        await _db.SaveChangesAsync(cancellationToken);
        return cart;
    }
}