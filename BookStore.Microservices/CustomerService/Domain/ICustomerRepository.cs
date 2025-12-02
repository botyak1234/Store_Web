using CustomerService.Domain.Entities;

namespace CustomerService.Domain.Interfaces;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetWithOrdersAsync(int id);
    Task<Customer?> GetByEmailAsync(string email);
}
