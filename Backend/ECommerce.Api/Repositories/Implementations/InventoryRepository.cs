
using ECommerce.Api.Data;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories.Implementations;

public class InventoryRepository(
    ECommerceDbContext context) : IInventoryRepository
{
    public async Task<Product?> GetProductByIdAsync(int productId)
    {
        return await context.Products
            .FirstOrDefaultAsync(p => p.ProductId == productId);
    }

    public async Task AddMovementAsync(Inventory inventory)
    {
        await context.Inventories.AddAsync(inventory);
    }

    public async Task<List<Inventory>> GetAllMovementsAsync()
    {
        return await context.Inventories
            .AsNoTracking()
            .Include(i => i.Product)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Inventory>> GetMovementsByProductIdAsync(
        int productId)
    {
        return await context.Inventories
            .AsNoTracking()
            .Include(i => i.Product)
            .Where(i => i.ProductId == productId)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}
