using Ecom.Core.Entites;

namespace Ecom.Core.Repository_Contract
{
    public interface IWishlistRepositry : IGenericRepositry<WishlistItem>
    {
        Task<IReadOnlyList<WishlistItem>> GetByUserAsync(string userId);
    }
}
