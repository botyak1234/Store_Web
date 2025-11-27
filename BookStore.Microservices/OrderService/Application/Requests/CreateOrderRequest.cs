public record CreateOrderItemRequest(Guid ProductId, int Quantity);
public record CreateOrderRequest(Guid CustomerId, IEnumerable<CreateOrderItemRequest> Items);
