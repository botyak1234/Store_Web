namespace OrderService.Domain.Entities
{
    public enum ShipmentStatus { Pending, Shipped, Delivered }


    public class Shipment
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public Order? Order { get; set; }
        public DateTime? ShippedAt { get; set; }
        public ShipmentStatus Status { get; set; }
        public string? TrackingNumber { get; set; }
    }
}