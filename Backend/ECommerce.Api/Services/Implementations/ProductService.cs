
using ECommerce.Api.DTOs.Products;
using ECommerce.Api.Entities;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Interfaces;

namespace ECommerce.Api.Services.Implementations;

public class ProductService(IProductRepository repository)
    : IProductService
{
    private static ProductResponseDto Map(Product p) => new()
    {
        ProductId = p.ProductId,
        ProductName = p.ProductName,
        Description = p.Description,
        Price = p.Price,
        StockQuantity = p.StockQuantity,
        IsActive = p.IsActive,
        CategoryId = p.CategoryId,
        CategoryName = p.Category?.CategoryName ?? string.Empty
    };

    public async Task<List<ProductResponseDto>> GetAllAsync()
    {
        var products = await repository.GetAllAsync();
        return products.Select(Map).ToList();
    }

    public async Task<ProductResponseDto?> GetByIdAsync(int id)
    {
        var product = await repository.GetByIdAsync(id);
        return product is null ? null : Map(product);
    }

    public async Task<ProductResponseDto> CreateAsync(ProductCreateDto dto)
    {
        if (!await repository.CategoryExistsAsync(dto.CategoryId))
            throw new InvalidOperationException("Selected category does not exist.");

        var product = new Product
        {
            ProductName = dto.ProductName.Trim(),
            Description = dto.Description?.Trim(),
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            IsActive = dto.IsActive,
            CategoryId = dto.CategoryId
        };

        await repository.AddAsync(product);

        var saved = await repository.GetByIdAsync(product.ProductId);
        return Map(saved!);
    }

    public async Task<ProductResponseDto?> UpdateAsync(
        int id, ProductUpdateDto dto)
    {
        var product = await repository.GetByIdAsync(id);
        if (product is null) return null;

        if (!await repository.CategoryExistsAsync(dto.CategoryId))
            throw new InvalidOperationException("Selected category does not exist.");

        product.ProductName = dto.ProductName.Trim();
        product.Description = dto.Description?.Trim();
        product.Price = dto.Price;
        product.StockQuantity = dto.StockQuantity;
        product.IsActive = dto.IsActive;
        product.CategoryId = dto.CategoryId;

        await repository.UpdateAsync(product);

        var updated = await repository.GetByIdAsync(id);
        return Map(updated!);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await repository.GetByIdAsync(id);
        if (product is null) return false;

        await repository.DeleteAsync(product);
        return true;
    }

    public async Task<(List<ProductResponseDto> Products, int TotalCount)> SearchAsync(
    ProductSearchRequestDto request)
    {
        var result = await repository.SearchAsync(request);

        var products = result.Products
            .Select(Map)
            .ToList();

        return (products, result.TotalCount);
    }

}
