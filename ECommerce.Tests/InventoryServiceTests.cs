using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories;
using ECommerce.Api.Services;
using Moq;
using Xunit;

namespace ECommerce.Tests;

public class InventoryServiceTests
{
    private readonly Mock<IInventoryRepository> _repoMock = new();

    private InventoryService CreateService() => new(_repoMock.Object);

    [Fact]
    public async Task GetAllInventoryAsync_ReturnsAllInventoryItems()
    {
        var expected = new List<InventoryItemResponse>
        {
            new(1, 3, "Wireless Mouse", "SKU-WM-001", 30, 10, "Healthy", DateTime.UtcNow),
            new(2, 4, "C# in Depth", "SKU-CS-002", 5, 10, "LowStock", DateTime.UtcNow)
        };

        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var service = CreateService();
        var result = await service.GetAllInventoryAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Wireless Mouse", result[0].ProductName);
    }

    [Fact]
    public async Task AdjustStockAsync_PositiveDelta_IncreasesAvailableAndProductStock()
    {
        var product = new Product { ProductId = 3, ProductName = "Wireless Mouse", SKU = "SKU-WM-001", StockQuantity = 30 };
        var inventory = new Inventory { InventoryId = 1, ProductId = 3, AvailableStock = 30, ReorderLevel = 10 };

        _repoMock.Setup(r => r.GetTrackedByProductIdAsync(3, It.IsAny<CancellationToken>()))
            .ReturnsAsync((inventory, product));
        _repoMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var service = CreateService();
        var result = await service.AdjustStockAsync(3, new AdjustStockRequest(10));

        Assert.Equal(40, result.AvailableStock);
        Assert.Equal(40, product.StockQuantity);
        Assert.Equal("Healthy", result.StockStatus);
        _repoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AdjustStockAsync_NegativeDeltaWithinStock_UpdatesStatusToLowStock()
    {
        var product = new Product { ProductId = 4, ProductName = "C# in Depth", SKU = "SKU-CS-002", StockQuantity = 19 };
        var inventory = new Inventory { InventoryId = 2, ProductId = 4, AvailableStock = 19, ReorderLevel = 10 };

        _repoMock.Setup(r => r.GetTrackedByProductIdAsync(4, It.IsAny<CancellationToken>()))
            .ReturnsAsync((inventory, product));
        _repoMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var service = CreateService();
        var result = await service.AdjustStockAsync(4, new AdjustStockRequest(-10));

        Assert.Equal(9, result.AvailableStock);
        Assert.Equal(9, product.StockQuantity);
        Assert.Equal("LowStock", result.StockStatus);
    }

    [Fact]
    public async Task AdjustStockAsync_ZeroDelta_ThrowsArgumentException()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.AdjustStockAsync(3, new AdjustStockRequest(0)));

        _repoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AdjustStockAsync_InsufficientStock_ThrowsInvalidOperationException()
    {
        var product = new Product { ProductId = 3, ProductName = "Wireless Mouse", SKU = "SKU-WM-001", StockQuantity = 5 };
        var inventory = new Inventory { InventoryId = 1, ProductId = 3, AvailableStock = 5, ReorderLevel = 10 };

        _repoMock.Setup(r => r.GetTrackedByProductIdAsync(3, It.IsAny<CancellationToken>()))
            .ReturnsAsync((inventory, product));

        var service = CreateService();

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.AdjustStockAsync(3, new AdjustStockRequest(-10)));

        Assert.Equal(5, inventory.AvailableStock);
        _repoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SetStockAsync_NegativeStock_ThrowsArgumentException()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.SetStockAsync(3, new SetStockRequest(-1)));

        _repoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SetStockAsync_ZeroStock_MarksItemOutOfStock()
    {
        var product = new Product { ProductId = 3, ProductName = "Wireless Mouse", SKU = "SKU-WM-001", StockQuantity = 10 };
        var inventory = new Inventory { InventoryId = 1, ProductId = 3, AvailableStock = 10, ReorderLevel = 10 };

        _repoMock.Setup(r => r.GetTrackedByProductIdAsync(3, It.IsAny<CancellationToken>()))
            .ReturnsAsync((inventory, product));
        _repoMock.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var service = CreateService();
        var result = await service.SetStockAsync(3, new SetStockRequest(0));

        Assert.Equal(0, result.AvailableStock);
        Assert.Equal(0, product.StockQuantity);
        Assert.Equal("OutOfStock", result.StockStatus);
    }
}