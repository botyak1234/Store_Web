using AutoMapper;
using OrderService.Application.DTOs;
using OrderService.Application.Interfaces;
using OrderService.Domain.Interfaces;

namespace OrderService.Application.Services;

public class ShipmentService : IShipmentService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public ShipmentService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ShipmentDto> GetByIdAsync(int id)
    {
        var entity = await _uow.Shipments.GetByIdAsync(id);
        return _mapper.Map<ShipmentDto>(entity);
    }

    public async Task<IEnumerable<ShipmentDto>> GetAllAsync()
    {
        var items = await _uow.Shipments.GetAllAsync();
        return _mapper.Map<IEnumerable<ShipmentDto>>(items);
    }

    public async Task<ShipmentDto> CreateAsync(ShipmentDto dto)
    {
        var entity = _mapper.Map<Domain.Entities.Shipment>(dto);
        await _uow.Shipments.AddAsync(entity);
        await _uow.SaveChangesAsync();
        return _mapper.Map<ShipmentDto>(entity);
    }

    public async Task<ShipmentDto> UpdateAsync(int id, ShipmentDto dto)
    {
        var entity = await _uow.Shipments.GetByIdAsync(id);
        _mapper.Map(dto, entity);
        _uow.Shipments.Update(entity);
        await _uow.SaveChangesAsync();
        return _mapper.Map<ShipmentDto>(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _uow.Shipments.GetByIdAsync(id);
        _uow.Shipments.Delete(entity);
        await _uow.SaveChangesAsync();
        return true;
    }
}
