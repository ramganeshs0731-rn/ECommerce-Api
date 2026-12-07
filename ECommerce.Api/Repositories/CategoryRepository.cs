using Microsoft.EntityFrameworkCore;
using ECommerce.Api.Data;
using ECommerce.Api.Entities;

namespace ECommerce.Api.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _context;

    public CategoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Category>> GetAllAsync() =>
        await _context.Categories.AsNoTracking().OrderBy(c => c.CategoryName).ToListAsync();

    public async Task<Category?> GetByIdAsync(int id) =>
        await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == id);

    public async Task<bool> ExistsByNameAsync(string categoryName, int? excludeId = null) =>
        await _context.Categories.AnyAsync(c =>
            c.CategoryName.ToLower() == categoryName.ToLower() &&
            (!excludeId.HasValue || c.CategoryId != excludeId.Value));

    public async Task<bool> ExistsByIdAsync(int id) =>
        await _context.Categories.AnyAsync(c => c.CategoryId == id);

    public async Task<Category> AddAsync(Category category)
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        return category;
    }

    public async Task UpdateAsync(Category category)
    {
        _context.Categories.Update(category);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Category category)
    {
        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
    }
}