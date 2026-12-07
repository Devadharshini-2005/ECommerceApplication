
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
    }

    [Fact]
    public async Task Delete_ReturnsFalse_WhenProductNotFound()
    {
        repository.Setup(r => r.GetByIdAsync(100))
            .ReturnsAsync((Product?)null);

        var service = new ProductService(repository.Object);

        var result = await service.DeleteAsync(100);

        Assert.False(result);
    }
}
