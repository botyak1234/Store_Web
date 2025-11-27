using BookStore.Domain.Entities;

namespace BookStore.Domain.Interfaces;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetWithOrdersAsync(int id);
    Task<Customer?> GetByEmailAsync(string email);
}
