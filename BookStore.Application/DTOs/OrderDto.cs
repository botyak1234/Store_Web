public record OrderItemDto(Guid ProductId, int Quantity, decimal UnitPrice);
public record OrderDto(Guid Id, Guid CustomerId, DateTime CreatedAt, string Status, IEnumerable<OrderItemDto> Items, decimal Total);
