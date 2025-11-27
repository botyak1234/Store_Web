public record ShipmentDto(Guid Id, Guid OrderId, string Status, string? TrackingNumber, DateTime? ShippedAt);
