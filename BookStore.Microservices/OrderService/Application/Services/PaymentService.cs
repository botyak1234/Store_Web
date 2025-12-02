using AutoMapper;
using OrderService.Application.DTOs;
using OrderService.Application.Interfaces;
using OrderService.Domain.Interfaces;

namespace OrderService.Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public PaymentService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<PaymentDto> GetByIdAsync(int id)
    {
        var entity = await _uow.Payments.GetByIdAsync(id);
        return _mapper.Map<PaymentDto>(entity);
    }

    public async Task<IEnumerable<PaymentDto>> GetAllAsync()
    {
        var items = await _uow.Payments.GetAllAsync();
        return _mapper.Map<IEnumerable<PaymentDto>>(items);
    }

    public async Task<PaymentDto> CreateAsync(PaymentDto dto)
    {
        var entity = _mapper.Map<Domain.Entities.Payment>(dto);
        await _uow.Payments.AddAsync(entity);
        await _uow.SaveChangesAsync();
        return _mapper.Map<PaymentDto>(entity);

        _publisher.Publish(
            "payment_exchange",
            "payment.completed",
            new { entity.Id, entity.OrderId, entity.Amount }
        );

    }

    public async Task<PaymentDto> UpdateAsync(int id, PaymentDto dto)
    {
        var entity = await _uow.Payments.GetByIdAsync(id);
        _mapper.Map(dto, entity);
        _uow.Payments.Update(entity);
        await _uow.SaveChangesAsync();
        return _mapper.Map<PaymentDto>(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _uow.Payments.GetByIdAsync(id);
        _uow.Payments.Delete(entity);
        await _uow.SaveChangesAsync();
        return true;
    }
}
