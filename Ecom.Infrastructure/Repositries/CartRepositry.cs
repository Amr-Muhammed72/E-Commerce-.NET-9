using Ecom.Core.Entites;
using Ecom.Core.Repository_Contract;
using Ecom.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Infrastructure.Repositries
{
    public class CartRepositry : GenericRepositry<Cart>, ICartRepositry
    {
        public CartRepositry(ApplicationDbContext context) : base(context)
        {
        }

        public Task<Cart?> GetByUserIdAsync(string userId)
        {
            return _context.Carts
                .Include(c => c.Items)
                    .ThenInclude(i => i.Product)
                        .ThenInclude(p => p.Photos)
                .AsSplitQuery()
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }
    }
}
