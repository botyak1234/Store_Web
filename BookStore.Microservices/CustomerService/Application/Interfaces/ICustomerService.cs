using CustomerService.Application.DTOs;
using CustomerService.Application.Requests;

namespace CustomerService.Application.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerDto>> ListAsync();
        Task<CustomerDto?> GetByIdAsync(Guid id);
        Task<CustomerDto> CreateAsync(CreateCustomerRequest request);
        Task UpdateAsync(UpdateCustomerRequest request);
        Task DeleteAsync(Guid id);
    }
}
