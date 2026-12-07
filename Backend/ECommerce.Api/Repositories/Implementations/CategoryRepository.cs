
using ECommerce.Api.Data;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories.Implementations;

public class CategoryRepository(ECommerceDbContext context)
    : ICategoryRepository
{
    public Task<List<Category>> GetAllAsync() =>
        context.Categories.AsNoTracking().ToListAsync();

    public Task<Category?> GetByIdAsync(int id) =>
        context.Categories.FirstOrDefaultAsync(c => c.CategoryId == id);

    public Task<bool> ExistsByNameAsync(string name, int? excludeId = null) =>
        context.Categories.AnyAsync(c =>
            c.CategoryName == name &&
            (!excludeId.HasValue || c.CategoryId != excludeId.Value));

    public Task<bool> HasProductsAsync(int id) =>
        context.Products.AnyAsync(p => p.CategoryId == id);

    public async Task AddAsync(Category category)
    {
        context.Categories.Add(category);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        context.Categories.Update(category);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Category category)
    {
        context.Categories.Remove(category);
        await context.SaveChangesAsync();
    }
}
