using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories;

namespace ECommerce.Api.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<IEnumerable<CategoryDto>> GetAllAsync()
    {
        var items = await _categoryRepository.GetAllAsync();
        return items.Select(MapToDto);
    }

    public async Task<CategoryDto?> GetByIdAsync(int id)
    {
        var item = await _categoryRepository.GetByIdAsync(id);
        return item is null ? null : MapToDto(item);
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
    {
        var name = dto.CategoryName.Trim();
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name is required.");

        if (await _categoryRepository.ExistsByNameAsync(name))
            throw new InvalidOperationException($"Category '{name}' already exists.");

        var entity = new Category
        {
            CategoryName = name,
            Description = dto.Description?.Trim(),
            IsActive = dto.IsActive
        };

        var created = await _categoryRepository.AddAsync(entity);
        return MapToDto(created);
    }

    public async Task<bool> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        var existing = await _categoryRepository.GetByIdAsync(id);
        if (existing is null)
            return false;

        var name = dto.CategoryName.Trim();
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name is required.");

        if (await _categoryRepository.ExistsByNameAsync(name, id))
            throw new InvalidOperationException($"Category '{name}' already exists.");

        existing.CategoryName = name;
        existing.Description = dto.Description?.Trim();
        existing.IsActive = dto.IsActive;

        await _categoryRepository.UpdateAsync(existing);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _categoryRepository.GetByIdAsync(id);
        if (existing is null)
            return false;

        await _categoryRepository.DeleteAsync(existing);
        return true;
    }

    private static CategoryDto MapToDto(Category c) =>
        new(c.CategoryId, c.CategoryName, c.Description, c.IsActive);
}