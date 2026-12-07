
using ECommerce.Api.DTOs.Categories;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Implementations;
using Moq;
using Xunit;

namespace ECommerce.Tests;

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> repository = new();

    [Fact]
    public async Task GetById_ReturnsCategory_WhenFound()
    {
        repository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics"
            });

        var service = new CategoryService(repository.Object);

        var result = await service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Electronics", result.CategoryName);
    }

    [Fact]
    public async Task GetById_ReturnsNull_WhenNotFound()
    {
        repository.Setup(r => r.GetByIdAsync(100))
            .ReturnsAsync((Category?)null);

        var service = new CategoryService(repository.Object);

        var result = await service.GetByIdAsync(100);

        Assert.Null(result);
    }

    [Fact]
    public async Task Create_Throws_WhenDuplicateName()
    {
        repository.Setup(r =>
            r.ExistsByNameAsync("Electronics"))
            .ReturnsAsync(true);

        var service = new CategoryService(repository.Object);

        var dto = new CategoryCreateDto
        {
            CategoryName = "Electronics"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateAsync(dto));
    }

    [Fact]
    public async Task Delete_Throws_WhenCategoryHasProducts()
    {
        repository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics"
            });

        repository.Setup(r => r.HasProductsAsync(1))
            .ReturnsAsync(true);

        var service = new CategoryService(repository.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.DeleteAsync(1));
    }
}
