using Microsoft.EntityFrameworkCore;
using OrderService.Microservices.OrderService.Domain.Entities;
using OrderService.Domain.Interfaces;

namespace OrderService.Infrastructure.Data;

public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(BookStoreDbContext context) : base(context) { }

    public async Task<Customer?> GetWithOrdersAsync(int id) =>
        await _context.Customers.Include(c => c.Orders).ThenInclude(o => o.Items)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<Customer?> GetByEmailAsync(string email) =>
        await _context.Customers.FirstOrDefaultAsync(c => c.Email == email);
}
