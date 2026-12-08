using Ecom.Core.Contracts.Dashboard;
using Ecom.Core.Contracts.Order;
using Ecom.Core.Entities.Orders;
using Ecom.Core.Interfaces.Repositories;
using Ecom.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Infrastructure.Repositories
{
    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<(IReadOnlyList<Order> Items, int TotalCount)> GetPagedAsync(OrderQuery query, string? userId = null)
        {
            var orders = _context.Orders.AsNoTracking();

            if (userId is not null)
                orders = orders.Where(o => o.UserId == userId);

            if (query.Status.HasValue)
                orders = orders.Where(o => o.Status == query.Status);

            var total = await orders.CountAsync();

            var items = await orders
                .OrderByDescending(o => o.CreatedAt)
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .Include(o => o.Items)
                .AsSplitQuery()
                .ToListAsync();

            return (items, total);
        }

        public Task<Order?> GetDetailsAsync(int id, string? userId = null)
        {
            return _context.Orders
                .Include(o => o.Items)
                .Include(o => o.DeliveryMethod)
                .FirstOrDefaultAsync(o => o.Id == id && (userId == null || o.UserId == userId));
        }

        public Task<bool> HasReceivedProductAsync(string userId, int productId)
        {
            return _context.Orders.AnyAsync(o =>
                o.UserId == userId &&
                o.Status == OrderStatus.Delivered &&
                o.Items.Any(i => i.ProductId == productId));
        }

        public async Task<decimal> GetRevenueAsync()
        {
            return await _context.Orders
                .Where(o => o.PaymentStatus == PaymentStatus.Paid)
                .SumAsync(o => (decimal?)o.Total) ?? 0;
        }

        public async Task<Dictionary<string, int>> CountByStatusAsync()
        {
            var counts = await _context.Orders
                .GroupBy(o => o.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            return Enum.GetValues<OrderStatus>()
                .ToDictionary(s => s.ToString(), s => counts.FirstOrDefault(c => c.Status == s)?.Count ?? 0);
        }

        public async Task<IReadOnlyList<TopProductResponse>> GetTopProductsAsync(int take)
        {
            var top = await _context.OrderItems
                .Where(i => i.Order.Status != OrderStatus.Cancelled)
                .GroupBy(i => i.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    Name = g.Max(i => i.ProductName),
                    Quantity = g.Sum(i => i.Quantity),
                    Revenue = g.Sum(i => i.UnitPrice * i.Quantity)
                })
                .OrderByDescending(x => x.Quantity)
                .Take(take)
                .ToListAsync();

            return top.Select(x => new TopProductResponse(x.ProductId, x.Name!, x.Quantity, x.Revenue)).ToList();
        }

        public async Task<IReadOnlyList<MonthlySalesResponse>> GetMonthlySalesAsync(int months)
        {
            var now = DateTime.UtcNow;
            var from = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(-(months - 1));

            var data = await _context.Orders
                .Where(o => o.CreatedAt >= from && o.Status != OrderStatus.Cancelled)
                .GroupBy(o => new { o.CreatedAt.Year, o.CreatedAt.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Orders = g.Count(), Revenue = g.Sum(o => o.Total) })
                .ToListAsync();

            return Enumerable.Range(0, months)
                .Select(i => from.AddMonths(i))
                .Select(d =>
                {
                    var m = data.FirstOrDefault(x => x.Year == d.Year && x.Month == d.Month);
                    return new MonthlySalesResponse(d.Year, d.Month, m?.Orders ?? 0, m?.Revenue ?? 0);
                })
                .ToList();
        }
    }
}
