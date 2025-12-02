using Microsoft.EntityFrameworkCore;
using CatalogService.Domain.Entities;
using CatalogService.Domain.Interfaces;

namespace CatalogService.Infrastructure.Data;

public class InventoryRepository : GenericRepository<Inventory>, IInventoryRepository
{
    public InventoryRepository(BookStoreDbContext context) : base(context) { }

    public async Task<Inventory?> GetByProductIdAsync(int productId) =>
        await _context.Inventories.FirstOrDefaultAsync(i => i.ProductId == productId);
}
