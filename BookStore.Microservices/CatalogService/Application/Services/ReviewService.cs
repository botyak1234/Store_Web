using AutoMapper;
using CatalogService.Application.DTOs;
using CatalogService.Application.Interfaces;
using CatalogService.Domain.Interfaces;

namespace CatalogService.Application.Services;

public class ReviewService : IReviewService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public ReviewService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ReviewDto> GetByIdAsync(int id)
    {
        var entity = await _uow.Reviews.GetByIdAsync(id);
        return _mapper.Map<ReviewDto>(entity);
    }

    public async Task<IEnumerable<ReviewDto>> GetAllAsync()
    {
        var items = await _uow.Reviews.GetAllAsync();
        return _mapper.Map<IEnumerable<ReviewDto>>(items);
    }

    public async Task<ReviewDto> CreateAsync(ReviewDto dto)
    {
        var review = _mapper.Map<Domain.Entities.Review>(dto);
        await _uow.Reviews.AddAsync(review);
        await _uow.SaveChangesAsync();
        return _mapper.Map<ReviewDto>(review);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _uow.Reviews.GetByIdAsync(id);
        _uow.Reviews.Delete(entity);
        await _uow.SaveChangesAsync();
        return true;
    }
}
