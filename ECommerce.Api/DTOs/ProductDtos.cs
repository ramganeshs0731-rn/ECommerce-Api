using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs;

public record ProductDto(
    int ProductId,
    string ProductName,
    string? Description,
    string SKU,
    decimal Price,
    int StockQuantity,
    DateTime CreatedAt,
    int CategoryId,
    string CategoryName,
    bool IsActive
);

public record CreateProductDto(
    [Required, StringLength(150, MinimumLength = 2)] string ProductName,
    [StringLength(500)] string? Description,
    [Required, StringLength(50, MinimumLength = 2)] string SKU,
    [Range(0, double.MaxValue)] decimal Price,
    [Range(0, int.MaxValue)] int StockQuantity,
    [Range(1, int.MaxValue)] int CategoryId,
    bool IsActive = true
);

public record UpdateProductDto(
    [Required, StringLength(150, MinimumLength = 2)] string ProductName,
    [StringLength(500)] string? Description,
    [Required, StringLength(50, MinimumLength = 2)] string SKU,
    [Range(0, double.MaxValue)] decimal Price,
    [Range(0, int.MaxValue)] int StockQuantity,
    [Range(1, int.MaxValue)] int CategoryId,
    bool IsActive
);