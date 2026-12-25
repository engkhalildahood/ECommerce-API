using ECommerce.Application.DTOs;
using ECommerce.Domain.Entities;
using ECommerce.Persistence.Data;
using ECommerce.Persistence.Services;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Tests
{
    public class DashboardServiceTests
    {
        // Every test gets its own empty database, so tests cannot affect each other.
        private static ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        private static Order NewOrder(string status, Product product, int quantity)
        {
            return new Order
            {
                CustomerName = "Test customer",
                Status = status,
                TotalAmount = product.Price * quantity,
                Items = { new OrderItem { Product = product, Quantity = quantity, UnitPrice = product.Price } }
            };
        }

        private static async Task<DashboardStatsDto> GetStatsAsync(ApplicationDbContext context)
        {
            await context.SaveChangesAsync();
            return await new DashboardService(context).GetDashboardStatsAsync();
        }

        [Fact]
        public async Task Stats_AreZero_WhenDatabaseIsEmpty()
        {
            using var context = CreateContext();

            var stats = await GetStatsAsync(context);

            Assert.Equal(0, stats.TotalSales);
            Assert.Equal(0, stats.TotalOrders);
            Assert.Empty(stats.TopProductNames);
        }

        [Fact]
        public async Task TotalSales_IncludesOnlyCompletedOrders()
        {
            using var context = CreateContext();
            var product = new Product { Name = "Mouse", Price = 10, Stock = 100 };
            context.Orders.AddRange(
                NewOrder("Completed", product, 3),
                NewOrder("Pending", product, 5),
                NewOrder("Cancelled", product, 7));

            var stats = await GetStatsAsync(context);

            Assert.Equal(30, stats.TotalSales);
            Assert.Equal(3, stats.TotalOrders);
        }

        [Fact]
        public async Task LowStock_CountsProductsBelow20Units()
        {
            using var context = CreateContext();
            context.Products.AddRange(
                new Product { Name = "Below limit", Stock = 19 },
                new Product { Name = "At limit", Stock = 20 });

            var stats = await GetStatsAsync(context);

            Assert.Equal(1, stats.LowStockProducts);
        }

        [Fact]
        public async Task TopProducts_AreOrderedByUnitsSold_InCompletedOrders()
        {
            using var context = CreateContext();
            var mouse = new Product { Name = "Mouse", Price = 10, Stock = 100 };
            var keyboard = new Product { Name = "Keyboard", Price = 30, Stock = 100 };
            context.Orders.AddRange(
                NewOrder("Completed", mouse, 2),
                NewOrder("Completed", keyboard, 1),
                NewOrder("Completed", keyboard, 4),
                NewOrder("Pending", mouse, 50));

            var stats = await GetStatsAsync(context);

            Assert.Equal(new[] { "Keyboard", "Mouse" }, stats.TopProductNames);
            Assert.Equal(new[] { 5, 2 }, stats.TopProductSalesCount);
        }

        [Fact]
        public async Task SampleOrders_HaveTotalsThatMatchTheirItems()
        {
            using var context = CreateContext();
            await context.Database.EnsureCreatedAsync();

            var orders = await context.Orders.Include(o => o.Items).ToListAsync();

            Assert.NotEmpty(orders);
            Assert.All(orders, o => Assert.Equal(o.TotalAmount, o.Items.Sum(i => i.Quantity * i.UnitPrice)));
        }
    }
}
