
using ECommerce.Api.DTOs.Cart;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Interfaces;

namespace ECommerce.Api.Services.Implementations;

public class CartService(
    ICartRepository cartRepository,
    IProductRepository productRepository) : ICartService
{
    private static CartResponseDto Map(Cart cart)
    {
        var items = cart.CartItems.Select(item => new CartItemResponseDto
        {
            CartItemId = item.CartItemId,
            ProductId = item.ProductId,
            ProductName = item.Product?.ProductName ?? string.Empty,
            UnitPrice = item.Product?.Price ?? 0,
            Quantity = item.Quantity,
            Subtotal = (item.Product?.Price ?? 0) * item.Quantity
        }).ToList();

        return new CartResponseDto
        {
            CartId = cart.CartId,
            Items = items,
            TotalItems = items.Sum(item => item.Quantity),
            TotalAmount = items.Sum(item => item.Subtotal)
        };
    }

    public async Task<CartResponseDto> GetCartAsync(int userId)
    {
        var cart = await cartRepository.GetByUserIdAsync(userId);

        return cart is null
            ? new CartResponseDto()
            : Map(cart);
    }

    public async Task<CartResponseDto> AddToCartAsync(
        int userId,
        AddToCartRequestDto request)
    {
        var product = await productRepository.GetByIdAsync(
            request.ProductId);

        if (product is null || !product.IsActive)
            throw new InvalidOperationException(
                "Product is unavailable.");

        var cart = await cartRepository.GetByUserIdAsync(userId)
            ?? await cartRepository.CreateAsync(
                new Cart { UserId = userId });

        var existingItem = await cartRepository.GetCartItemAsync(
            cart.CartId, request.ProductId);

        var newQuantity = request.Quantity +
            (existingItem?.Quantity ?? 0);

        if (newQuantity > product.StockQuantity)
            throw new InvalidOperationException(
                "Requested quantity exceeds available stock.");

        if (existingItem is null)
        {
            await cartRepository.AddItemAsync(new CartItem
            {
                CartId = cart.CartId,
                ProductId = request.ProductId,
                Quantity = request.Quantity
            });
        }
        else
        {
            existingItem.Quantity = newQuantity;
        }

        cart.UpdatedAt = DateTime.UtcNow;

        await cartRepository.SaveChangesAsync();

        var updatedCart = await cartRepository.GetByUserIdAsync(userId);

        return Map(updatedCart!);
    }

    public async Task<CartResponseDto?> UpdateCartItemAsync(
        int userId,
        int cartItemId,
        UpdateCartItemRequestDto request)
    {
        var cart = await cartRepository.GetByUserIdAsync(userId);

        if (cart is null)
            return null;

        var item = await cartRepository.GetCartItemByIdAsync(
            cart.CartId, cartItemId);

        if (item is null)
            return null;

        var product = await productRepository.GetByIdAsync(
            item.ProductId);

        if (product is null || !product.IsActive)
            throw new InvalidOperationException(
                "Product is unavailable.");

        if (request.Quantity > product.StockQuantity)
            throw new InvalidOperationException(
                "Requested quantity exceeds available stock.");

        item.Quantity = request.Quantity;
        cart.UpdatedAt = DateTime.UtcNow;

        await cartRepository.SaveChangesAsync();

        var updatedCart = await cartRepository.GetByUserIdAsync(userId);

        return Map(updatedCart!);
    }

    public async Task<bool> RemoveCartItemAsync(
        int userId,
        int cartItemId)
    {
        var cart = await cartRepository.GetByUserIdAsync(userId);

        if (cart is null)
            return false;

        var item = await cartRepository.GetCartItemByIdAsync(
            cart.CartId, cartItemId);

        if (item is null)
            return false;

        await cartRepository.RemoveItemAsync(item);

        cart.UpdatedAt = DateTime.UtcNow;

        await cartRepository.SaveChangesAsync();

        return true;
    }
}
