using BookStore.Domain.Entities;

namespace BookStore.Domain.Interfaces;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetWithItemsAsync(int id);
    Task<IEnumerable<Order>> ListByCustomerAsync(int customerId);
}
