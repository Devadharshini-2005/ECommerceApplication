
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
    public async Task GetAll_ReturnsAllCategories()
    {
        repository.Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<Category>
            {
                new()
                {
                    CategoryId = 1,
                    CategoryName = "Electronics",
                    Description = "Electronic items"
                },
                new()
                {
                    CategoryId = 2,
                    CategoryName = "Clothing",
                    Description = "Fashion items"
                }
            });

        var service = new CategoryService(repository.Object);

        var result = await service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Electronics", result[0].CategoryName);
        Assert.Equal("Clothing", result[1].CategoryName);
        Assert.Equal("Electronic items", result[0].Description);
    }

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
        Assert.Equal(1, result.CategoryId);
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
    public async Task Create_SavesCategory_WhenDetailsAreValid()
    {
        repository.Setup(r => r.ExistsByNameAsync("Electronics"))
            .ReturnsAsync(false);

        repository.Setup(r => r.AddAsync(It.IsAny<Category>()))
            .Callback<Category>(c => c.CategoryId = 5)
            .Returns(Task.CompletedTask);

        var service = new CategoryService(repository.Object);

        var dto = new CategoryCreateDto
        {
            CategoryName = "  Electronics  ",
            Description = "  Electronic items  "
        };

        var result = await service.CreateAsync(dto);

        Assert.Equal(5, result.CategoryId);
        Assert.Equal("Electronics", result.CategoryName);
        Assert.Equal("Electronic items", result.Description);

        repository.Verify(
            r => r.AddAsync(It.IsAny<Category>()),
            Times.Once);
    }

    [Fact]
    public async Task Create_Throws_WhenDuplicateName()
    {
        repository.Setup(r => r.ExistsByNameAsync("Electronics"))
            .ReturnsAsync(true);

        var service = new CategoryService(repository.Object);

        var dto = new CategoryCreateDto
        {
            CategoryName = "Electronics"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateAsync(dto));

        repository.Verify(
            r => r.AddAsync(It.IsAny<Category>()),
            Times.Never);
    }

    [Fact]
    public async Task Update_ReturnsNull_WhenCategoryDoesNotExist()
    {
        repository.Setup(r => r.GetByIdAsync(100))
            .ReturnsAsync((Category?)null);

        var service = new CategoryService(repository.Object);

        var dto = new CategoryUpdateDto
        {
            CategoryName = "Updated Category"
        };

        var result = await service.UpdateAsync(100, dto);

        Assert.Null(result);

        repository.Verify(
            r => r.UpdateAsync(It.IsAny<Category>()),
            Times.Never);
    }

    [Fact]
    public async Task Update_UpdatesCategory_WhenDetailsAreValid()
    {
        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics",
            Description = "Old description"
        };

        repository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(category);

        repository.Setup(r => r.ExistsByNameAsync("Devices", 1))
            .ReturnsAsync(false);

        repository.Setup(r => r.UpdateAsync(category))
            .Returns(Task.CompletedTask);

        var service = new CategoryService(repository.Object);

        var dto = new CategoryUpdateDto
        {
            CategoryName = "  Devices  ",
            Description = "  Updated description  "
        };

        var result = await service.UpdateAsync(1, dto);

        Assert.NotNull(result);
        Assert.Equal("Devices", result.CategoryName);
        Assert.Equal("Updated description", result.Description);

        repository.Verify(
            r => r.UpdateAsync(category),
            Times.Once);
    }

    [Fact]
    public async Task Update_Throws_WhenNameAlreadyExists()
    {
        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        };

        repository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(category);

        repository.Setup(r => r.ExistsByNameAsync("Clothing", 1))
            .ReturnsAsync(true);

        var service = new CategoryService(repository.Object);

        var dto = new CategoryUpdateDto
        {
            CategoryName = "Clothing"
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UpdateAsync(1, dto));

        repository.Verify(
            r => r.UpdateAsync(It.IsAny<Category>()),
            Times.Never);
    }

    [Fact]
    public async Task Delete_ReturnsFalse_WhenCategoryNotFound()
    {
        repository.Setup(r => r.GetByIdAsync(100))
            .ReturnsAsync((Category?)null);

        var service = new CategoryService(repository.Object);

        var result = await service.DeleteAsync(100);

        Assert.False(result);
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

        repository.Verify(
            r => r.DeleteAsync(It.IsAny<Category>()),
            Times.Never);
    }

    [Fact]
    public async Task Delete_ReturnsTrue_WhenCategoryIsDeleted()
    {
        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        };

        repository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(category);

        repository.Setup(r => r.HasProductsAsync(1))
            .ReturnsAsync(false);

        repository.Setup(r => r.DeleteAsync(category))
            .Returns(Task.CompletedTask);

        var service = new CategoryService(repository.Object);

        var result = await service.DeleteAsync(1);

        Assert.True(result);

        repository.Verify(
            r => r.DeleteAsync(category),
            Times.Once);
    }
}
