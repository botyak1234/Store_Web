using CustomerService.Application.Interfaces;
using CustomerService.Application.DTOs;
using CustomerService.Application.Requests;
using CustomerService.Domain.Entities;
using CustomerService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CustomerService.Application.Services
{
    public class CustomerServiceImpl : ICustomerService
    {
        private readonly CustomerServiceDbContext _context;
        public CustomerServiceImpl(CustomerServiceDbContext context) => _context = context;

        public async Task<IEnumerable<CustomerDto>> ListAsync() =>
            await _context.Customers.Select(c => new CustomerDto { Id = c.Id, Name = c.Name }).ToListAsync();

        public async Task<CustomerDto?> GetByIdAsync(Guid id) =>
            await _context.Customers
                .Where(c => c.Id == id)
                .Select(c => new CustomerDto { Id = c.Id, Name = c.Name })
                .FirstOrDefaultAsync();

        public async Task<CustomerDto> CreateAsync(CreateCustomerRequest request)
        {
            var entity = new Customer { Id = Guid.NewGuid(), Name = request.Name };
            _context.Customers.Add(entity);
            await _context.SaveChangesAsync();
            return new CustomerDto { Id = entity.Id, Name = entity.Name };
        }

        public async Task UpdateAsync(UpdateCustomerRequest request)
        {
            var entity = await _context.Customers.FindAsync(request.Id);
            if (entity == null) throw new Exception(""Customer not found"");
            entity.Name = request.Name;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _context.Customers.FindAsync(id);
            if (entity == null) throw new Exception(""Customer not found"");
            _context.Customers.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
