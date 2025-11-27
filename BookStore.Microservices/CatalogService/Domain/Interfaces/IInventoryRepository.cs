using BookStore.Domain.Entities;

namespace BookStore.Domain.Interfaces;

public interface IInventoryRepository : IRepository<Inventory>
{
    Task<Inventory?> GetByProductIdAsync(int productId);
}
