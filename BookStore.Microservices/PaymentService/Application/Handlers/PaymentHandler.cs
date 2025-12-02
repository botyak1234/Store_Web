namespace PaymentService.Application.Handlers;

public class PaymentHandler
{
    private readonly BookStoreDbContext _db;
    private readonly RabbitMqPublisher _publisher;

    public PaymentHandler(BookStoreDbContext db, RabbitMqPublisher publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    public async Task<bool> ProcessPaymentAsync(Guid orderId, decimal amount)
    {
        // TODO: integrate with payment gateway - here simulate success
        var pmt = new PaymentService.Domain.Entities.Payment { Id = Guid.NewGuid(), OrderId = orderId, Amount = amount, Status = "Succeeded" };
        _db.Add(pmt);
        await _db.SaveChangesAsync();

        // publish payment result
        _publisher.Publish("payment_exchange","payment.result", new { OrderId = orderId, Success = true, PaymentId = pmt.Id });
        return true;
    }

    public async Task CompensatePaymentAsync(Guid orderId, string reason)
    {
        // TODO: refund logic
        var p = await _db.Set<PaymentService.Domain.Entities.Payment>().FirstOrDefaultAsync(x => x.OrderId == orderId);
        if (p != null) p.Status = "Refunded";
        await _db.SaveChangesAsync();

        _publisher.Publish("payment_exchange","payment.result", new { OrderId = orderId, Success = false, Reason = reason });
    }
}
