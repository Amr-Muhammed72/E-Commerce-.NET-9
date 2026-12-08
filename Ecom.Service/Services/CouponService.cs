using Ecom.Core.Abstractions;
using Ecom.Core.Contracts.Coupon;
using Ecom.Core.Entites;
using Ecom.Core.ErrorHandle;
using Ecom.Core.Repository_Contract;
using Ecom.Core.Service_Contract;
using Mapster;

namespace Ecom.Service.Services
{
    public class CouponService : ICouponService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CouponService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<CouponResponse>> GetAllAsync()
        {
            var coupons = await _unitOfWork.Coupons.GetAllAsync();
            return coupons.OrderByDescending(c => c.CreatedAt).Adapt<List<CouponResponse>>();
        }

        public async Task<Result<CouponResponse>> GetByIdAsync(int id)
        {
            var coupon = await _unitOfWork.Coupons.GetByIdAsync(id);
            return coupon is null ? CouponErrors.NotFound : Result.Success(coupon.Adapt<CouponResponse>());
        }

        public async Task<Result<CouponResponse>> AddAsync(CouponRequest request)
        {
            var code = request.Code.Trim().ToUpperInvariant();
            if (await _unitOfWork.Coupons.AnyAsync(c => c.Code == code))
                return CouponErrors.Duplicated;

            var coupon = request.Adapt<Coupon>();
            coupon.Code = code;

            await _unitOfWork.Coupons.AddAsync(coupon);
            await _unitOfWork.CompleteAsync();

            return Result.Success(coupon.Adapt<CouponResponse>());
        }

        public async Task<Result> UpdateAsync(int id, CouponRequest request)
        {
            var coupon = await _unitOfWork.Coupons.GetByIdAsync(id);
            if (coupon is null)
                return Result.Failure(CouponErrors.NotFound);

            var code = request.Code.Trim().ToUpperInvariant();
            if (await _unitOfWork.Coupons.AnyAsync(c => c.Code == code && c.Id != id))
                return Result.Failure(CouponErrors.Duplicated);

            request.Adapt(coupon);
            coupon.Code = code;
            await _unitOfWork.CompleteAsync();

            return Result.Success();
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var coupon = await _unitOfWork.Coupons.GetByIdAsync(id);
            if (coupon is null)
                return Result.Failure(CouponErrors.NotFound);

            _unitOfWork.Coupons.Delete(coupon);
            await _unitOfWork.CompleteAsync();

            return Result.Success();
        }

        public async Task<Result<CouponPreviewResponse>> PreviewAsync(string userId, ApplyCouponRequest request)
        {
            var cart = await _unitOfWork.Carts.GetByUserIdAsync(userId);
            if (cart is null || cart.Items.Count == 0)
                return CartErrors.Empty;

            var subtotal = cart.Items.Sum(i => i.Product.Price * i.Quantity);

            var result = await ValidateAsync(_unitOfWork, request.Code, subtotal);
            if (result.IsFailure)
                return result.Error;

            var discount = result.Value.CalculateDiscount(subtotal);
            return Result.Success(new CouponPreviewResponse(result.Value.Code, subtotal, discount, subtotal - discount));
        }

        internal static async Task<Result<Coupon>> ValidateAsync(IUnitOfWork unitOfWork, string code, decimal subtotal)
        {
            var normalized = code.Trim().ToUpperInvariant();
            var coupon = await unitOfWork.Coupons.FirstOrDefaultAsync(c => c.Code == normalized);

            if (coupon is null || !coupon.IsValid)
                return CouponErrors.Invalid;

            if (subtotal < coupon.MinOrderAmount)
                return CouponErrors.MinAmount;

            return Result.Success(coupon);
        }
    }
}
