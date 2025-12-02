public class OutboxMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime OccurredOn { get; set; } = DateTime.UtcNow;
    public string Type { get; set; } = null!;
    public string Payload { get; set; } = null!;
    public bool Processed { get; set; } = false;
}
