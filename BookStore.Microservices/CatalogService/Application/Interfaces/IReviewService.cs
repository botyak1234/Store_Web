using CatalogService.Application.DTOs;

namespace CatalogService.Application.Interfaces;

public interface IReviewService
{
    Task<ReviewDto> GetByIdAsync(int id);
    Task<IEnumerable<ReviewDto>> GetAllAsync();
    Task<ReviewDto> CreateAsync(ReviewDto dto);
    Task<bool> DeleteAsync(int id);
}
