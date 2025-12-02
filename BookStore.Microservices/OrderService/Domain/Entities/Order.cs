namespace OrderService.Domain.Entities
{
    public enum OrderStatus { Pending, Paid, Shipped, Completed, Cancelled }


    public class Order
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public DateTime CreatedAt { get; set; }
        public OrderStatus Status { get; set; }
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
        public Payment? Payment { get; set; }
        public Shipment? Shipment { get; set; }
    }
}