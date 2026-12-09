
using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Products;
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


    public async Task<(List<Product> Products, int TotalCount)> SearchAsync(
    global::ECommerce.Api.DTOs.Products.ProductSearchRequestDto request)
    {
        var query = context.Products
            .Include(p => p.Category)
            .AsNoTracking()
            .Where(p => p.IsActive);

        // Search by product name or description
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var searchTerm = request.SearchTerm.Trim();

            query = query.Where(p =>
                p.ProductName.Contains(searchTerm) ||
                (p.Description != null &&
                 p.Description.Contains(searchTerm)));
        }

        // Filter by category
        if (request.CategoryId.HasValue)
        {
            query = query.Where(p =>
                p.CategoryId == request.CategoryId.Value);
        }

        // Minimum price
        if (request.MinPrice.HasValue)
        {
            query = query.Where(p =>
                p.Price >= request.MinPrice.Value);
        }

        // Maximum price
        if (request.MaxPrice.HasValue)
        {
            query = query.Where(p =>
                p.Price <= request.MaxPrice.Value);
        }

        // Get total count before pagination
        var totalCount = await query.CountAsync();

        // Sorting
        var descending = request.SortOrder.Equals(
            "desc",
            StringComparison.OrdinalIgnoreCase);

        query = request.SortBy.ToLowerInvariant() switch
        {
            "price" => descending
                ? query.OrderByDescending(p => p.Price)
                        .ThenBy(p => p.ProductId)
                : query.OrderBy(p => p.Price)
                        .ThenBy(p => p.ProductId),

            "name" => descending
                ? query.OrderByDescending(p => p.ProductName)
                        .ThenBy(p => p.ProductId)
                : query.OrderBy(p => p.ProductName)
                        .ThenBy(p => p.ProductId),

            _ => query.OrderBy(p => p.ProductName)
                      .ThenBy(p => p.ProductId)
        };

        // Pagination
        var skip = (int)Math.Min(
            ((long)request.PageNumber - 1) * request.PageSize,
            int.MaxValue);

        var products = await query
            .Skip(skip)
            .Take(request.PageSize)
            .ToListAsync();

        return (products, totalCount);
    }

}
