using ECommerce.Api.Data;
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Services;

public class OrderService : IOrderService
{
    private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "Pending",
        "Confirmed",
        "Shipped",
        "Delivered",
        "Cancelled"
    };

    private static readonly HashSet<string> NonCancellableStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "Shipped",
        "Delivered",
        "Cancelled"
    };

    private readonly ApplicationDbContext _context;

    public OrderService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OrderResponse> CheckoutAsync(int userId, CheckoutRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.DeliveryAddress))
            throw new ArgumentException("Delivery address is required.");

        var paymentMethod = string.IsNullOrWhiteSpace(request.PaymentMethod)
            ? "Card"
            : request.PaymentMethod.Trim();

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var cart = await _context.Carts
                .Include(c => c.Items)
                    .ThenInclude(ci => ci.Product)
                .OrderByDescending(c => c.CartId)
                .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

            if (cart is null || cart.Items.Count == 0)
                throw new InvalidOperationException("Cart is empty.");

            var orderItems = new List<OrderItem>();
            decimal totalAmount = 0m;

            foreach (var cartItem in cart.Items)
            {
                if (cartItem.Quantity <= 0)
                    throw new ArgumentException($"Invalid quantity for product ID {cartItem.ProductId}.");

                var product = cartItem.Product
                    ?? await _context.Products.FirstOrDefaultAsync(p => p.ProductId == cartItem.ProductId, cancellationToken)
                    ?? throw new KeyNotFoundException($"Product with ID {cartItem.ProductId} not found.");

                if (product.StockQuantity < cartItem.Quantity)
                    throw new InvalidOperationException($"Insufficient stock for '{product.ProductName}'.");

                var unitPrice = product.Price;
                totalAmount += unitPrice * cartItem.Quantity;

                product.StockQuantity -= cartItem.Quantity;

                orderItems.Add(new OrderItem
                {
                    ProductId = product.ProductId,
                    Quantity = cartItem.Quantity,
                    UnitPrice = unitPrice,
                    Product = product
                });
            }

            var paymentSucceeded = request.SimulatePaymentSuccess;
            var paymentStatus = paymentSucceeded ? "Completed" : "Failed";
            var orderStatus = paymentSucceeded ? "Confirmed" : "PaymentFailed";

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = totalAmount,
                OrderStatus = orderStatus,
                DeliveryAddress = request.DeliveryAddress.Trim(),
                OrderItems = orderItems
            };

            if (!paymentSucceeded)
            {
                foreach (var item in orderItems)
                {
                    item.Product.StockQuantity += item.Quantity;
                }
            }

            order.Payments.Add(new Payment
            {
                PaymentMethod = paymentMethod,
                Amount = totalAmount,
                PaymentStatus = paymentStatus
            });

            _context.Orders.Add(order);

            if (paymentSucceeded)
            {
                _context.CartItems.RemoveRange(cart.Items);
                cart.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return MapToResponse(order);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<IReadOnlyList<OrderSummaryResponse>> GetOrdersForUserAsync(int userId, CancellationToken cancellationToken = default)
    {
        var orders = await _context.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems)
            .Include(o => o.Payments)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ThenByDescending(o => o.OrderId)
            .ToListAsync(cancellationToken);

        return orders.Select(o => new OrderSummaryResponse(
            o.OrderId,
            o.OrderDate,
            o.TotalAmount,
            o.OrderStatus,
            o.DeliveryAddress,
            o.OrderItems.Sum(i => i.Quantity),
            o.Payments.OrderByDescending(p => p.PaymentId).FirstOrDefault()?.PaymentStatus
        )).ToList();
    }

    public async Task<OrderResponse?> GetOrderDetailsAsync(int orderId, int userId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var order = await _context.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.OrderId == orderId, cancellationToken);

        if (order is null)
            return null;

        if (!isAdmin && order.UserId != userId)
            throw new UnauthorizedAccessException("You are not authorized to view this order.");

        return MapToResponse(order);
    }

    public async Task<OrderResponse?> CancelOrderAsync(int orderId, int userId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                .Include(o => o.Payments)
                .FirstOrDefaultAsync(o => o.OrderId == orderId, cancellationToken);

            if (order is null)
                return null;

            if (!isAdmin && order.UserId != userId)
                throw new UnauthorizedAccessException("You are not authorized to cancel this order.");

            if (NonCancellableStatuses.Contains(order.OrderStatus))
                throw new InvalidOperationException($"Order in '{order.OrderStatus}' status cannot be cancelled.");

            if (string.Equals(order.OrderStatus, "Confirmed", StringComparison.OrdinalIgnoreCase))
            {
                foreach (var item in order.OrderItems)
                {
                    if (item.Product is not null)
                        item.Product.StockQuantity += item.Quantity;
                }
            }

            order.OrderStatus = "Cancelled";

            foreach (var payment in order.Payments.Where(p =>
                string.Equals(p.PaymentStatus, "Completed", StringComparison.OrdinalIgnoreCase)))
            {
                payment.PaymentStatus = "Refunded";
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return MapToResponse(order);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<OrderResponse?> UpdateStatusAsync(int orderId, string newStatus, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(newStatus) || !AllowedStatuses.Contains(newStatus.Trim()))
            throw new ArgumentException($"Invalid order status '{newStatus}'.");

        var order = await _context.Orders
            .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.OrderId == orderId, cancellationToken);

        if (order is null)
            return null;

        order.OrderStatus = newStatus.Trim();
        await _context.SaveChangesAsync(cancellationToken);
        return MapToResponse(order);
    }

    private static OrderResponse MapToResponse(Order order)
    {
        var items = order.OrderItems.Select(i => new OrderItemResponse(
            i.OrderItemId,
            i.ProductId,
            i.Product?.ProductName ?? string.Empty,
            i.Quantity,
            i.UnitPrice,
            i.UnitPrice * i.Quantity
        )).ToList();

        var payments = order.Payments.Select(p => new PaymentResponse(
            p.PaymentId,
            p.PaymentMethod,
            p.Amount,
            p.PaymentStatus
        )).ToList();

        return new OrderResponse(
            order.OrderId,
            order.UserId,
            order.OrderDate,
            order.TotalAmount,
            order.OrderStatus,
            order.DeliveryAddress,
            items,
            payments
        );
    }
}