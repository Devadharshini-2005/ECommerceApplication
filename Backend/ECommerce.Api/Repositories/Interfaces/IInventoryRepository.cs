
using ECommerce.Api.Entities;

namespace ECommerce.Api.Repositories.Interfaces;

public interface IInventoryRepository
{
    Task<Product?> GetProductByIdAsync(int productId);

    Task AddMovementAsync(Inventory inventory);

    Task<List<Inventory>> GetAllMovementsAsync();

    Task<List<Inventory>> GetMovementsByProductIdAsync(int productId);

    Task SaveChangesAsync();
}
