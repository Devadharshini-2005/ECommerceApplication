
using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Products;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Implementations;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ECommerce.Tests;

public class ProductRepositoryTests
{
    private static ECommerceDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ECommerceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ECommerceDbContext(options);
    }

    private static async Task<Category> AddCategoryAsync(
        ECommerceDbContext context)
    {
        var category = new Category
        {
            CategoryName = "Electronics",
            Description = "Electronic products"
        };

        context.Categories.Add(category);
        await context.SaveChangesAsync();

        return category;
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllProducts()
    {
        using var context = CreateDbContext();

        var category = await AddCategoryAsync(context);

        context.Products.AddRange(
            new Product
            {
                ProductName = "Laptop",
                Description = "Test laptop",
                Price = 50000,
                StockQuantity = 10,
                CategoryId = category.CategoryId
            },
            new Product
            {
                ProductName = "Mobile",
                Description = "Test mobile",
                Price = 20000,
                StockQuantity = 15,
                CategoryId = category.CategoryId
            }
        );

        await context.SaveChangesAsync();

        var repository = new ProductRepository(context);

        var result = await repository.GetAllAsync();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsProductsInAlphabeticalOrder()
    {
        using var context = CreateDbContext();

        var category = await AddCategoryAsync(context);

        context.Products.AddRange(
            new Product
            {
                ProductName = "Laptop",
                Price = 50000,
                StockQuantity = 10,
                CategoryId = category.CategoryId
            },
            new Product
            {
                ProductName = "Camera",
                Price = 30000,
                StockQuantity = 5,
                CategoryId = category.CategoryId
            },
            new Product
            {
                ProductName = "Mobile",
                Price = 20000,
                StockQuantity = 15,
                CategoryId = category.CategoryId
            }
        );

        await context.SaveChangesAsync();

        var repository = new ProductRepository(context);

        var result = await repository.GetAllAsync();

        Assert.Equal(
            new[] { "Camera", "Laptop", "Mobile" },
            result.Select(p => p.ProductName).ToArray()
        );
    }

    [Fact]
    public async Task GetAllAsync_IncludesCategoryDetails()
    {
        using var context = CreateDbContext();

        var category = await AddCategoryAsync(context);

        context.Products.Add(new Product
        {
            ProductName = "Laptop",
            Price = 50000,
            StockQuantity = 10,
            CategoryId = category.CategoryId
        });

        await context.SaveChangesAsync();

        var repository = new ProductRepository(context);

        var result = await repository.GetAllAsync();

        var product = Assert.Single(result);

        Assert.NotNull(product.Category);
        Assert.Equal("Electronics", product.Category.CategoryName);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsProduct_WhenProductExists()
    {
        using var context = CreateDbContext();

        var category = await AddCategoryAsync(context);

        var product = new Product
        {
            ProductName = "Laptop",
            Price = 50000,
            StockQuantity = 10,
            CategoryId = category.CategoryId
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        var repository = new ProductRepository(context);

        var result = await repository.GetByIdAsync(product.ProductId);

        Assert.NotNull(result);
        Assert.Equal("Laptop", result.ProductName);
        Assert.Equal(50000, result.Price);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenProductDoesNotExist()
    {
        using var context = CreateDbContext();

        var repository = new ProductRepository(context);

        var result = await repository.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_IncludesCategoryDetails()
    {
        using var context = CreateDbContext();

        var category = await AddCategoryAsync(context);

        var product = new Product
        {
            ProductName = "Laptop",
            Price = 50000,
            StockQuantity = 10,
            CategoryId = category.CategoryId
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        var repository = new ProductRepository(context);

        var result = await repository.GetByIdAsync(product.ProductId);

        Assert.NotNull(result);
        Assert.NotNull(result.Category);
        Assert.Equal("Electronics", result.Category.CategoryName);
    }

    [Fact]
    public async Task CategoryExistsAsync_ReturnsTrue_WhenCategoryExists()
    {
        using var context = CreateDbContext();

        var category = await AddCategoryAsync(context);

        var repository = new ProductRepository(context);

        var result = await repository.CategoryExistsAsync(
            category.CategoryId
        );

        Assert.True(result);
    }

    [Fact]
    public async Task CategoryExistsAsync_ReturnsFalse_WhenCategoryDoesNotExist()
    {
        using var context = CreateDbContext();

        var repository = new ProductRepository(context);

        var result = await repository.CategoryExistsAsync(999);

        Assert.False(result);
    }

    [Fact]
    public async Task AddAsync_SavesProduct()
    {
        using var context = CreateDbContext();

        var category = await AddCategoryAsync(context);

        var repository = new ProductRepository(context);

        var product = new Product
        {
            ProductName = "Keyboard",
            Description = "Wireless keyboard",
            Price = 1500,
            StockQuantity = 20,
            CategoryId = category.CategoryId
        };

        await repository.AddAsync(product);

        var savedProduct = await context.Products
            .FirstOrDefaultAsync(p => p.ProductName == "Keyboard");

        Assert.NotNull(savedProduct);
        Assert.Equal(1500, savedProduct.Price);
        Assert.Equal(20, savedProduct.StockQuantity);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesProduct()
    {
        using var context = CreateDbContext();

        var category = await AddCategoryAsync(context);

        var product = new Product
        {
            ProductName = "Keyboard",
            Price = 1500,
            StockQuantity = 20,
            CategoryId = category.CategoryId
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        var repository = new ProductRepository(context);

        product.ProductName = "Mechanical Keyboard";
        product.Price = 2500;

        await repository.UpdateAsync(product);

        var updatedProduct = await context.Products
            .FindAsync(product.ProductId);

        Assert.NotNull(updatedProduct);
        Assert.Equal("Mechanical Keyboard", updatedProduct.ProductName);
        Assert.Equal(2500, updatedProduct.Price);
    }

    [Fact]
    public async Task DeleteAsync_RemovesProduct()
    {
        using var context = CreateDbContext();

        var category = await AddCategoryAsync(context);

        var product = new Product
        {
            ProductName = "Keyboard",
            Price = 1500,
            StockQuantity = 20,
            CategoryId = category.CategoryId
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        var repository = new ProductRepository(context);

        await repository.DeleteAsync(product);

        var deletedProduct = await context.Products
            .FindAsync(product.ProductId);

        Assert.Null(deletedProduct);
    }

    [Fact]
    public async Task SearchAsync_MatchesProductNameOrDescription_AndReturnsOnlyActiveProducts()
    {
        using var context = CreateDbContext();
        await SeedSearchProductsAsync(context);
        var repository = new ProductRepository(context);

        var nameResult = await repository.SearchAsync(new ProductSearchRequestDto
        {
            SearchTerm = "Phone"
        });
        var descriptionResult = await repository.SearchAsync(new ProductSearchRequestDto
        {
            SearchTerm = "Professional"
        });

        Assert.Equal(new[] { "Phone Pro", "Phone Stand" }, nameResult.Products.Select(p => p.ProductName));
        Assert.Equal(2, nameResult.TotalCount);
        Assert.Equal(new[] { "Camera" }, descriptionResult.Products.Select(p => p.ProductName));
        Assert.Equal(1, descriptionResult.TotalCount);
        Assert.DoesNotContain(nameResult.Products, p => p.ProductName == "Old Phone");
    }

    [Fact]
    public async Task SearchAsync_AppliesCategoryAndPriceFiltersTogether()
    {
        using var context = CreateDbContext();
        await SeedSearchProductsAsync(context);
        var repository = new ProductRepository(context);

        var result = await repository.SearchAsync(new ProductSearchRequestDto
        {
            CategoryId = 1,
            MinPrice = 500,
            MaxPrice = 1500
        });

        Assert.Equal(new[] { "Phone Pro", "Phone Stand" }, result.Products.Select(p => p.ProductName));
        Assert.Equal(2, result.TotalCount);
    }

    [Fact]
    public async Task SearchAsync_SortsByNameAscendingAndDescending()
    {
        using var context = CreateDbContext();
        await SeedSearchProductsAsync(context);
        var repository = new ProductRepository(context);

        var ascending = await repository.SearchAsync(new ProductSearchRequestDto { SortBy = "name" });
        var descending = await repository.SearchAsync(new ProductSearchRequestDto { SortBy = "name", SortOrder = "desc" });

        Assert.Equal(new[] { "Camera", "Phone Pro", "Phone Stand" }, ascending.Products.Select(p => p.ProductName));
        Assert.Equal(new[] { "Phone Stand", "Phone Pro", "Camera" }, descending.Products.Select(p => p.ProductName));
    }

    [Fact]
    public async Task SearchAsync_SortsByPriceAscendingAndDescending()
    {
        using var context = CreateDbContext();
        await SeedSearchProductsAsync(context);
        var repository = new ProductRepository(context);

        var ascending = await repository.SearchAsync(new ProductSearchRequestDto { SortBy = "price" });
        var descending = await repository.SearchAsync(new ProductSearchRequestDto { SortBy = "price", SortOrder = "desc" });

        Assert.Equal(new[] { "Phone Stand", "Camera", "Phone Pro" }, ascending.Products.Select(p => p.ProductName));
        Assert.Equal(new[] { "Phone Pro", "Camera", "Phone Stand" }, descending.Products.Select(p => p.ProductName));
    }

    [Fact]
    public async Task SearchAsync_PaginatesResults_ButCalculatesTotalCountBeforePagination()
    {
        using var context = CreateDbContext();
        await SeedSearchProductsAsync(context);
        var repository = new ProductRepository(context);

        var result = await repository.SearchAsync(new ProductSearchRequestDto
        {
            SortBy = "name",
            PageNumber = 2,
            PageSize = 2
        });

        Assert.Equal(new[] { "Phone Stand" }, result.Products.Select(p => p.ProductName));
        Assert.Equal(3, result.TotalCount);
    }

    [Fact]
    public async Task SearchAsync_ReturnsEmptyResult_WhenNoProductsMatch()
    {
        using var context = CreateDbContext();
        await SeedSearchProductsAsync(context);
        var repository = new ProductRepository(context);

        var result = await repository.SearchAsync(new ProductSearchRequestDto { SearchTerm = "nonexistent" });

        Assert.Empty(result.Products);
        Assert.Equal(0, result.TotalCount);
    }

    private static async Task SeedSearchProductsAsync(ECommerceDbContext context)
    {
        context.Categories.AddRange(
            new Category { CategoryId = 1, CategoryName = "Electronics" },
            new Category { CategoryId = 2, CategoryName = "Photography" });

        context.Products.AddRange(
            new Product { ProductName = "Phone Pro", Description = "Premium phone", Price = 1500, StockQuantity = 5, CategoryId = 1, IsActive = true },
            new Product { ProductName = "Phone Stand", Description = "Desk accessory", Price = 500, StockQuantity = 20, CategoryId = 1, IsActive = true },
            new Product { ProductName = "Camera", Description = "Professional camera", Price = 1000, StockQuantity = 8, CategoryId = 2, IsActive = true },
            new Product { ProductName = "Old Phone", Description = "Discontinued phone", Price = 250, StockQuantity = 0, CategoryId = 1, IsActive = false });

        await context.SaveChangesAsync();
    }
}
