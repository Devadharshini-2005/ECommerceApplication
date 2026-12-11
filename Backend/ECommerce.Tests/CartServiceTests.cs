using ECommerce.Api.DTOs.Cart;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Implementations;
using Moq;
using Xunit;

namespace ECommerce.Tests;

public class CartServiceTests
{
    private readonly Mock<ICartRepository> cartRepository = new();
    private readonly Mock<IProductRepository> productRepository = new();

    [Fact]
    public async Task GetCartAsync_ReturnsMappedCartWithTotals_WhenCartExists()
    {
        var product = CreateProduct(1, "Keyboard", 25m, 10);
        var cart = new Cart
        {
            CartId = 7,
            UserId = 42,
            CartItems = new List<CartItem>
            {
                new() { CartItemId = 3, CartId = 7, ProductId = 1, Quantity = 2, Product = product }
            }
        };
        cartRepository.Setup(r => r.GetByUserIdAsync(42)).ReturnsAsync(cart);
        var service = CreateService();

        var result = await service.GetCartAsync(42);

        var item = Assert.Single(result.Items);
        Assert.Equal(7, result.CartId);
        Assert.Equal(2, result.TotalItems);
        Assert.Equal(50m, result.TotalAmount);
        Assert.Equal("Keyboard", item.ProductName);
        Assert.Equal(25m, item.UnitPrice);
        Assert.Equal(50m, item.Subtotal);
    }

    [Fact]
    public async Task GetCartAsync_ReturnsEmptyCart_WhenCartDoesNotExist()
    {
        cartRepository.Setup(r => r.GetByUserIdAsync(42)).ReturnsAsync((Cart?)null);
        var service = CreateService();

        var result = await service.GetCartAsync(42);

        Assert.Equal(0, result.CartId);
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalItems);
        Assert.Equal(0m, result.TotalAmount);
    }

    [Fact]
    public async Task AddToCartAsync_CreatesCartAndAddsItem_WhenCartDoesNotExist()
    {
        var product = CreateProduct(1, "Keyboard", 25m, 10);
        var cart = new Cart { CartId = 9, UserId = 42 };
        cartRepository.SetupSequence(r => r.GetByUserIdAsync(42))
            .ReturnsAsync((Cart?)null)
            .ReturnsAsync(cart);
        cartRepository.Setup(r => r.CreateAsync(It.Is<Cart>(c => c.UserId == 42)))
            .ReturnsAsync(cart);
        cartRepository.Setup(r => r.GetCartItemAsync(9, 1)).ReturnsAsync((CartItem?)null);
        cartRepository.Setup(r => r.AddItemAsync(It.IsAny<CartItem>()))
            .Callback<CartItem>(item =>
            {
                item.Product = product;
                cart.CartItems.Add(item);
            })
            .Returns(Task.CompletedTask);
        productRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);
        var service = CreateService();

        var result = await service.AddToCartAsync(42, new AddToCartRequestDto { ProductId = 1, Quantity = 2 });

        var item = Assert.Single(result.Items);
        Assert.Equal(2, item.Quantity);
        Assert.Equal(50m, result.TotalAmount);
        cartRepository.Verify(r => r.CreateAsync(It.Is<Cart>(c => c.UserId == 42)), Times.Once);
        cartRepository.Verify(r => r.AddItemAsync(It.Is<CartItem>(i => i.ProductId == 1 && i.Quantity == 2)), Times.Once);
        cartRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task AddToCartAsync_IncreasesExistingItemQuantity()
    {
        var product = CreateProduct(1, "Keyboard", 25m, 10);
        var cart = new Cart
        {
            CartId = 9,
            UserId = 42,
            CartItems = new List<CartItem>
            {
                new() { CartItemId = 3, CartId = 9, ProductId = 1, Quantity = 2, Product = product }
            }
        };
        var existingItem = cart.CartItems.Single();
        cartRepository.SetupSequence(r => r.GetByUserIdAsync(42)).ReturnsAsync(cart).ReturnsAsync(cart);
        cartRepository.Setup(r => r.GetCartItemAsync(9, 1)).ReturnsAsync(existingItem);
        productRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);
        var service = CreateService();

        var result = await service.AddToCartAsync(42, new AddToCartRequestDto { ProductId = 1, Quantity = 3 });

        Assert.Equal(5, existingItem.Quantity);
        Assert.Equal(5, result.TotalItems);
        cartRepository.Verify(r => r.AddItemAsync(It.IsAny<CartItem>()), Times.Never);
        cartRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Theory]
    [InlineData(true)]
    public async Task AddToCartAsync_Throws_WhenProductIsInactive(bool isInactive)
    {
        productRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(CreateProduct(1, "Keyboard", 25m, 10, !isInactive));
        var service = CreateService();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.AddToCartAsync(
            42, new AddToCartRequestDto { ProductId = 1, Quantity = 1 }));

        Assert.Equal("Product is unavailable.", exception.Message);
        cartRepository.Verify(r => r.GetByUserIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task AddToCartAsync_Throws_WhenProductDoesNotExist()
    {
        productRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((Product?)null);
        var service = CreateService();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.AddToCartAsync(
            42, new AddToCartRequestDto { ProductId = 1, Quantity = 1 }));

        Assert.Equal("Product is unavailable.", exception.Message);
    }

    [Fact]
    public async Task AddToCartAsync_Throws_WhenRequestedQuantityExceedsStock()
    {
        var product = CreateProduct(1, "Keyboard", 25m, 2);
        var cart = new Cart { CartId = 9, UserId = 42 };
        productRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);
        cartRepository.Setup(r => r.GetByUserIdAsync(42)).ReturnsAsync(cart);
        cartRepository.Setup(r => r.GetCartItemAsync(9, 1)).ReturnsAsync((CartItem?)null);
        var service = CreateService();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.AddToCartAsync(
            42, new AddToCartRequestDto { ProductId = 1, Quantity = 3 }));

        Assert.Equal("Requested quantity exceeds available stock.", exception.Message);
        cartRepository.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateCartItemAsync_ReturnsNull_WhenCartItemDoesNotExist()
    {
        var cart = new Cart { CartId = 9, UserId = 42 };
        cartRepository.Setup(r => r.GetByUserIdAsync(42)).ReturnsAsync(cart);
        cartRepository.Setup(r => r.GetCartItemByIdAsync(9, 3)).ReturnsAsync((CartItem?)null);
        var service = CreateService();

        var result = await service.UpdateCartItemAsync(42, 3, new UpdateCartItemRequestDto { Quantity = 2 });

        Assert.Null(result);
        productRepository.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task UpdateCartItemAsync_UpdatesQuantityAndTotals_WhenRequestIsValid()
    {
        var product = CreateProduct(1, "Keyboard", 25m, 10);
        var cart = new Cart
        {
            CartId = 9,
            UserId = 42,
            CartItems = new List<CartItem>
            {
                new() { CartItemId = 3, CartId = 9, ProductId = 1, Quantity = 1, Product = product }
            }
        };
        var item = cart.CartItems.Single();
        cartRepository.SetupSequence(r => r.GetByUserIdAsync(42)).ReturnsAsync(cart).ReturnsAsync(cart);
        cartRepository.Setup(r => r.GetCartItemByIdAsync(9, 3)).ReturnsAsync(item);
        productRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);
        var service = CreateService();

        var result = await service.UpdateCartItemAsync(42, 3, new UpdateCartItemRequestDto { Quantity = 4 });

        Assert.Equal(4, item.Quantity);
        Assert.Equal(4, result!.TotalItems);
        Assert.Equal(100m, result.TotalAmount);
        cartRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateCartItemAsync_Throws_WhenQuantityExceedsStock()
    {
        var product = CreateProduct(1, "Keyboard", 25m, 2);
        var cart = new Cart
        {
            CartId = 9,
            UserId = 42,
            CartItems = new List<CartItem> { new() { CartItemId = 3, CartId = 9, ProductId = 1, Quantity = 1 } }
        };
        cartRepository.Setup(r => r.GetByUserIdAsync(42)).ReturnsAsync(cart);
        cartRepository.Setup(r => r.GetCartItemByIdAsync(9, 3)).ReturnsAsync(cart.CartItems.Single());
        productRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);
        var service = CreateService();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdateCartItemAsync(
            42, 3, new UpdateCartItemRequestDto { Quantity = 3 }));

        Assert.Equal("Requested quantity exceeds available stock.", exception.Message);
        cartRepository.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task RemoveCartItemAsync_ReturnsFalse_WhenCartDoesNotExist()
    {
        cartRepository.Setup(r => r.GetByUserIdAsync(42)).ReturnsAsync((Cart?)null);
        var service = CreateService();

        var result = await service.RemoveCartItemAsync(42, 3);

        Assert.False(result);
    }

    [Fact]
    public async Task RemoveCartItemAsync_RemovesItemAndSaves_WhenItemExists()
    {
        var cart = new Cart { CartId = 9, UserId = 42 };
        var item = new CartItem { CartItemId = 3, CartId = 9, ProductId = 1, Quantity = 2 };
        cartRepository.Setup(r => r.GetByUserIdAsync(42)).ReturnsAsync(cart);
        cartRepository.Setup(r => r.GetCartItemByIdAsync(9, 3)).ReturnsAsync(item);
        var service = CreateService();

        var result = await service.RemoveCartItemAsync(42, 3);

        Assert.True(result);
        cartRepository.Verify(r => r.RemoveItemAsync(item), Times.Once);
        cartRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    private CartService CreateService() => new(cartRepository.Object, productRepository.Object);

    private static Product CreateProduct(int id, string name, decimal price, int stock, bool isActive = true) => new()
    {
        ProductId = id,
        ProductName = name,
        Price = price,
        StockQuantity = stock,
        IsActive = isActive
    };
}
