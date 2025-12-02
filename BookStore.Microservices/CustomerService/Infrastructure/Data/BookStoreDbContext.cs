using Microsoft.EntityFrameworkCore;
using customerservice.Domain.Entities;
using CustomerService.Domain.ValueObjects;

namespace CustomerService.Infrastructure.Data
{
    public class BookStoreDbContext : DbContext
    {
        public BookStoreDbContext(DbContextOptions<BookStoreDbContext> options)
            : base(options) { }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Shipment> Shipments => Set<Shipment>();
        public DbSet<Inventory> Inventories => Set<Inventory>();
        public DbSet<Review> Reviews => Set<Review>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>()
                .OwnsOne(c => c.Address, a =>
                {
                    a.Property(p => p.Street).HasMaxLength(255);
                    a.Property(p => p.City).HasMaxLength(100);
                    a.Property(p => p.State).HasMaxLength(100);
                    a.Property(p => p.ZipCode).HasMaxLength(20);
                    a.Property(p => p.Country).HasMaxLength(100);
                });

            modelBuilder.Entity<Product>(e =>
            {
                e.HasKey(p => p.Id);

                e.Property(p => p.Title)
                    .IsRequired()
                    .HasMaxLength(200);

                e.Property(p => p.Price)
                    .HasColumnType("decimal(18,2)");

                e.HasOne(p => p.Category)
                 .WithMany(c => c.Products)
                 .HasForeignKey(p => p.CategoryId);

                e.HasOne(p => p.Inventory)
                 .WithOne(i => i.Product)
                 .HasForeignKey<Inventory>(i => i.ProductId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Category>(e =>
            {
                e.HasKey(c => c.Id);
                e.Property(c => c.Name).IsRequired().HasMaxLength(150);
            });

            modelBuilder.Entity<Order>(e =>
            {
                e.HasKey(o => o.Id);
                e.Property(o => o.Status).IsRequired();

                e.HasOne(o => o.Customer)
                 .WithMany(c => c.Orders)
                 .HasForeignKey(o => o.CustomerId);
            });

            modelBuilder.Entity<OrderItem>(e =>
            {
                e.HasKey(oi => oi.Id);

                e.Property(oi => oi.UnitPrice)
                 .HasColumnType("decimal(18,2)");

                e.HasOne(oi => oi.Product)
                 .WithMany()
                 .HasForeignKey(oi => oi.ProductId);

                e.HasOne(oi => oi.Order)
                 .WithMany(o => o.Items)
                 .HasForeignKey(oi => oi.OrderId);
            });

            modelBuilder.Entity<Payment>(e =>
            {
                e.HasKey(p => p.Id);
                e.Property(p => p.Status).IsRequired();
                e.Property(p => p.Amount).HasColumnType("decimal(18,2)");

                e.HasOne(p => p.Order)
                 .WithOne(o => o.Payment)
                 .HasForeignKey<Payment>(p => p.OrderId);
            });

            modelBuilder.Entity<Shipment>(e =>
            {
                e.HasKey(s => s.Id);
                e.Property(s => s.Status).IsRequired();

                e.HasOne(s => s.Order)
                 .WithOne(o => o.Shipment)
                 .HasForeignKey<Shipment>(s => s.OrderId);
            });

            modelBuilder.Entity<Inventory>(e =>
            {
                e.HasKey(i => i.Id);
                e.Property(i => i.Quantity).IsRequired();
            });

            modelBuilder.Entity<Review>(e =>
            {
                e.HasKey(r => r.Id);
                e.Property(r => r.Rating).IsRequired();
                
                e.HasOne(r => r.Product)
                 .WithMany(p => p.Reviews)
                 .HasForeignKey(r => r.ProductId);

                e.HasOne(r => r.Customer)
                 .WithMany()
                 .HasForeignKey(r => r.CustomerId);
            });
        }
    }
}
