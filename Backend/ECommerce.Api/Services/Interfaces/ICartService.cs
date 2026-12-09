
using ECommerce.Api.DTOs.Cart;

namespace ECommerce.Api.Services.Interfaces;

public interface ICartService
{
    Task<CartResponseDto> GetCartAsync(int userId);

    Task<CartResponseDto> AddToCartAsync(
        int userId,
        AddToCartRequestDto request);

    Task<CartResponseDto?> UpdateCartItemAsync(
        int userId,
        int cartItemId,
        UpdateCartItemRequestDto request);

    Task<bool> RemoveCartItemAsync(
        int userId,
        int cartItemId);
}
