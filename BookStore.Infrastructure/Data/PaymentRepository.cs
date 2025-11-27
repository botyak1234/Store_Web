using Microsoft.EntityFrameworkCore;
using BookStore.Domain.Entities;
using BookStore.Domain.Interfaces;

namespace BookStore.Infrastructure.Data;

public class PaymentRepository : GenericRepository<Payment>, IPaymentRepository
{
    public PaymentRepository(BookStoreDbContext context) : base(context) { }

    public async Task<IEnumerable<Payment>> GetByOrderIdAsync(int orderId) =>
        await _context.Payments.Where(p => p.OrderId == orderId).ToListAsync();
}
