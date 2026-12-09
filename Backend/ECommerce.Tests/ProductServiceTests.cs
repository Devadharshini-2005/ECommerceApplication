
using ECommerce.Api.DTOs.Products;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Implementations;
using Moq;
using Xunit;

namespace ECommerce.Tests;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> repository = new();

    [Fact]
    public async Task GetAll_ReturnsAllProductsWithCategoryDetails()
    {
        repository.Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<Product>
            {
                new()
                {
                    ProductId = 1,
                    ProductName = "Laptop",
                    Description = "Gaming laptop",
                    Price = 50000,
                    StockQuantity = 10,
                    IsActive = true,
                    CategoryId = 1,
                    Category = new Category
                    {
                        CategoryId = 1,
                        CategoryName = "Electronics"
                    }
                },
                new()
                {
                    ProductId = 2,
                    ProductName = "T-Shirt",
                    Price = 500,
                    StockQuantity = 20,
                    IsActive = true,
                    CategoryId = 2,
                    Category = new Category
                    {
                        CategoryId = 2,
                        CategoryName = "Clothing"
                    }
                }
            });

        var service = new ProductService(repository.Object);

        var result = await service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Laptop", result[0].ProductName);
        Assert.Equal("Electronics", result[0].CategoryName);
        Assert.Equal("T-Shirt", result[1].ProductName);
        Assert.Equal("Clothing", result[1].CategoryName);
    }

    [Fact]
    public async Task GetById_ReturnsProductWithCategory()
    {
        repository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Price = 50000,
                StockQuantity = 10,
                CategoryId = 1,
                Category = new Category
                {
                    CategoryId = 1,
                    CategoryName = "Electronics"
                }
            });

        var service = new ProductService(repository.Object);

        var result = await service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Laptop", result.ProductName);
        Assert.Equal("Electronics", result.CategoryName);
        Assert.Equal(50000, result.Price);
    }

    [Fact]
    public async Task GetById_ReturnsNull_WhenProductNotFound()
    {
        repository.Setup(r => r.GetByIdAsync(100))
            .ReturnsAsync((Product?)null);

        var service = new ProductService(repository.Object);

        var result = await service.GetByIdAsync(100);

        Assert.Null(result);
    }

    [Fact]
    public async Task Create_ReturnsProduct_WhenDetailsAreValid()
    {
        repository.Setup(r => r.CategoryExistsAsync(1))
            .ReturnsAsync(true);

        repository.Setup(r => r.AddAsync(It.IsAny<Product>()))
            .Callback<Product>(p => p.ProductId = 10)
            .Returns(Task.CompletedTask);

        repository.Setup(r => r.GetByIdAsync(10))
            .ReturnsAsync((int id) => new Product
            {
                ProductId = 10,
                ProductName = "Laptop",
                Description = "Gaming laptop",
                Price = 50000,
                StockQuantity = 10,
                IsActive = true,
                CategoryId = 1,
                Category = new Category
                {
                    CategoryId = 1,
                    CategoryName = "Electronics"
                }
            });

        var service = new ProductService(repository.Object);

        var dto = new ProductCreateDto
        {
            ProductName = "  Laptop  ",
            Description = "  Gaming laptop  ",
            Price = 50000,
            StockQuantity = 10,
            CategoryId = 1,
            IsActive = true
        };

        var result = await service.CreateAsync(dto);

        Assert.Equal(10, result.ProductId);
        Assert.Equal("Laptop", result.ProductName);
        Assert.Equal("Gaming laptop", result.Description);
        Assert.Equal(50000, result.Price);
        Assert.Equal("Electronics", result.CategoryName);

        repository.Verify(
            r => r.AddAsync(It.IsAny<Product>()),
            Times.Once);
    }

    [Fact]
    public async Task Create_Throws_WhenCategoryDoesNotExist()
    {
        repository.Setup(r => r.CategoryExistsAsync(100))
            .ReturnsAsync(false);

        var service = new ProductService(repository.Object);

        var dto = new ProductCreateDto
        {
            ProductName = "Laptop",
            Price = 50000,
            StockQuantity = 10,
            CategoryId = 100
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateAsync(dto));

        repository.Verify(
            r => r.AddAsync(It.IsAny<Product>()),
            Times.Never);
    }

    [Fact]
    public async Task Update_ReturnsNull_WhenProductNotFound()
    {
        repository.Setup(r => r.GetByIdAsync(100))
            .ReturnsAsync((Product?)null);

        var service = new ProductService(repository.Object);

        var dto = new ProductUpdateDto
        {
            ProductName = "Updated Laptop",
            Price = 60000,
            StockQuantity = 5,
            CategoryId = 1
        };

        var result = await service.UpdateAsync(100, dto);

        Assert.Null(result);

        repository.Verify(
            r => r.UpdateAsync(It.IsAny<Product>()),
            Times.Never);
    }

    [Fact]
    public async Task Update_Throws_WhenCategoryDoesNotExist()
    {
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            Price = 50000,
            StockQuantity = 10,
            CategoryId = 1
        };

        repository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        repository.Setup(r => r.CategoryExistsAsync(100))
            .ReturnsAsync(false);

        var service = new ProductService(repository.Object);

        var dto = new ProductUpdateDto
        {
            ProductName = "Updated Laptop",
            Price = 60000,
            StockQuantity = 5,
            CategoryId = 100
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UpdateAsync(1, dto));

        repository.Verify(
            r => r.UpdateAsync(It.IsAny<Product>()),
            Times.Never);
    }

    [Fact]
    public async Task Update_UpdatesProduct_WhenDetailsAreValid()
    {
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            Description = "Old description",
            Price = 50000,
            StockQuantity = 10,
            IsActive = true,
            CategoryId = 1
        };

        repository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        repository.Setup(r => r.CategoryExistsAsync(2))
            .ReturnsAsync(true);

        repository.Setup(r => r.UpdateAsync(product))
            .Returns(Task.CompletedTask);

        repository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(() => product);

        var service = new ProductService(repository.Object);

        var dto = new ProductUpdateDto
        {
            ProductName = "  Gaming Laptop  ",
            Description = "  Updated description  ",
            Price = 75000,
            StockQuantity = 5,
            IsActive = false,
            CategoryId = 2
        };

        // Simulate the category navigation returned by the repository.
        repository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(() =>
            {
                product.Category = new Category
                {
                    CategoryId = 2,
                    CategoryName = "Computers"
                };

                return product;
            });

        var result = await service.UpdateAsync(1, dto);

        Assert.NotNull(result);
        Assert.Equal("Gaming Laptop", result.ProductName);
        Assert.Equal("Updated description", result.Description);
        Assert.Equal(75000, result.Price);
        Assert.Equal(5, result.StockQuantity);
        Assert.False(result.IsActive);
        Assert.Equal(2, result.CategoryId);
        Assert.Equal("Computers", result.CategoryName);

        repository.Verify(
            r => r.UpdateAsync(product),
            Times.Once);
    }

    [Fact]
    public async Task Delete_ReturnsFalse_WhenProductNotFound()
    {
        repository.Setup(r => r.GetByIdAsync(100))
            .ReturnsAsync((Product?)null);

        var service = new ProductService(repository.Object);

        var result = await service.DeleteAsync(100);

        Assert.False(result);

        repository.Verify(
            r => r.DeleteAsync(It.IsAny<Product>()),
            Times.Never);
    }

    [Fact]
    public async Task Delete_ReturnsTrue_WhenProductIsDeleted()
    {
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop"
        };

        repository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        repository.Setup(r => r.DeleteAsync(product))
            .Returns(Task.CompletedTask);

        var service = new ProductService(repository.Object);

        var result = await service.DeleteAsync(1);

        Assert.True(result);

        repository.Verify(
            r => r.DeleteAsync(product),
            Times.Once);
    }

    [Fact]
    public async Task Search_ReturnsMappedProductsAndPreservesTotalCount()
    {
        var request = new ProductSearchRequestDto
        {
            SearchTerm = "phone",
            CategoryId = 2,
            MinPrice = 100,
            MaxPrice = 2000,
            SortBy = "price",
            SortOrder = "desc",
            PageNumber = 2,
            PageSize = 5
        };
        var product = new Product
        {
            ProductId = 7,
            ProductName = "Phone Pro",
            Description = "Premium phone",
            Price = 1500,
            StockQuantity = 12,
            IsActive = true,
            CategoryId = 2,
            Category = new Category { CategoryId = 2, CategoryName = "Electronics" }
        };
        repository.Setup(r => r.SearchAsync(It.Is<ProductSearchRequestDto>(r => ReferenceEquals(r, request))))
            .ReturnsAsync((new List<Product> { product }, 4));

        var service = new ProductService(repository.Object);

        var result = await service.SearchAsync(request);

        var mapped = Assert.Single(result.Products);
        Assert.Equal(4, result.TotalCount);
        Assert.Equal(product.ProductId, mapped.ProductId);
        Assert.Equal(product.ProductName, mapped.ProductName);
        Assert.Equal(product.Description, mapped.Description);
        Assert.Equal(product.Price, mapped.Price);
        Assert.Equal(product.StockQuantity, mapped.StockQuantity);
        Assert.Equal(product.IsActive, mapped.IsActive);
        Assert.Equal(product.CategoryId, mapped.CategoryId);
        Assert.Equal("Electronics", mapped.CategoryName);
        repository.Verify(r => r.SearchAsync(It.Is<ProductSearchRequestDto>(r => ReferenceEquals(r, request))), Times.Once);
    }

    [Fact]
    public async Task Search_ReturnsEmptyProducts_WhenRepositoryReturnsNoMatches()
    {
        var request = new ProductSearchRequestDto { SearchTerm = "missing" };
        repository.Setup(r => r.SearchAsync(request))
            .ReturnsAsync((new List<Product>(), 0));
        var service = new ProductService(repository.Object);

        var result = await service.SearchAsync(request);

        Assert.Empty(result.Products);
        Assert.Equal(0, result.TotalCount);
        repository.Verify(r => r.SearchAsync(request), Times.Once);
    }

    [Fact]
    public async Task Search_PreservesTotalCount_WhenCurrentPageIsEmpty()
    {
        var request = new ProductSearchRequestDto { PageNumber = 3, PageSize = 10 };
        repository.Setup(r => r.SearchAsync(request))
            .ReturnsAsync((new List<Product>(), 25));
        var service = new ProductService(repository.Object);

        var result = await service.SearchAsync(request);

        Assert.Empty(result.Products);
        Assert.Equal(25, result.TotalCount);
    }
}
