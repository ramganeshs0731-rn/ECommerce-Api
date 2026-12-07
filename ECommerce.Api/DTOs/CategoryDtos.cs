using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs;

public record CategoryDto(
    int CategoryId,
    string CategoryName,
    string? Description,
    bool IsActive
);

public record CreateCategoryDto(
    [Required, StringLength(100, MinimumLength = 2)] string CategoryName,
    [StringLength(250)] string? Description,
    bool IsActive = true
);

public record UpdateCategoryDto(
    [Required, StringLength(100, MinimumLength = 2)] string CategoryName,
    [StringLength(250)] string? Description,
    bool IsActive
);