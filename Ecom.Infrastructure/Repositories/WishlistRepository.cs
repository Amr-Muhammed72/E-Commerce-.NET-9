using Ecom.Core.Entities;
using Ecom.Core.Interfaces.Repositories;
using Ecom.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Infrastructure.Repositories
{
    public class WishlistRepository : GenericRepository<WishlistItem>, IWishlistRepository
    {
        public WishlistRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IReadOnlyList<WishlistItem>> GetByUserAsync(string userId)
        {
            return await _context.WishlistItems.AsNoTracking()
                .Where(w => w.UserId == userId)
                .Include(w => w.Product)
                    .ThenInclude(p => p.Photos)
                .OrderByDescending(w => w.CreatedAt)
                .ToListAsync();
        }
    }
}
