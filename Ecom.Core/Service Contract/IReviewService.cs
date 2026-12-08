using Ecom.Core.Contracts.Common;
using Ecom.Core.Contracts.Review;
using Ecom.Core.Abstractions;

namespace Ecom.Core.Service_Contract
{
    public interface IReviewService
    {
        Task<Result<PagedResponse<ReviewResponse>>> GetProductReviewsAsync(int productId, PagedRequest request);
        Task<Result<ReviewResponse>> AddAsync(int productId, string userId, ReviewRequest request);
        Task<Result> UpdateAsync(int productId, int id, string userId, ReviewRequest request);
        Task<Result> DeleteAsync(int productId, int id, string userId, bool isAdmin);
    }
}
