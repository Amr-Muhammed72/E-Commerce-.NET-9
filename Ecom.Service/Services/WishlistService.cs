using Ecom.Core.Abstractions;
using Ecom.Core.Contracts.Wishlist;
using Ecom.Core.Entites;
using Ecom.Core.ErrorHandle;
using Ecom.Core.Repository_Contract;
using Ecom.Core.Service_Contract;
using Mapster;

namespace Ecom.Service.Services
{
    public class WishlistService : IWishlistService
    {
        private readonly IUnitOfWork _unitOfWork;

        public WishlistService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<WishlistItemResponse>> GetAsync(string userId)
        {
            var items = await _unitOfWork.Wishlist.GetByUserAsync(userId);
            return items.Adapt<List<WishlistItemResponse>>();
        }

        public async Task<Result> AddAsync(string userId, int productId)
        {
            if (!await _unitOfWork.Products.AnyAsync(p => p.Id == productId && p.IsActive))
                return Result.Failure(ProductErrors.NotFound);

            if (await _unitOfWork.Wishlist.AnyAsync(w => w.UserId == userId && w.ProductId == productId))
                return Result.Failure(WishlistErrors.AlreadyExists);

            await _unitOfWork.Wishlist.AddAsync(new WishlistItem { UserId = userId, ProductId = productId });
            await _unitOfWork.CompleteAsync();

            return Result.Success();
        }

        public async Task<Result> RemoveAsync(string userId, int productId)
        {
            var item = await _unitOfWork.Wishlist.FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);
            if (item is null)
                return Result.Failure(WishlistErrors.NotFound);

            _unitOfWork.Wishlist.Delete(item);
            await _unitOfWork.CompleteAsync();

            return Result.Success();
        }
    }
}
