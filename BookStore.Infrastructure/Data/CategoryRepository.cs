using Microsoft.EntityFrameworkCore;
using BookStore.Domain.Entities;
using BookStore.Domain.Interfaces;

namespace BookStore.Infrastructure.Data;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(BookStoreDbContext context) : base(context) { }

    public async Task<Category?> GetWithProductsAsync(int id) =>
        await _context.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);
}
