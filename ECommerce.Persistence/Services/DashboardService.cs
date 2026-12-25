using ECommerce.Application.DTOs;
using ECommerce.Application.Interfaces;
using ECommerce.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Persistence.Services
{
    public class DashboardService : IDashboardService
    {
        private const string CompletedStatus = "Completed";
        private const int LowStockLimit = 20;
        private const int TopProductsCount = 5;

        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            var topProducts = await _context.OrderItems
                .Where(i => i.Order.Status == CompletedStatus)
                .GroupBy(i => i.Product.Name)
                .Select(g => new { Name = g.Key, UnitsSold = g.Sum(i => i.Quantity) })
                .OrderByDescending(p => p.UnitsSold)
                .ThenBy(p => p.Name)
                .Take(TopProductsCount)
                .ToListAsync();

            return new DashboardStatsDto
            {
                TotalSales = await _context.Orders
                    .Where(o => o.Status == CompletedStatus)
                    .SumAsync(o => o.TotalAmount),
                TotalOrders = await _context.Orders.CountAsync(),
                LowStockProducts = await _context.Products.CountAsync(p => p.Stock < LowStockLimit),
                TopProductNames = topProducts.Select(p => p.Name).ToList(),
                TopProductSalesCount = topProducts.Select(p => p.UnitsSold).ToList()
            };
        }
    }
}
