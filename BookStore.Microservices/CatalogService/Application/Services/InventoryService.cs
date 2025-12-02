using AutoMapper;
using CatalogService.Application.DTOs;
using CatalogService.Application.Interfaces;
using CatalogService.Domain.Interfaces;

namespace CatalogService.Application.Services;

public class InventoryService : IInventoryService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public InventoryService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<InventoryDto> GetByIdAsync(int id)
    {
        var entity = await _uow.Inventory.GetByIdAsync(id);
        return _mapper.Map<InventoryDto>(entity);
    }

    public async Task<IEnumerable<InventoryDto>> GetAllAsync()
    {
        var items = await _uow.Inventory.GetAllAsync();
        return _mapper.Map<IEnumerable<InventoryDto>>(items);
    }

    public async Task<InventoryDto> UpdateStockAsync(int productId, int quantity, bool increase)
    {
        var entity = await _uow.Inventory.GetByProductIdAsync(productId);
        if (increase) entity.Quantity += quantity;
        else entity.Quantity -= quantity;

        _uow.Inventory.Update(entity);
        await _uow.SaveChangesAsync();

        return _mapper.Map<InventoryDto>(entity);
    }
}
