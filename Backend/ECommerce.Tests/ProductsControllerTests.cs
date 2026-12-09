using ECommerce.Api.Controllers;
using ECommerce.Api.DTOs.Products;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace ECommerce.Tests;

public class ProductsControllerTests
{
    private readonly Mock<IProductService> service = new();

    [Fact]
    public async Task GetAll_ReturnsOkWithProducts()
    {
        var products = new List<ProductResponseDto> { new() { ProductId = 1, ProductName = "Phone", CategoryId = 2 } };
        service.Setup(s => s.GetAllAsync()).ReturnsAsync(products);

        var result = await CreateController().GetAll();

        Assert.Same(products, Assert.IsType<OkObjectResult>(result).Value);
        service.Verify(s => s.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenProductExists()
    {
        var product = new ProductResponseDto { ProductId = 3, ProductName = "Laptop" };
        service.Setup(s => s.GetByIdAsync(3)).ReturnsAsync(product);

        var result = await CreateController().GetById(3);

        Assert.Same(product, Assert.IsType<OkObjectResult>(result).Value);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenProductDoesNotExist()
    {
        service.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((ProductResponseDto?)null);

        var result = await CreateController().GetById(99);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtAction_WhenSuccessful()
    {
        var dto = new ProductCreateDto { ProductName = "Phone", Price = 100, CategoryId = 2 };
        var product = new ProductResponseDto { ProductId = 4, ProductName = "Phone" };
        service.Setup(s => s.CreateAsync(dto)).ReturnsAsync(product);

        var result = await CreateController().Create(dto);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(ProductsController.GetById), created.ActionName);
        Assert.Equal(4, created.RouteValues!["id"]);
        Assert.Same(product, created.Value);
    }

    [Fact]
    public async Task Create_ReturnsBadRequest_WhenServiceThrows()
    {
        var dto = new ProductCreateDto { ProductName = "Phone", CategoryId = 2 };
        service.Setup(s => s.CreateAsync(dto)).ThrowsAsync(new InvalidOperationException("Invalid category"));

        var result = await CreateController().Create(dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Invalid category", badRequest.Value!.GetType().GetProperty("message")!.GetValue(badRequest.Value));
    }

    [Fact]
    public async Task Update_ReturnsOk_WhenProductExists()
    {
        var dto = new ProductUpdateDto { ProductName = "Updated", CategoryId = 2 };
        var product = new ProductResponseDto { ProductId = 2, ProductName = "Updated" };
        service.Setup(s => s.UpdateAsync(2, dto)).ReturnsAsync(product);

        var result = await CreateController().Update(2, dto);

        Assert.Same(product, Assert.IsType<OkObjectResult>(result).Value);
    }

    [Fact]
    public async Task Update_ReturnsNotFound_WhenProductDoesNotExist()
    {
        var dto = new ProductUpdateDto { ProductName = "Updated", CategoryId = 2 };
        service.Setup(s => s.UpdateAsync(2, dto)).ReturnsAsync((ProductResponseDto?)null);

        var result = await CreateController().Update(2, dto);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Update_ReturnsBadRequest_WhenServiceThrows()
    {
        var dto = new ProductUpdateDto { ProductName = "Updated", CategoryId = 2 };
        service.Setup(s => s.UpdateAsync(2, dto)).ThrowsAsync(new InvalidOperationException("Invalid category"));

        var result = await CreateController().Update(2, dto);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenProductWasDeleted()
    {
        service.Setup(s => s.DeleteAsync(5)).ReturnsAsync(true);

        var result = await CreateController().Delete(5);

        Assert.IsType<NoContentResult>(result);
        service.Verify(s => s.DeleteAsync(5), Times.Once);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenProductWasNotDeleted()
    {
        service.Setup(s => s.DeleteAsync(5)).ReturnsAsync(false);

        var result = await CreateController().Delete(5);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Search_ReturnsOkWithProductsAndPaginationMetadata()
    {
        var request = new ProductSearchRequestDto { SearchTerm = "phone", PageNumber = 2, PageSize = 5 };
        var products = new List<ProductResponseDto>
        {
            new() { ProductId = 3, ProductName = "Phone Pro", CategoryName = "Electronics" }
        };
        service.Setup(s => s.SearchAsync(request)).ReturnsAsync((products, 6));

        var result = await CreateController().Search(request);

        var ok = Assert.IsType<OkObjectResult>(result);
        var value = ok.Value!;
        Assert.Same(products, GetProperty(value, "products"));
        Assert.Equal(6, GetProperty(value, "totalCount"));
        Assert.Equal(2, GetProperty(value, "pageNumber"));
        Assert.Equal(5, GetProperty(value, "pageSize"));
        Assert.Equal(2, GetProperty(value, "totalPages"));
        service.Verify(s => s.SearchAsync(request), Times.Once);
    }

    [Fact]
    public async Task Search_ReturnsOkWithEmptyProducts_WhenNoMatchesExist()
    {
        var request = new ProductSearchRequestDto { SearchTerm = "missing" };
        var products = new List<ProductResponseDto>();
        service.Setup(s => s.SearchAsync(request)).ReturnsAsync((products, 0));

        var result = await CreateController().Search(request);

        var value = Assert.IsType<OkObjectResult>(result).Value!;
        Assert.Same(products, GetProperty(value, "products"));
        Assert.Equal(0, GetProperty(value, "totalCount"));
        Assert.Equal(0, GetProperty(value, "totalPages"));
    }

    [Fact]
    public async Task Search_CalculatesThreePages_ForFinalPartialPage()
    {
        var request = new ProductSearchRequestDto { PageNumber = 3, PageSize = 10 };
        service.Setup(s => s.SearchAsync(request))
            .ReturnsAsync((new List<ProductResponseDto>(), 21));

        var result = await CreateController().Search(request);

        var value = Assert.IsType<OkObjectResult>(result).Value!;
        Assert.Equal(21, GetProperty(value, "totalCount"));
        Assert.Equal(3, GetProperty(value, "totalPages"));
    }

    private ProductsController CreateController() => new(service.Object);

    private static object? GetProperty(object value, string name) =>
        value.GetType().GetProperty(name)!.GetValue(value);
}
