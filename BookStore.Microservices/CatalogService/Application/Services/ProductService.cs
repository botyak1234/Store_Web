using CatalogService.Application.DTOs;
using CatalogService.Application.Interfaces;
using CatalogService.Application.Requests;
using CatalogService.Domain.Entities;
using CatalogService.Domain.Interfaces;


namespace CatalogService.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IRepository<Product> _productRepo;
        private readonly IRepository<Inventory> _invRepo;
        private readonly IUnitOfWork _uow;


        public ProductService(IRepository<Product> productRepo, IRepository<Inventory> invRepo, IUnitOfWork uow)
        {
            _productRepo = productRepo;
            _invRepo = invRepo;
            _uow = uow;
        }


        public async Task<ProductDto?> GetByIdAsync(Guid id)
        {
            var p = await _productRepo.GetByIdAsync(id);
            if (p == null) return null;
            return new ProductDto(p.Id, p.Title, p.Description, p.Price, p.CategoryId);
        }


        public async Task<IEnumerable<ProductDto>> ListAsync()
        {
            var list = await _productRepo.ListAsync();
            return list.Select(p => new ProductDto(p.Id, p.Title, p.Description, p.Price, p.CategoryId));
        }


        public async Task<ProductDto> CreateAsync(CreateProductRequest request)
        {
            var product = new Product { Id = Guid.NewGuid(), Title = request.Title, Description = request.Description, Price = request.Price, CategoryId = request.CategoryId };
            await _productRepo.AddAsync(product);
            var inv = new Inventory { Id = Guid.NewGuid(), ProductId = product.Id, Quantity = request.InitialQuantity };
            await _invRepo.AddAsync(inv);
            await _uow.SaveChangesAsync();
            return new ProductDto(product.Id, product.Title, product.Description, product.Price, product.CategoryId);
        }
    }
}