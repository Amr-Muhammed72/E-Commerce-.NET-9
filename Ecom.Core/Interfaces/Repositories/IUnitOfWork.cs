using Ecom.Core.Entities;

namespace Ecom.Core.Interfaces.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IProductRepository Products { get; }
        IPhotoRepository Photos { get; }
        ICategoryRepository Categories { get; }
        ICartRepository Carts { get; }
        IOrderRepository Orders { get; }
        IReviewRepository Reviews { get; }
        IWishlistRepository Wishlist { get; }
        IUserRepository Users { get; }
        IGenericRepository<Address> Addresses { get; }
        IGenericRepository<DeliveryMethod> DeliveryMethods { get; }
        IGenericRepository<Coupon> Coupons { get; }

        Task<int> CompleteAsync(CancellationToken cancellationToken = default);
    }
}
