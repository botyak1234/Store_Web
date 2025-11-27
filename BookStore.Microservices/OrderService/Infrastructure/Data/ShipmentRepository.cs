using Microsoft.EntityFrameworkCore;
using BookStore.Domain.Entities;
using BookStore.Domain.Interfaces;

namespace BookStore.Infrastructure.Data;

public class ShipmentRepository : GenericRepository<Shipment>, IShipmentRepository
{
    public ShipmentRepository(BookStoreDbContext context) : base(context) { }

    public async Task<IEnumerable<Shipment>> GetByOrderIdAsync(int orderId) =>
        await _context.Shipments.Where(s => s.OrderId == orderId).ToListAsync();
}
