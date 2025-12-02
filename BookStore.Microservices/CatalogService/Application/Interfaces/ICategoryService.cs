using CatalogService.Application.DTOs;
using CatalogService.Application.Requests;

public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> ListAsync();
    Task<CategoryDto?> GetByIdAsync(Guid id);
    Task<CategoryDto> CreateAsync(CreateCategoryRequest request);
    Task UpdateAsync(UpdateCategoryRequest request);
    Task DeleteAsync(Guid id);
}
