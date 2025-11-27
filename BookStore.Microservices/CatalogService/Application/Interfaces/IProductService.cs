using BookStore.Application.DTOs;


namespace BookStore.Application.Interfaces
{
    public interface IProductService
    {
        Task<ProductDto?> GetByIdAsync(Guid id);
        Task<IEnumerable<ProductDto>> ListAsync();
        Task<ProductDto> CreateAsync(CreateProductRequest request);
    }
}