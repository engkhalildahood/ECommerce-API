using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Persistence.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
            modelBuilder.Entity<Order>().Property(o => o.TotalAmount).HasPrecision(18, 2);
            modelBuilder.Entity<OrderItem>().Property(i => i.UnitPrice).HasPrecision(18, 2);

            SeedSampleData(modelBuilder);
        }

        // Seed data uses fixed dates because EF Core expects the same values every time the model is built.
        private static void SeedSampleData(ModelBuilder modelBuilder)
        {
            var start = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc);

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop Dell XPS", Category = "Electronics", Price = 1200, Stock = 15, CreatedAt = start },
                new Product { Id = 2, Name = "iPhone 15 Pro", Category = "Electronics", Price = 1000, Stock = 25, CreatedAt = start },
                new Product { Id = 3, Name = "Running Shoes", Category = "Fashion", Price = 120, Stock = 50, CreatedAt = start },
                new Product { Id = 4, Name = "Coffee Maker", Category = "Home", Price = 85, Stock = 30, CreatedAt = start }
            );

            modelBuilder.Entity<Order>().HasData(
                new Order { Id = 1, CustomerName = "Ahmad", TotalAmount = 1200, Status = "Completed", OrderDate = start.AddDays(1) },
                new Order { Id = 2, CustomerName = "Sami", TotalAmount = 1000, Status = "Completed", OrderDate = start.AddDays(2) },
                new Order { Id = 3, CustomerName = "Nour", TotalAmount = 205, Status = "Pending", OrderDate = start.AddDays(3) },
                new Order { Id = 4, CustomerName = "Layla", TotalAmount = 410, Status = "Completed", OrderDate = start.AddDays(4) },
                new Order { Id = 5, CustomerName = "Omar", TotalAmount = 360, Status = "Completed", OrderDate = start.AddDays(5) },
                new Order { Id = 6, CustomerName = "Sara", TotalAmount = 2000, Status = "Completed", OrderDate = start.AddDays(6) }
            );

            modelBuilder.Entity<OrderItem>().HasData(
                new OrderItem { Id = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 1200 },
                new OrderItem { Id = 2, OrderId = 2, ProductId = 2, Quantity = 1, UnitPrice = 1000 },
                new OrderItem { Id = 3, OrderId = 3, ProductId = 3, Quantity = 1, UnitPrice = 120 },
                new OrderItem { Id = 4, OrderId = 3, ProductId = 4, Quantity = 1, UnitPrice = 85 },
                new OrderItem { Id = 5, OrderId = 4, ProductId = 3, Quantity = 2, UnitPrice = 120 },
                new OrderItem { Id = 6, OrderId = 4, ProductId = 4, Quantity = 2, UnitPrice = 85 },
                new OrderItem { Id = 7, OrderId = 5, ProductId = 3, Quantity = 3, UnitPrice = 120 },
                new OrderItem { Id = 8, OrderId = 6, ProductId = 2, Quantity = 2, UnitPrice = 1000 }
            );
        }
    }
}
