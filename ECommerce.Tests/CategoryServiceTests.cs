using ECommerce.Api.Entities;
using ECommerce.Api.Repositories;
using ECommerce.Api.Services;
using Moq;
using System.Timers;
using Xunit;

namespace ECommerce.Tests;

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> _mockRepo;
    private readonly CategoryService _service;

    public CategoryServiceTests()
    {
        _mockRepo = new Mock<ICategoryRepository>();
        _service = new CategoryService(_mockRepo.Object);
    }

    [Fact]
    public async Task GetCategoriesAsync_ShouldReturnAllCategories()
    {
        var sampleCategories = new List<Category>
        {
            new Category { CategoryId = 1, Name = "Electronics" },
            new Category { CategoryId = 2, Name = "Books" }
        };

        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(sampleCategories);

        var result = await _service.GetCategoriesAsync();

        Assert.Equal(2, result.Count());
        _mockRepo.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateCategoryAsync_EmptyName_ShouldThrowArgumentException()
    {
        var invalidCategory = new Category { Name = "" };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateCategoryAsync(invalidCategory));
        _mockRepo.Verify(r => r.AddAsync(It.IsAny<Category>()), Times.Never);
    }
}