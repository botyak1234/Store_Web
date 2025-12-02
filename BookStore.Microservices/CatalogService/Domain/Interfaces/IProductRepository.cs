using CatalogService.Domain.Entities;

namespace CatalogService.Domain.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<Product?> GetWithCategoryAsync(int id);
    Task<Product?> GetWithInventoryAsync(int id);
    Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId);
}
