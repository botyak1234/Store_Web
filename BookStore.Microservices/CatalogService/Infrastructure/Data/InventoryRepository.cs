using Microsoft.EntityFrameworkCore;
using BookStore.Domain.Entities;
using BookStore.Domain.Interfaces;

namespace BookStore.Infrastructure.Data;

public class InventoryRepository : GenericRepository<Inventory>, IInventoryRepository
{
    public InventoryRepository(BookStoreDbContext context) : base(context) { }

    public async Task<Inventory?> GetByProductIdAsync(int productId) =>
        await _context.Inventories.FirstOrDefaultAsync(i => i.ProductId == productId);
}
