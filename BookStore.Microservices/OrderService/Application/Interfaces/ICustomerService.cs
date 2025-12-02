using OrderService.Application.DTOs;
using OrderService.Application.Requests;

namespace OrderService.Application.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerDto>> ListAsync();
        Task<CustomerDto?> GetByIdAsync(Guid id);
        Task<CustomerDto> CreateAsync(CreateCustomerRequest request);
    }
}
