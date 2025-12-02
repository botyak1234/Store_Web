using CatalogService.Domain.Interfaces;

namespace CatalogService.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly BookStoreDbContext _context;

    public IProductRepository Products { get; }
    public ICategoryRepository Categories { get; }
    public ICustomerRepository Customers { get; }
    public IOrderRepository Orders { get; }
    public IPaymentRepository Payments { get; }
    public IReviewRepository Reviews { get; }
    public IShipmentRepository Shipments { get; }
    public IInventoryRepository Inventory { get; }

    public UnitOfWork(
        BookStoreDbContext context,
        IProductRepository products,
        ICategoryRepository categories,
        ICustomerRepository customers,
        IOrderRepository orders,
        IPaymentRepository payments,
        IReviewRepository reviews,
        IShipmentRepository shipments,
        IInventoryRepository inventory)
    {
        _context = context;
        Products = products;
        Categories = categories;
        Customers = customers;
        Orders = orders;
        Payments = payments;
        Reviews = reviews;
        Shipments = shipments;
        Inventory = inventory;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await _context.SaveChangesAsync(cancellationToken);
}
