using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Entities;
using OrderService.Domain.Interfaces;

namespace OrderService.Infrastructure.Data;

public class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(BookStoreDbContext context) : base(context) { }

    public async Task<Order?> GetWithItemsAsync(int id) =>
        await _context.Orders.Include(o => o.Items).ThenInclude(i => i.Product)
            .Include(o => o.Payment)
            .Include(o => o.Shipment)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<IEnumerable<Order>> ListByCustomerAsync(int customerId) =>
        await _context.Orders.Where(o => o.CustomerId == customerId).Include(o => o.Items).ToListAsync();
}
