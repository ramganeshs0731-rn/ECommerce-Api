using ECommerce.Api.Entities;
using ECommerce.Api.Repositories;

namespace ECommerce.Api.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Category>> GetCategoriesAsync() => await _repository.GetAllAsync();

    public async Task<Category?> GetCategoryByIdAsync(int id) => await _repository.GetByIdAsync(id);

    public async Task CreateCategoryAsync(Category category)
    {
        if (string.IsNullOrWhiteSpace(category.Name))
            throw new ArgumentException("Category name cannot be empty.");

        await _repository.AddAsync(category);
    }
}