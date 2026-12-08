using Ecom.Core.Contracts.Wishlist;
using Ecom.Core.Common;

namespace Ecom.Core.Interfaces.Services
{
    public interface IWishlistService
    {
        Task<IReadOnlyList<WishlistItemResponse>> GetAsync(string userId);
        Task<Result> AddAsync(string userId, int productId);
        Task<Result> RemoveAsync(string userId, int productId);
    }
}
