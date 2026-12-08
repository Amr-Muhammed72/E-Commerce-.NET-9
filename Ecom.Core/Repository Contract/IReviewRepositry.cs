using Ecom.Core.Contracts.Common;
using Ecom.Core.Entites;

namespace Ecom.Core.Repository_Contract
{
    public interface IReviewRepositry : IGenericRepositry<Review>
    {
        Task<(IReadOnlyList<Review> Items, int TotalCount)> GetByProductAsync(int productId, PagedRequest request);
        Task<(double Average, int Count)> GetRatingStatsAsync(int productId);
    }
}
