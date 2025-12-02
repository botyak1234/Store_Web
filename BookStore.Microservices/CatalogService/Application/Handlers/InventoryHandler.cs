using System.Text.Json;

namespace CatalogService.Application.Handlers;

public class InventoryHandler
{
    private readonly BookStoreDbContext _db;
    private readonly RabbitMqPublisher _publisher;

    public InventoryHandler(BookStoreDbContext db, RabbitMqPublisher publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    public async Task<bool> ReserveInventoryAsync(Guid orderId, List<(Guid ProductId, int Quantity)> items)
    {
        // naive reserve implementation: decrement stock if available; record reservations
        foreach (var it in items)
        {
            var product = await _db.Products.FindAsync(it.ProductId);
            if (product == null || product.Stock < it.Quantity)
            {
                // publish InventoryReservationFailed
                _publisher.Publish("inventory_exchange","inventory.result", new { OrderId = orderId, Success = false, Reason = "OutOfStock" });
                return false;
            }
        }

        // decrement
        foreach (var it in items)
        {
            var p = await _db.Products.FindAsync(it.ProductId);
            p.Stock -= it.Quantity;
        }
        await _db.SaveChangesAsync();

        // publish InventoryReserved
        _publisher.Publish("inventory_exchange","inventory.result", new { OrderId = orderId, Success = true });
        return true;
    }

    public async Task CompensateInventoryAsync(Guid orderId, List<Guid> productIds)
    {
        // naive compensation: increment stock back (requires reservation records in real impl)
        foreach (var pid in productIds)
        {
            var p = await _db.Products.FindAsync(pid);
            if (p != null) p.Stock += 1; // placeholder
        }
        await _db.SaveChangesAsync();
    }
}
