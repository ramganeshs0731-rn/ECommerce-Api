using Moq;
using Xunit;
using ECommerce.Api.DTOs;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories;
using ECommerce.Api.Services;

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
    public async Task CreateAsync_ValidCategory_CreatesAndReturnsCategory()
    {
        var dto = new CreateCategoryDto("Electronics", "Devices", true);
        _mockRepo.Setup(r => r.ExistsByNameAsync("Electronics", null)).ReturnsAsync(false);
        _mockRepo.Setup(r => r.AddAsync(It.IsAny<Category>()))
            .ReturnsAsync((Category c) => { c.CategoryId = 1; return c; });

        var result = await _service.CreateAsync(dto);

        Assert.Equal(1, result.CategoryId);
        Assert.Equal("Electronics", result.CategoryName);
        _mockRepo.Verify(r => r.AddAsync(It.IsAny<Category>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_DuplicateName_ThrowsInvalidOperationException()
    {
        var dto = new CreateCategoryDto("Electronics", "Duplicate", true);
        _mockRepo.Setup(r => r.ExistsByNameAsync("Electronics", null)).ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync(dto));
        _mockRepo.Verify(r => r.AddAsync(It.IsAny<Category>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_EmptyName_ThrowsArgumentException()
    {
        var dto = new CreateCategoryDto(" ", "Desc", true);

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(dto));
        _mockRepo.Verify(r => r.AddAsync(It.IsAny<Category>()), Times.Never);
    }
}