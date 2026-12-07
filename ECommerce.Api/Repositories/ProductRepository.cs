using Microsoft.EntityFrameworkCore;
using ECommerce.Api.Data;
using ECommerce.Api.Entities;

namespace ECommerce.Api.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetAllWithCategoryAsync() =>
        await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .OrderBy(p => p.ProductName)
            .ToListAsync();

    public async Task<Product?> GetByIdWithCategoryAsync(int id) =>
        await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductId == id);

    public async Task<Product?> GetByIdAsync(int id) =>
        await _context.Products.FirstOrDefaultAsync(p => p.ProductId == id);

    public async Task<bool> ExistsBySkuAsync(string sku, int? excludeId = null) =>
        await _context.Products.AnyAsync(p =>
            p.SKU.ToLower() == sku.ToLower() &&
            (!excludeId.HasValue || p.ProductId != excludeId.Value));

    public async Task<Product> AddAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Product product)
    {
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
    }
}