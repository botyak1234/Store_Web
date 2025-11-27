using BookStore.Domain.Entities;

namespace BookStore.Domain.Interfaces;

public interface IPaymentRepository : IRepository<Payment>
{
    Task<IEnumerable<Payment>> GetByOrderIdAsync(int orderId);
}
