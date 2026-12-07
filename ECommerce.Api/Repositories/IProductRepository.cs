using ECommerce.Api.Entities;

namespace ECommerce.Api.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllWithCategoryAsync();
    Task<Product?> GetByIdWithCategoryAsync(int id);
    Task<Product?> GetByIdAsync(int id);
    Task<bool> ExistsBySkuAsync(string sku, int? excludeId = null);
    Task<Product> AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(Product product);
}