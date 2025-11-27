public record PaymentDto(Guid Id, Guid OrderId, decimal Amount, string Status, string? Provider);
