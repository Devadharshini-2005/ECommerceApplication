
using ECommerce.Api.Data;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories.Implementations;

public class ProductRepository(ECommerceDbContext context)
    : IProductRepository
{
    public Task<List<Product>> GetAllAsync() =>
        context.Products
            .Include(p => p.Category)
            .AsNoTracking()
            .OrderBy(p => p.ProductName)
            .ToListAsync();

    public Task<Product?> GetByIdAsync(int id) =>
        context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductId == id);

    public Task<bool> CategoryExistsAsync(int categoryId) =>
        context.Categories.AnyAsync(c => c.CategoryId == categoryId);

    public async Task AddAsync(Product product)
    {
        context.Products.Add(product);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        context.Products.Update(product);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Product product)
    {
        context.Products.Remove(product);
        await context.SaveChangesAsync();
    }
}
