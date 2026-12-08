using ECommerce.Api.Controllers;
using ECommerce.Api.DTOs.Categories;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace ECommerce.Tests;

public class CategoriesControllerTests
{
    private readonly Mock<ICategoryService> service = new();

    [Fact]
    public async Task GetAll_ReturnsOkWithCategories()
    {
        var categories = new List<CategoryResponseDto> { new() { CategoryId = 1, CategoryName = "Electronics" } };
        service.Setup(s => s.GetAllAsync()).ReturnsAsync(categories);

        var result = await CreateController().GetAll();

        Assert.Same(categories, Assert.IsType<OkObjectResult>(result).Value);
        service.Verify(s => s.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenCategoryExists()
    {
        var category = new CategoryResponseDto { CategoryId = 3, CategoryName = "Books" };
        service.Setup(s => s.GetByIdAsync(3)).ReturnsAsync(category);

        var result = await CreateController().GetById(3);

        Assert.Same(category, Assert.IsType<OkObjectResult>(result).Value);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenCategoryDoesNotExist()
    {
        service.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((CategoryResponseDto?)null);

        var result = await CreateController().GetById(99);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtAction_WhenSuccessful()
    {
        var dto = new CategoryCreateDto { CategoryName = "Books", Description = "Reading" };
        var category = new CategoryResponseDto { CategoryId = 4, CategoryName = "Books" };
        service.Setup(s => s.CreateAsync(dto)).ReturnsAsync(category);

        var result = await CreateController().Create(dto);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(CategoriesController.GetById), created.ActionName);
        Assert.Equal(4, created.RouteValues!["id"]);
        Assert.Same(category, created.Value);
        service.Verify(s => s.CreateAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Create_ReturnsConflict_WhenServiceThrows()
    {
        var dto = new CategoryCreateDto { CategoryName = "Books" };
        service.Setup(s => s.CreateAsync(dto)).ThrowsAsync(new InvalidOperationException("Duplicate category"));

        var result = await CreateController().Create(dto);

        var conflict = Assert.IsType<ConflictObjectResult>(result);
        Assert.Equal("Duplicate category", conflict.Value!.GetType().GetProperty("message")!.GetValue(conflict.Value));
    }

    [Fact]
    public async Task Update_ReturnsOk_WhenCategoryExists()
    {
        var dto = new CategoryUpdateDto { CategoryName = "Updated" };
        var category = new CategoryResponseDto { CategoryId = 2, CategoryName = "Updated" };
        service.Setup(s => s.UpdateAsync(2, dto)).ReturnsAsync(category);

        var result = await CreateController().Update(2, dto);

        Assert.Same(category, Assert.IsType<OkObjectResult>(result).Value);
    }

    [Fact]
    public async Task Update_ReturnsNotFound_WhenCategoryDoesNotExist()
    {
        var dto = new CategoryUpdateDto { CategoryName = "Updated" };
        service.Setup(s => s.UpdateAsync(2, dto)).ReturnsAsync((CategoryResponseDto?)null);

        var result = await CreateController().Update(2, dto);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Update_ReturnsConflict_WhenServiceThrows()
    {
        var dto = new CategoryUpdateDto { CategoryName = "Updated" };
        service.Setup(s => s.UpdateAsync(2, dto)).ThrowsAsync(new InvalidOperationException("Duplicate category"));

        var result = await CreateController().Update(2, dto);

        Assert.IsType<ConflictObjectResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenCategoryWasDeleted()
    {
        service.Setup(s => s.DeleteAsync(5)).ReturnsAsync(true);

        var result = await CreateController().Delete(5);

        Assert.IsType<NoContentResult>(result);
        service.Verify(s => s.DeleteAsync(5), Times.Once);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenCategoryWasNotDeleted()
    {
        service.Setup(s => s.DeleteAsync(5)).ReturnsAsync(false);

        var result = await CreateController().Delete(5);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsConflict_WhenServiceThrows()
    {
        service.Setup(s => s.DeleteAsync(5)).ThrowsAsync(new InvalidOperationException("Cannot delete category"));

        var result = await CreateController().Delete(5);

        Assert.IsType<ConflictObjectResult>(result);
    }

    private CategoriesController CreateController() => new(service.Object);
}
