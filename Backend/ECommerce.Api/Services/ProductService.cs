using ECommerce.Api.Data;
using ECommerce.Api.Entities;
using ECommerce.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Services;

public class ProductService(ECommerceDbContext context) : IProductService
{
    public async Task<IReadOnlyList<Product>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await context.Products
            .AsNoTracking()
            .OrderBy(product => product.ProductName)
            .ToListAsync(cancellationToken);
    }
}
