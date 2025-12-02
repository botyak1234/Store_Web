using CatalogService.Application.DTOs;

namespace CatalogService.Application.Interfaces;

public interface IInventoryService
{
    Task<InventoryDto> GetByIdAsync(int id);
    Task<IEnumerable<InventoryDto>> GetAllAsync();
    Task<InventoryDto> UpdateStockAsync(int productId, int quantity, bool increase);
}
