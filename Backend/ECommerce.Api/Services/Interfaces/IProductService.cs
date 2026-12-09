
using ECommerce.Api.DTOs.Products;

namespace ECommerce.Api.Services.Interfaces;

public interface IProductService
{
    Task<List<ProductResponseDto>> GetAllAsync();
    Task<ProductResponseDto?> GetByIdAsync(int id);
    Task<ProductResponseDto> CreateAsync(ProductCreateDto dto);
    Task<ProductResponseDto?> UpdateAsync(int id, ProductUpdateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<(List<ProductResponseDto> Products, int TotalCount)> SearchAsync(
    ProductSearchRequestDto request);
}
