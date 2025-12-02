using System.Text.Json;
using Shared.Contracts.Events;

namespace OrderService.Application.Services;

public class OrderSagaService
{
    private readonly BookStoreDbContext _db;
    private readonly RabbitMqPublisher _publisher;

    public OrderSagaService(BookStoreDbContext db, RabbitMqPublisher publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    public async Task StartSagaAsync(Guid orderId, Guid customerId, decimal total)
    {
        // create saga state record
        var saga = new OrderService.Domain.Entities.SagaState
        {
            Id = Guid.NewGuid(),
            CorrelationId = orderId,
            State = "ReserveInventory",
            Data = JsonSerializer.Serialize(new { OrderId = orderId, CustomerId = customerId, Total = total })
        };
        _db.Add(saga);

        // create order
        _db.Orders.Add(new Order { Id = orderId, CustomerId = customerId, Total = total, Status = "Pending" });

        // write outbox message (OrderCreated) in same tx - assume OutboxMessages DbSet exists
        _db.OutboxMessages.Add(new OutboxMessage { Type = nameof(OrderCreated), Payload = JsonSerializer.Serialize(new OrderCreated(orderId, customerId, total)) });

        await _db.SaveChangesAsync();

        // publisher will publish outbox -> eventually Inventory service will receive
        // Orchestrator waits for callbacks - in real implementation use notifications (inbox) and update saga per events
    }

    // Handle Inventory result (called by event consumer)
    public async Task HandleInventoryResultAsync(Guid orderId, bool success)
    {
        var saga = await _db.Set<OrderService.Domain.Entities.SagaState>().FirstOrDefaultAsync(s => s.CorrelationId == orderId);
        if (saga == null) return;

        if (success)
        {
            saga.State = "ProcessPayment";
            await _db.SaveChangesAsync();

            // publish ProcessPayment command
            _publisher.Publish("order_exchange", "order.process_payment", new { OrderId = orderId });
        }
        else
        {
            saga.State = "Compensated";
            // update order status
            var order = await _db.Orders.FindAsync(orderId);
            if (order != null) order.Status = "Cancelled";
            await _db.SaveChangesAsync();
        }
    }

    // Handle Payment result (called by event consumer)
    public async Task HandlePaymentResultAsync(Guid orderId, bool success)
    {
        var saga = await _db.Set<OrderService.Domain.Entities.SagaState>().FirstOrDefaultAsync(s => s.CorrelationId == orderId);
        if (saga == null) return;

        if (success)
        {
            saga.State = "Completed";
            var order = await _db.Orders.FindAsync(orderId);
            if (order != null) order.Status = "Completed";
            await _db.SaveChangesAsync();
        }
        else
        {
            // compensate reserve inventory
            saga.State = "CompensatingInventory";
            await _db.SaveChangesAsync();

            _publisher.Publish("order_exchange", "order.compensate_inventory", new { OrderId = orderId, Reason = "PaymentFailed" });
        }
    }
}
