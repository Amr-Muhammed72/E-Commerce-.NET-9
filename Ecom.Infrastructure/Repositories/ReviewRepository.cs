using Ecom.Core.Contracts.Common;
using Ecom.Core.Entities;
using Ecom.Core.Interfaces.Repositories;
using Ecom.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Infrastructure.Repositories
{
    public class ReviewRepository : GenericRepository<Review>, IReviewRepository
    {
        public ReviewRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<(IReadOnlyList<Review> Items, int TotalCount)> GetByProductAsync(int productId, PagedRequest request)
        {
            var query = _context.Reviews.AsNoTracking().Where(r => r.ProductId == productId);
            var total = await query.CountAsync();

            var items = await query
                .OrderByDescending(r => r.CreatedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Include(r => r.User)
                .ToListAsync();

            return (items, total);
        }

        public async Task<(double Average, int Count)> GetRatingStatsAsync(int productId)
        {
            var stats = await _context.Reviews
                .Where(r => r.ProductId == productId)
                .GroupBy(r => r.ProductId)
                .Select(g => new { Average = g.Average(r => (double)r.Rating), Count = g.Count() })
                .FirstOrDefaultAsync();

            return stats is null ? (0, 0) : (Math.Round(stats.Average, 1), stats.Count);
        }
    }
}
