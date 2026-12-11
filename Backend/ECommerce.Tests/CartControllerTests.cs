using System.Security.Claims;
using ECommerce.Api.Controllers;
using ECommerce.Api.DTOs.Cart;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace ECommerce.Tests;

public class CartControllerTests
{
    private readonly Mock<ICartService> service = new();

    [Fact]
    public async Task GetCart_ReturnsOkAndUsesAuthenticatedUserId()
    {
        var response = new CartResponseDto { CartId = 4, TotalItems = 2, TotalAmount = 20m };
        service.Setup(s => s.GetCartAsync(42)).ReturnsAsync(response);

        var result = await CreateController(42).GetCart();

        Assert.Same(response, Assert.IsType<OkObjectResult>(result).Value);
        service.Verify(s => s.GetCartAsync(42), Times.Once);
    }

    [Fact]
    public async Task AddToCart_ReturnsOk_WhenServiceSucceeds()
    {
        var request = new AddToCartRequestDto { ProductId = 3, Quantity = 2 };
        var response = new CartResponseDto { CartId = 4, TotalItems = 2 };
        service.Setup(s => s.AddToCartAsync(42, request)).ReturnsAsync(response);

        var result = await CreateController(42).AddToCart(request);

        Assert.Same(response, Assert.IsType<OkObjectResult>(result).Value);
        service.Verify(s => s.AddToCartAsync(42, request), Times.Once);
    }

    [Fact]
    public async Task AddToCart_ReturnsBadRequest_WhenServiceRejectsRequest()
    {
        var request = new AddToCartRequestDto { ProductId = 3, Quantity = 2 };
        service.Setup(s => s.AddToCartAsync(42, request)).ThrowsAsync(new InvalidOperationException("Product is unavailable."));

        var result = await CreateController(42).AddToCart(request);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Product is unavailable.", GetProperty(badRequest.Value!, "message"));
    }

    [Fact]
    public async Task UpdateCartItem_ReturnsNotFound_WhenItemDoesNotExist()
    {
        var request = new UpdateCartItemRequestDto { Quantity = 2 };
        service.Setup(s => s.UpdateCartItemAsync(42, 9, request)).ReturnsAsync((CartResponseDto?)null);

        var result = await CreateController(42).UpdateCartItem(9, request);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Cart item not found.", GetProperty(notFound.Value!, "message"));
    }

    [Fact]
    public async Task RemoveCartItem_ReturnsNoContent_WhenRemoved()
    {
        service.Setup(s => s.RemoveCartItemAsync(42, 9)).ReturnsAsync(true);

        var result = await CreateController(42).RemoveCartItem(9);

        Assert.IsType<NoContentResult>(result);
        service.Verify(s => s.RemoveCartItemAsync(42, 9), Times.Once);
    }

    [Fact]
    public async Task RemoveCartItem_ReturnsNotFound_WhenItemDoesNotExist()
    {
        service.Setup(s => s.RemoveCartItemAsync(42, 9)).ReturnsAsync(false);

        var result = await CreateController(42).RemoveCartItem(9);

        var notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Cart item not found.", GetProperty(notFound.Value!, "message"));
    }

    private CartController CreateController(int? userId)
    {
        var claims = userId.HasValue
            ? new[] { new Claim(ClaimTypes.NameIdentifier, userId.Value.ToString()) }
            : Array.Empty<Claim>();
        return new CartController(service.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Test"))
                }
            }
        };
    }

    private static object? GetProperty(object value, string name) => value.GetType().GetProperty(name)!.GetValue(value);
}
