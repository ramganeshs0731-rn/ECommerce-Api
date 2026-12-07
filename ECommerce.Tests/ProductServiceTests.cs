using Moq;
using Xunit;
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories;
using ECommerce.Api.Services;

namespace ECommerce.Tests;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _mockProductRepo;
    private readonly Mock<ICategoryRepository> _mockCategoryRepo;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _mockProductRepo = new Mock<IProductRepository>();
        _mockCategoryRepo = new Mock<ICategoryRepository>();
        _service = new ProductService(_mockProductRepo.Object, _mockCategoryRepo.Object);
    }

    [Fact]
    public async Task CreateAsync_ValidProduct_ReturnsCreatedProductWithCategory()
    {
        var createdAt = DateTime.UtcNow;
        var dto = new CreateProductDto("Laptop", "14-inch", "SKU-LAP-01", 55000m, 10, 1, true);

        _mockCategoryRepo.Setup(r => r.ExistsByIdAsync(1)).ReturnsAsync(true);
        _mockProductRepo.Setup(r => r.ExistsBySkuAsync("SKU-LAP-01", null)).ReturnsAsync(false);
        _mockProductRepo.Setup(r => r.AddAsync(It.IsAny<Product>()))
            .ReturnsAsync((Product p) => { p.ProductId = 5; return p; });
        _mockProductRepo.Setup(r => r.GetByIdWithCategoryAsync(5))
            .ReturnsAsync(new Product
            {
                ProductId = 5,
                ProductName = "Laptop",
                Description = "14-inch",
                SKU = "SKU-LAP-01",
                Price = 55000m,
                StockQuantity = 10,
                CreatedAt = createdAt,
                CategoryId = 1,
                IsActive = true,
                Category = new Category { CategoryId = 1, CategoryName = "Electronics" }
            });

        var result = await _service.CreateAsync(dto);

        Assert.Equal(5, result.ProductId);
        Assert.Equal("Electronics", result.CategoryName);
        Assert.Equal("SKU-LAP-01", result.SKU);
    }

    [Fact]
    public async Task CreateAsync_NegativePrice_ThrowsArgumentException()
    {
        var dto = new CreateProductDto("Mouse", "Desc", "SKU-BAD-1", -1m, 5, 1, true);

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(dto));
        _mockProductRepo.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_MissingCategory_ThrowsKeyNotFoundException()
    {
        var dto = new CreateProductDto("Mouse", "Desc", "SKU-MS-1", 500m, 5, 99, true);
        _mockCategoryRepo.Setup(r => r.ExistsByIdAsync(99)).ReturnsAsync(false);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.CreateAsync(dto));
        _mockProductRepo.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_InvalidProductName_ThrowsArgumentException()
    {
        var dto = new CreateProductDto("", "Desc", "SKU-MS-2", 500m, 5, 1, true);

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(dto));
        _mockProductRepo.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Never);
    }
}