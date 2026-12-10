using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerce.Api.Entities;

public class Product
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string SKU { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int CategoryId { get; set; }
    public bool IsActive { get; set; } = true;

    [ForeignKey(nameof(CategoryId))]
    public Category? Category { get; set; }
}