using OrderService.Domain.Entities;

namespace OrderService.Domain.Interfaces;

public interface IPaymentRepository : IRepository<Payment>
{
    Task<IEnumerable<Payment>> GetByOrderIdAsync(int orderId);
}
