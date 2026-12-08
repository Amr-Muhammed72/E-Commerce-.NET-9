using Ecom.Core.Entites;
using Ecom.Core.Repository_Contract;
using Ecom.Infrastructure.Data;

namespace Ecom.Infrastructure.Repositries
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        private IProductRepositry? _products;
        private IPhotoRepositry? _photos;
        private ICategoryRepositry? _categories;
        private ICartRepositry? _carts;
        private IOrderRepositry? _orders;
        private IReviewRepositry? _reviews;
        private IWishlistRepositry? _wishlist;
        private IGenericRepositry<Address>? _addresses;
        private IGenericRepositry<DeliveryMethod>? _deliveryMethods;
        private IGenericRepositry<Coupon>? _coupons;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IProductRepositry Products => _products ??= new ProductRepositry(_context);
        public IPhotoRepositry Photos => _photos ??= new PhotoRepositry(_context);
        public ICategoryRepositry Categories => _categories ??= new CategoryRepositry(_context);
        public ICartRepositry Carts => _carts ??= new CartRepositry(_context);
        public IOrderRepositry Orders => _orders ??= new OrderRepositry(_context);
        public IReviewRepositry Reviews => _reviews ??= new ReviewRepositry(_context);
        public IWishlistRepositry Wishlist => _wishlist ??= new WishlistRepositry(_context);
        public IGenericRepositry<Address> Addresses => _addresses ??= new GenericRepositry<Address>(_context);
        public IGenericRepositry<DeliveryMethod> DeliveryMethods => _deliveryMethods ??= new GenericRepositry<DeliveryMethod>(_context);
        public IGenericRepositry<Coupon> Coupons => _coupons ??= new GenericRepositry<Coupon>(_context);

        public Task<int> CompleteAsync(CancellationToken cancellationToken = default) =>
            _context.SaveChangesAsync(cancellationToken);

        public void Dispose() => _context.Dispose();
    }
}
