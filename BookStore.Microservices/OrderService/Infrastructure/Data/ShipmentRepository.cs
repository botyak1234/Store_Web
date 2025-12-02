using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Entities;
using OrderService.Domain.Interfaces;

namespace OrderService.Infrastructure.Data;

public class ShipmentRepository : GenericRepository<Shipment>, IShipmentRepository
{
    public ShipmentRepository(BookStoreDbContext context) : base(context) { }

    public async Task<IEnumerable<Shipment>> GetByOrderIdAsync(int orderId) =>
        await _context.Shipments.Where(s => s.OrderId == orderId).ToListAsync();
}
