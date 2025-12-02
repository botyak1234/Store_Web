using BookStore.Application.DTOs;
using BookStore.Application.Requests;

namespace BookStore.Application.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDto> CreateOrderAsync(CreateOrderRequest request);
        Task<OrderDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<OrderDto>> ListByCustomerAsync(Guid customerId);
        Task UpdateStatusAsync(Guid orderId, string status);
    }
}
