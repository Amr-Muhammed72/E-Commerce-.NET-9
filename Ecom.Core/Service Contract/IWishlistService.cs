using Ecom.Core.Contracts.Wishlist;
using Ecom.Core.Abstractions;

namespace Ecom.Core.Service_Contract
{
    public interface IWishlistService
    {
        Task<IReadOnlyList<WishlistItemResponse>> GetAsync(string userId);
        Task<Result> AddAsync(string userId, int productId);
        Task<Result> RemoveAsync(string userId, int productId);
    }
}
