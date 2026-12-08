using Ecom.Core.Abstractions;
using Ecom.Core.Contracts.Common;
using Ecom.Core.Contracts.Review;
using Ecom.Core.Entites;
using Ecom.Core.ErrorHandle;
using Ecom.Core.Repository_Contract;
using Ecom.Core.Service_Contract;
using Mapster;

namespace Ecom.Service.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReviewService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<PagedResponse<ReviewResponse>>> GetProductReviewsAsync(int productId, PagedRequest request)
        {
            if (!await _unitOfWork.Products.AnyAsync(p => p.Id == productId && p.IsActive))
                return ProductErrors.NotFound;

            var (items, total) = await _unitOfWork.Reviews.GetByProductAsync(productId, request);
            return Result.Success(PagedResponse<ReviewResponse>.Create(items.Adapt<List<ReviewResponse>>(), total, request));
        }

        public async Task<Result<ReviewResponse>> AddAsync(int productId, string userId, ReviewRequest request)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(productId);
            if (product is null || !product.IsActive)
                return ProductErrors.NotFound;

            if (!await _unitOfWork.Orders.HasReceivedProductAsync(userId, productId))
                return ReviewErrors.NotPurchased;

            if (await _unitOfWork.Reviews.AnyAsync(r => r.ProductId == productId && r.UserId == userId))
                return ReviewErrors.AlreadyReviewed;

            var review = new Review
            {
                ProductId = productId,
                UserId = userId,
                Rating = request.Rating,
                Comment = request.Comment
            };

            await _unitOfWork.Reviews.AddAsync(review);
            await _unitOfWork.CompleteAsync();
            await RefreshRatingAsync(product);

            var saved = await _unitOfWork.Reviews.FirstOrDefaultAsync(r => r.Id == review.Id, r => r.User);
            return Result.Success(saved!.Adapt<ReviewResponse>());
        }

        public async Task<Result> UpdateAsync(int productId, int id, string userId, ReviewRequest request)
        {
            var review = await _unitOfWork.Reviews.FirstOrDefaultAsync(r => r.Id == id && r.ProductId == productId, r => r.Product);
            if (review is null)
                return Result.Failure(ReviewErrors.NotFound);

            if (review.UserId != userId)
                return Result.Failure(ReviewErrors.Forbidden);

            review.Rating = request.Rating;
            review.Comment = request.Comment;
            await _unitOfWork.CompleteAsync();
            await RefreshRatingAsync(review.Product);

            return Result.Success();
        }

        public async Task<Result> DeleteAsync(int productId, int id, string userId, bool isAdmin)
        {
            var review = await _unitOfWork.Reviews.FirstOrDefaultAsync(r => r.Id == id && r.ProductId == productId, r => r.Product);
            if (review is null)
                return Result.Failure(ReviewErrors.NotFound);

            if (review.UserId != userId && !isAdmin)
                return Result.Failure(ReviewErrors.Forbidden);

            _unitOfWork.Reviews.Delete(review);
            await _unitOfWork.CompleteAsync();
            await RefreshRatingAsync(review.Product);

            return Result.Success();
        }

        private async Task RefreshRatingAsync(Product product)
        {
            var (average, count) = await _unitOfWork.Reviews.GetRatingStatsAsync(product.Id);
            product.AverageRating = average;
            product.ReviewsCount = count;
            await _unitOfWork.CompleteAsync();
        }
    }
}
