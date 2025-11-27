using Microsoft.EntityFrameworkCore;
using BookStore.Domain.Entities;
using BookStore.Domain.Interfaces;

namespace BookStore.Infrastructure.Data;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(BookStoreDbContext context) : base(context) { }

    public async Task<Product?> GetWithCategoryAsync(int id) =>
        await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Product?> GetWithInventoryAsync(int id) =>
        await _context.Products.Include(p => p.Inventory).FirstOrDefaultAsync(p => p.Id == id);

    public async Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId) =>
        await _context.Products.Where(p => p.CategoryId == categoryId).ToListAsync();
}
