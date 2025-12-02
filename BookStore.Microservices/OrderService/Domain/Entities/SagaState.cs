namespace OrderService.Domain.Entities;

public class SagaState
{
    public Guid Id { get; set; }
    public Guid CorrelationId { get; set; }
    public string Name { get; set; } = "OrderSaga";
    public string State { get; set; } = "Started";
    public string Data { get; set; } = "{}"; // JSON blob for saga data
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
