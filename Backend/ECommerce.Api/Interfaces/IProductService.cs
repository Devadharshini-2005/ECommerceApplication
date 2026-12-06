using ECommerce.Api.Entities;

namespace ECommerce.Api.Interfaces;

public interface IProductService
{
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);
}
