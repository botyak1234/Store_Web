using BookStore.Domain.Entities;

namespace BookStore.Domain.Interfaces;

public interface IShipmentRepository : IRepository<Shipment>
{
    Task<IEnumerable<Shipment>> GetByOrderIdAsync(int orderId);
}
