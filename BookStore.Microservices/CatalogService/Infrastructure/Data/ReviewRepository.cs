using Microsoft.EntityFrameworkCore;
using BookStore.Domain.Entities;
using BookStore.Domain.Interfaces;

namespace BookStore.Infrastructure.Data;

public class ReviewRepository : GenericRepository<Review>, IReviewRepository
{
    public ReviewRepository(BookStoreDbContext context) : base(context) { }

    public async Task<IEnumerable<Review>> GetByProductIdAsync(int productId) =>
        await _context.Reviews.Where(r => r.ProductId == productId).ToListAsync();
}
