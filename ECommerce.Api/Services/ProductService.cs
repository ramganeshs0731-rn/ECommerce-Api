using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories;

namespace ECommerce.Api.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<IEnumerable<ProductDto>> GetAllAsync()
    {
        var items = await _productRepository.GetAllWithCategoryAsync();
        return items.Select(MapToDto);
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var item = await _productRepository.GetByIdWithCategoryAsync(id);
        return item is null ? null : MapToDto(item);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        ValidateProduct(dto.ProductName, dto.SKU, dto.Price, dto.StockQuantity);

        if (!await _categoryRepository.ExistsByIdAsync(dto.CategoryId))
            throw new KeyNotFoundException($"Category with ID {dto.CategoryId} does not exist.");

        var sku = dto.SKU.Trim();
        if (await _productRepository.ExistsBySkuAsync(sku))
            throw new InvalidOperationException($"Product with SKU '{sku}' already exists.");

        var entity = new Product
        {
            ProductName = dto.ProductName.Trim(),
            Description = dto.Description?.Trim(),
            SKU = sku,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            CategoryId = dto.CategoryId,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _productRepository.AddAsync(entity);
        var loaded = await _productRepository.GetByIdWithCategoryAsync(created.ProductId) ?? created;
        return MapToDto(loaded);
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductDto dto)
    {
        var existing = await _productRepository.GetByIdAsync(id);
        if (existing is null)
            return false;

        ValidateProduct(dto.ProductName, dto.SKU, dto.Price, dto.StockQuantity);

        if (!await _categoryRepository.ExistsByIdAsync(dto.CategoryId))
            throw new KeyNotFoundException($"Category with ID {dto.CategoryId} does not exist.");

        var sku = dto.SKU.Trim();
        if (await _productRepository.ExistsBySkuAsync(sku, id))
            throw new InvalidOperationException($"Product with SKU '{sku}' already exists.");

        existing.ProductName = dto.ProductName.Trim();
        existing.Description = dto.Description?.Trim();
        existing.SKU = sku;
        existing.Price = dto.Price;
        existing.StockQuantity = dto.StockQuantity;
        existing.CategoryId = dto.CategoryId;
        existing.IsActive = dto.IsActive;

        await _productRepository.UpdateAsync(existing);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _productRepository.GetByIdAsync(id);
        if (existing is null)
            return false;

        await _productRepository.DeleteAsync(existing);
        return true;
    }

    private static void ValidateProduct(string name, string sku, decimal price, int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.");

        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("Product SKU is required.");

        if (price < 0)
            throw new ArgumentException("Product price cannot be negative.");

        if (stockQuantity < 0)
            throw new ArgumentException("Stock quantity cannot be negative.");
    }

    private static ProductDto MapToDto(Product p) =>
        new(
            p.ProductId,
            p.ProductName,
            p.Description,
            p.SKU,
            p.Price,
            p.StockQuantity,
            p.CreatedAt,
            p.CategoryId,
            p.Category?.CategoryName ?? string.Empty,
            p.IsActive
        );
}