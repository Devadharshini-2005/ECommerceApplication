
using ECommerce.Api.Entities;
using ECommerce.Api.DTOs.Products;

namespace ECommerce.Api.Repositories.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(int id);

    Task<bool> CategoryExistsAsync(int categoryId);

    Task AddAsync(Product product);

    Task UpdateAsync(Product product);

    Task DeleteAsync(Product product);

    Task<(List<Product> Products, int TotalCount)> SearchAsync(
    global::ECommerce.Api.DTOs.Products.ProductSearchRequestDto request);

}
