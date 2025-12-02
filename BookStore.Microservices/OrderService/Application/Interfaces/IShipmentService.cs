using BookStore.Application.DTOs;

namespace OrderService.Application.Interfaces;

public interface IShipmentService
{
    Task<ShipmentDto> GetByIdAsync(int id);
    Task<IEnumerable<ShipmentDto>> GetAllAsync();
    Task<ShipmentDto> CreateAsync(ShipmentDto dto);
    Task<ShipmentDto> UpdateAsync(int id, ShipmentDto dto);
    Task<bool> DeleteAsync(int id);
}
