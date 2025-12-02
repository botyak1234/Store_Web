using Microsoft.EntityFrameworkCore;
using CatalogService.Domain.Entities;
using CatalogService.Domain.Interfaces;

namespace CatalogService.Infrastructure.Data;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(BookStoreDbContext context) : base(context) { }

    public async Task<Category?> GetWithProductsAsync(int id) =>
        await _context.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);
}
