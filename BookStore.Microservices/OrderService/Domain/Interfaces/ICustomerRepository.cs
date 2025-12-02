using OrderService.Domain.Entities;

namespace OrderService.Domain.Interfaces;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetWithOrdersAsync(int id);
    Task<Customer?> GetByEmailAsync(string email);
}
