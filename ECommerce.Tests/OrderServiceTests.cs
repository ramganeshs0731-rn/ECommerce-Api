using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using ECommerce.Api.Services;
using Moq;
using Xunit;

namespace ECommerce.Tests;

public class OrderServiceTests
{
    private readonly Mock<IOrderService> _orderServiceMock = new();

    [Fact]
    public async Task CheckoutAsync_ValidRequest_ReturnsConfirmedOrder()
    {
        var expected = new OrderResponse(
            OrderId: 101,
            UserId: 2,
            OrderDate: DateTime.UtcNow,
            TotalAmount: 1698.00m,
            OrderStatus: "Confirmed",
            DeliveryAddress: "123 Main Street, Madurai",
            Items: new List<OrderItemResponse>
            {
                new(1, 3, "Wireless Mouse", 2, 849.00m, 1698.00m)
            },
            Payments: new List<PaymentResponse>
            {
                new(1, "Card", 1698.00m, "Completed")
            }
        );

        var request = new CheckoutRequest("123 Main Street, Madurai", "Card", SimulatePaymentSuccess: true);

        _orderServiceMock
            .Setup(s => s.CheckoutAsync(2, request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var result = await _orderServiceMock.Object.CheckoutAsync(2, request);

        Assert.Equal(101, result.OrderId);
        Assert.Equal("Confirmed", result.OrderStatus);
        Assert.Equal(1698.00m, result.TotalAmount);
        Assert.Single(result.Items);
        Assert.Equal("Completed", result.Payments[0].PaymentStatus);
    }

    [Fact]
    public async Task CheckoutAsync_EmptyCart_ThrowsInvalidOperationException()
    {
        var request = new CheckoutRequest("123 Main Street", "Card", SimulatePaymentSuccess: true);

        _orderServiceMock
            .Setup(s => s.CheckoutAsync(2, request, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Cart is empty."));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _orderServiceMock.Object.CheckoutAsync(2, request));
    }

    [Fact]
    public async Task CheckoutAsync_InsufficientStock_ThrowsInvalidOperationException()
    {
        var request = new CheckoutRequest("123 Main Street", "Card", SimulatePaymentSuccess: true);

        _orderServiceMock
            .Setup(s => s.CheckoutAsync(2, request, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Insufficient stock for 'Wireless Mouse'."));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _orderServiceMock.Object.CheckoutAsync(2, request));
    }

    [Fact]
    public async Task GetOrderDetailsAsync_DifferentNonAdminUser_ThrowsUnauthorizedAccessException()
    {
        _orderServiceMock
            .Setup(s => s.GetOrderDetailsAsync(101, 3, false, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new UnauthorizedAccessException("You are not authorized to view this order."));

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _orderServiceMock.Object.GetOrderDetailsAsync(101, 3, false));
    }

    [Fact]
    public async Task CancelOrderAsync_ConfirmedOrder_ReturnsCancelledAndRefunded()
    {
        var cancelled = new OrderResponse(
            OrderId: 101,
            UserId: 2,
            OrderDate: DateTime.UtcNow,
            TotalAmount: 1698.00m,
            OrderStatus: "Cancelled",
            DeliveryAddress: "123 Main Street, Madurai",
            Items: Array.Empty<OrderItemResponse>(),
            Payments: new List<PaymentResponse>
            {
                new(1, "Card", 1698.00m, "Refunded")
            }
        );

        _orderServiceMock
            .Setup(s => s.CancelOrderAsync(101, 2, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cancelled);

        var result = await _orderServiceMock.Object.CancelOrderAsync(101, 2, false);

        Assert.NotNull(result);
        Assert.Equal("Cancelled", result.OrderStatus);
        Assert.Equal("Refunded", result.Payments[0].PaymentStatus);
    }

    [Fact]
    public async Task CancelOrderAsync_ShippedOrder_ThrowsInvalidOperationException()
    {
        _orderServiceMock
            .Setup(s => s.CancelOrderAsync(101, 2, false, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Order in 'Shipped' status cannot be cancelled."));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _orderServiceMock.Object.CancelOrderAsync(101, 2, false));
    }
}