using Ecom.Core.Entities;
using Ecom.Core.Interfaces.Repositories;
using Ecom.Infrastructure.Data;

namespace Ecom.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        private IProductRepository? _products;
        private IPhotoRepository? _photos;
        private ICategoryRepository? _categories;
        private ICartRepository? _carts;
        private IOrderRepository? _orders;
        private IReviewRepository? _reviews;
        private IWishlistRepository? _wishlist;
        private IUserRepository? _users;
        private IGenericRepository<Address>? _addresses;
        private IGenericRepository<DeliveryMethod>? _deliveryMethods;
        private IGenericRepository<Coupon>? _coupons;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IProductRepository Products => _products ??= new ProductRepository(_context);
        public IPhotoRepository Photos => _photos ??= new PhotoRepository(_context);
        public ICategoryRepository Categories => _categories ??= new CategoryRepository(_context);
        public ICartRepository Carts => _carts ??= new CartRepository(_context);
        public IOrderRepository Orders => _orders ??= new OrderRepository(_context);
        public IReviewRepository Reviews => _reviews ??= new ReviewRepository(_context);
        public IWishlistRepository Wishlist => _wishlist ??= new WishlistRepository(_context);
        public IUserRepository Users => _users ??= new UserRepository(_context);
        public IGenericRepository<Address> Addresses => _addresses ??= new GenericRepository<Address>(_context);
        public IGenericRepository<DeliveryMethod> DeliveryMethods => _deliveryMethods ??= new GenericRepository<DeliveryMethod>(_context);
        public IGenericRepository<Coupon> Coupons => _coupons ??= new GenericRepository<Coupon>(_context);

        public Task<int> CompleteAsync(CancellationToken cancellationToken = default) =>
            _context.SaveChangesAsync(cancellationToken);

        public void Dispose() => _context.Dispose();
    }
}
