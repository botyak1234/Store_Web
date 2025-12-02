using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Entities;
using OrderService.Domain.Interfaces;

namespace OrderService.Infrastructure.Data;

public class PaymentRepository : GenericRepository<Payment>, IPaymentRepository
{
    public PaymentRepository(BookStoreDbContext context) : base(context) { }

    public async Task<IEnumerable<Payment>> GetByOrderIdAsync(int orderId) =>
        await _context.Payments.Where(p => p.OrderId == orderId).ToListAsync();
}
