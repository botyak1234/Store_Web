using CatalogService.Domain.Entities;

namespace CatalogService.Domain.Interfaces;

public interface ICategoryRepository : IRepository<Category>
{
    Task<Category?> GetWithProductsAsync(int id);
}
