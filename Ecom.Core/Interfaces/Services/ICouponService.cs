using Ecom.Core.Contracts.Coupon;
using Ecom.Core.Common;

namespace Ecom.Core.Interfaces.Services
{
    public interface ICouponService
    {
        Task<IReadOnlyList<CouponResponse>> GetAllAsync();
        Task<Result<CouponResponse>> GetByIdAsync(int id);
        Task<Result<CouponResponse>> AddAsync(CouponRequest request);
        Task<Result> UpdateAsync(int id, CouponRequest request);
        Task<Result> DeleteAsync(int id);
        Task<Result<CouponPreviewResponse>> PreviewAsync(string userId, ApplyCouponRequest request);
    }
}
