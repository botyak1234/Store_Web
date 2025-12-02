namespace CustomerService.Domain.Interfaces;

public interface IUnitOfWork
{
    IProductRepository Products { get; }
    ICategoryRepository Categories { get; }
    ICustomerRepository Customers { get; }
    IOrderRepository Orders { get; }
    IPaymentRepository Payments { get; }
    IReviewRepository Reviews { get; }
    IShipmentRepository Shipments { get; }
    IInventoryRepository Inventory { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
