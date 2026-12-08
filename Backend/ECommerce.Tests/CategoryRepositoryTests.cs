
using ECommerce.Api.Data;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Implementations;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ECommerce.Tests;

public class CategoryRepositoryTests
{
    private static ECommerceDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ECommerceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ECommerceDbContext(options);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllCategories()
    {
        using var context = CreateDbContext();

        context.Categories.AddRange(
            new Category { CategoryName = "Electronics" },
            new Category { CategoryName = "Clothing" }
        );

        await context.SaveChangesAsync();

        var repository = new CategoryRepository(context);

        var result = await repository.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Contains(result, c => c.CategoryName == "Electronics");
        Assert.Contains(result, c => c.CategoryName == "Clothing");
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsCategory_WhenCategoryExists()
    {
        using var context = CreateDbContext();

        var category = new Category
        {
            CategoryName = "Electronics"
        };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var repository = new CategoryRepository(context);

        var result = await repository.GetByIdAsync(category.CategoryId);

        Assert.NotNull(result);
        Assert.Equal("Electronics", result.CategoryName);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenCategoryDoesNotExist()
    {
        using var context = CreateDbContext();

        var repository = new CategoryRepository(context);

        var result = await repository.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task ExistsByNameAsync_ReturnsTrue_WhenNameExists()
    {
        using var context = CreateDbContext();

        context.Categories.Add(new Category
        {
            CategoryName = "Electronics"
        });

        await context.SaveChangesAsync();

        var repository = new CategoryRepository(context);

        var result = await repository.ExistsByNameAsync("Electronics");

        Assert.True(result);
    }

    [Fact]
    public async Task ExistsByNameAsync_ReturnsFalse_WhenNameDoesNotExist()
    {
        using var context = CreateDbContext();

        var repository = new CategoryRepository(context);

        var result = await repository.ExistsByNameAsync("Furniture");

        Assert.False(result);
    }

    [Fact]
    public async Task ExistsByNameAsync_ExcludesSpecifiedCategory()
    {
        using var context = CreateDbContext();

        var category = new Category
        {
            CategoryName = "Electronics"
        };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var repository = new CategoryRepository(context);

        var result = await repository.ExistsByNameAsync(
            "Electronics",
            category.CategoryId
        );

        Assert.False(result);
    }

    [Fact]
    public async Task HasProductsAsync_ReturnsTrue_WhenCategoryHasProducts()
    {
        using var context = CreateDbContext();

        var category = new Category
        {
            CategoryName = "Electronics"
        };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        context.Products.Add(new Product
        {
            ProductName = "Laptop",
            Description = "Test laptop",
            Price = 50000,
            StockQuantity = 10,
            CategoryId = category.CategoryId
        });

        await context.SaveChangesAsync();

        var repository = new CategoryRepository(context);

        var result = await repository.HasProductsAsync(category.CategoryId);

        Assert.True(result);
    }

    [Fact]
    public async Task HasProductsAsync_ReturnsFalse_WhenCategoryHasNoProducts()
    {
        using var context = CreateDbContext();

        var category = new Category
        {
            CategoryName = "Electronics"
        };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var repository = new CategoryRepository(context);

        var result = await repository.HasProductsAsync(category.CategoryId);

        Assert.False(result);
    }

    [Fact]
    public async Task AddAsync_SavesCategory()
    {
        using var context = CreateDbContext();

        var repository = new CategoryRepository(context);

        var category = new Category
        {
            CategoryName = "Furniture",
            Description = "Home furniture"
        };

        await repository.AddAsync(category);

        var savedCategory = await context.Categories
            .FirstOrDefaultAsync(c => c.CategoryName == "Furniture");

        Assert.NotNull(savedCategory);
        Assert.Equal("Home furniture", savedCategory.Description);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesCategory()
    {
        using var context = CreateDbContext();

        var category = new Category
        {
            CategoryName = "Electronics"
        };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var repository = new CategoryRepository(context);

        category.CategoryName = "Electronic Devices";

        await repository.UpdateAsync(category);

        var updatedCategory = await context.Categories
            .FindAsync(category.CategoryId);

        Assert.NotNull(updatedCategory);
        Assert.Equal("Electronic Devices", updatedCategory.CategoryName);
    }

    [Fact]
    public async Task DeleteAsync_RemovesCategory()
    {
        using var context = CreateDbContext();

        var category = new Category
        {
            CategoryName = "Electronics"
        };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var repository = new CategoryRepository(context);

        await repository.DeleteAsync(category);

        var deletedCategory = await context.Categories
            .FindAsync(category.CategoryId);

        Assert.Null(deletedCategory);
    }
}
