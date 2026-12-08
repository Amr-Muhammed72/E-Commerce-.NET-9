using Ecom.Core.Entites;
using Ecom.Core.Repository_Contract;
using Ecom.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Infrastructure.Repositries
{
    public class WishlistRepositry : GenericRepositry<WishlistItem>, IWishlistRepositry
    {
        public WishlistRepositry(ApplicationDbContext context) : base(context)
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
