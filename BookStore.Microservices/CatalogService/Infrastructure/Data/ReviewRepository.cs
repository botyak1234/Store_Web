using Microsoft.EntityFrameworkCore;
using CatalogService.Domain.Entities;
using CatalogService.Domain.Interfaces;

namespace CatalogService.Infrastructure.Data;

public class ReviewRepository : GenericRepository<Review>, IReviewRepository
{
    public ReviewRepository(BookStoreDbContext context) : base(context) { }

    public async Task<IEnumerable<Review>> GetByProductIdAsync(int productId) =>
        await _context.Reviews.Where(r => r.ProductId == productId).ToListAsync();
}
