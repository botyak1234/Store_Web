using OrderService.Domain.Entities;

namespace OrderService.Domain.Interfaces;

public interface IShipmentRepository : IRepository<Shipment>
{
    Task<IEnumerable<Shipment>> GetByOrderIdAsync(int orderId);
}
