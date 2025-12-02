using CustomerService.Domain.ValueObjects;


namespace CustomerService.Domain.Entities
{
    public class Customer
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public Address? Address { get; set; }
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}