public class InboxMessage
{
    public Guid Id { get; set; }
    public string MessageId { get; set; } = null!;
    public string Consumer { get; set; } = null!;
    public DateTime ProcessedOn { get; set; }
}
