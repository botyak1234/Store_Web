using BookStore.Application.DTOs;

namespace OrderService.Application.Interfaces;

public interface IPaymentService
{
    Task<PaymentDto> GetByIdAsync(int id);
    Task<IEnumerable<PaymentDto>> GetAllAsync();
    Task<PaymentDto> CreateAsync(PaymentDto dto);
    Task<PaymentDto> UpdateAsync(int id, PaymentDto dto);
    Task<bool> DeleteAsync(int id);
}
