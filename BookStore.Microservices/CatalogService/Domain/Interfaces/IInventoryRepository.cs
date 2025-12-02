using CatalogService.Domain.Entities;

namespace CatalogService.Domain.Interfaces;

public interface IInventoryRepository : IRepository<Inventory>
{
    Task<Inventory?> GetByProductIdAsync(int productId);
}
