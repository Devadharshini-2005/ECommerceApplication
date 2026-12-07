
using ECommerce.Api.DTOs.Categories;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Interfaces;

namespace ECommerce.Api.Services.Implementations;

public class CategoryService(ICategoryRepository repository)
    : ICategoryService
{
    private static CategoryResponseDto Map(Category c) => new()
    {
        CategoryId = c.CategoryId,
        CategoryName = c.CategoryName,
        Description = c.Description
    };

    public async Task<List<CategoryResponseDto>> GetAllAsync()
    {
        var categories = await repository.GetAllAsync();
        return categories.Select(Map).ToList();
    }

    public async Task<CategoryResponseDto?> GetByIdAsync(int id)
    {
        var category = await repository.GetByIdAsync(id);
        return category is null ? null : Map(category);
    }

    public async Task<CategoryResponseDto> CreateAsync(CategoryCreateDto dto)
    {
        var name = dto.CategoryName.Trim();

        if (await repository.ExistsByNameAsync(name))
            throw new InvalidOperationException("Category name already exists.");

        var category = new Category
        {
            CategoryName = name,
            Description = dto.Description?.Trim()
        };

        await repository.AddAsync(category);
        return Map(category);
    }

    public async Task<CategoryResponseDto?> UpdateAsync(
        int id, CategoryUpdateDto dto)
    {
        var category = await repository.GetByIdAsync(id);
        if (category is null) return null;

        var name = dto.CategoryName.Trim();

        if (await repository.ExistsByNameAsync(name, id))
            throw new InvalidOperationException("Category name already exists.");

        category.CategoryName = name;
        category.Description = dto.Description?.Trim();

        await repository.UpdateAsync(category);
        return Map(category);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await repository.GetByIdAsync(id);
        if (category is null) return false;

        if (await repository.HasProductsAsync(id))
            throw new InvalidOperationException(
                "Cannot delete a category containing products.");

        await repository.DeleteAsync(category);
        return true;
    }
}
