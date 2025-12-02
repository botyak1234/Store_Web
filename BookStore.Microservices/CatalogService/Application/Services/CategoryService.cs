using AutoMapper;
using CatalogService.Domain.Entities;
using CatalogService.Domain.Interfaces;
using CatalogService.Application.DTOs;
using CatalogService.Application.Requests;

public class CategoryService : ICategoryService
{
    private readonly IRepository<Category> _repo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CategoryService(IRepository<Category> repo, IUnitOfWork uow, IMapper mapper)
    {
        _repo = repo;
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryRequest request)
    {
        var entity = _mapper.Map<Category>(request);
        entity.Id = Guid.NewGuid();
        await _repo.AddAsync(entity);
        await _uow.SaveChangesAsync();
        return _mapper.Map<CategoryDto>(entity);
    }

    public async Task DeleteAsync(Guid id)
    {
        var e = await _repo.GetByIdAsync(id);
        if (e == null) throw new KeyNotFoundException("Category not found");
        _repo.Remove(e);
        await _uow.SaveChangesAsync();
    }

    public async Task<CategoryDto?> GetByIdAsync(Guid id)
    {
        var e = await _repo.GetByIdAsync(id);
        return e == null ? null : _mapper.Map<CategoryDto>(e);
    }

    public async Task<IEnumerable<CategoryDto>> ListAsync()
    {
        var list = await _repo.ListAsync();
        return list.Select(x => _mapper.Map<CategoryDto>(x));
    }

    public async Task UpdateAsync(UpdateCategoryRequest request)
    {
        var e = await _repo.GetByIdAsync(request.Id);
        if (e == null) throw new KeyNotFoundException("Category not found");
        e.Name = request.Name;
        e.Description = request.Description;
        _repo.Update(e);
        await _uow.SaveChangesAsync();
    }
}
