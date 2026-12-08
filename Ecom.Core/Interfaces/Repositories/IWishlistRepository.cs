using Ecom.Core.Entities;

namespace Ecom.Core.Interfaces.Repositories
{
    public interface IWishlistRepository : IGenericRepository<WishlistItem>
    {
        Task<IReadOnlyList<WishlistItem>> GetByUserAsync(string userId);
    }
}
