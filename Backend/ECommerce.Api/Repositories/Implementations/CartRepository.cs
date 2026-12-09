
using ECommerce.Api.Data;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories.Implementations;

public class CartRepository(ECommerceDbContext context)
    : ICartRepository
{
    public async Task<Cart?> GetByUserIdAsync(int userId)
    {
        return await context.Carts
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);
    }

    public async Task<Cart> CreateAsync(Cart cart)
    {
        await context.Carts.AddAsync(cart);
        await context.SaveChangesAsync();

        return cart;
    }

    public async Task<CartItem?> GetCartItemAsync(
        int cartId, int productId)
    {
        return await context.CartItems
            .FirstOrDefaultAsync(ci =>
                ci.CartId == cartId &&
                ci.ProductId == productId);
    }

    public async Task<CartItem?> GetCartItemByIdAsync(
        int cartId, int cartItemId)
    {
        return await context.CartItems
            .FirstOrDefaultAsync(ci =>
                ci.CartId == cartId &&
                ci.CartItemId == cartItemId);
    }

    public async Task AddItemAsync(CartItem cartItem)
    {
        await context.CartItems.AddAsync(cartItem);
    }

    public async Task UpdateItemAsync(CartItem cartItem)
    {
        context.CartItems.Update(cartItem);
    }

    public async Task RemoveItemAsync(CartItem cartItem)
    {
        context.CartItems.Remove(cartItem);
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}
