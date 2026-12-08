using Ecom.Core.Contracts.Coupon;
using Ecom.Core.Abstractions;

namespace Ecom.Core.Service_Contract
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
