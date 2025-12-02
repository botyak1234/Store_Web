using CatalogService.Application.DTOs;


namespace CatalogService.Application.Interfaces
{
    public interface IProductService
    {
        Task<ProductDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<ProductDto>> ListAsync();
        Task<ProductDto> CreateAsync(CreateProductRequest request);
    }
}