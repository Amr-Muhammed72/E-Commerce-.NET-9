using Ecom.Core.Entites;

namespace Ecom.Core.Repository_Contract
{
    public interface IUnitOfWork : IDisposable
    {
        IProductRepositry Products { get; }
        IPhotoRepositry Photos { get; }
        ICategoryRepositry Categories { get; }
        ICartRepositry Carts { get; }
        IOrderRepositry Orders { get; }
        IReviewRepositry Reviews { get; }
        IWishlistRepositry Wishlist { get; }
        IGenericRepositry<Address> Addresses { get; }
        IGenericRepositry<DeliveryMethod> DeliveryMethods { get; }
        IGenericRepositry<Coupon> Coupons { get; }

        Task<int> CompleteAsync(CancellationToken cancellationToken = default);
    }
}
