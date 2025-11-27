using BookStore.Application.DTOs;

namespace BookStore.Application.Interfaces;

public interface IInventoryService
{
    Task<InventoryDto> GetByIdAsync(int id);
    Task<IEnumerable<InventoryDto>> GetAllAsync();
    Task<InventoryDto> UpdateStockAsync(int productId, int quantity, bool increase);
}
