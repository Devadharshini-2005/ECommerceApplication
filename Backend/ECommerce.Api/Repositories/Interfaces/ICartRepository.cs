
using ECommerce.Api.Entities;

namespace ECommerce.Api.Repositories.Interfaces;

public interface ICartRepository
{
    Task<Cart?> GetByUserIdAsync(int userId);

    Task<Cart> CreateAsync(Cart cart);

    Task<CartItem?> GetCartItemAsync(int cartId, int productId);

    Task<CartItem?> GetCartItemByIdAsync(int cartId, int cartItemId);

    Task AddItemAsync(CartItem cartItem);

    Task UpdateItemAsync(CartItem cartItem);

    Task RemoveItemAsync(CartItem cartItem);

    Task SaveChangesAsync();
}
