using Ecom.Core.Contracts.Common;
using Ecom.Core.Entities;

namespace Ecom.Core.Interfaces.Repositories
{
    public interface IReviewRepository : IGenericRepository<Review>
    {
        Task<(IReadOnlyList<Review> Items, int TotalCount)> GetByProductAsync(int productId, PagedRequest request);
        Task<(double Average, int Count)> GetRatingStatsAsync(int productId);
    }
}
