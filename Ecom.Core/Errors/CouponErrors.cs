using Microsoft.AspNetCore.Http;

namespace Ecom.Core.Errors
{
    public static class CouponErrors
    {
        public static readonly Error NotFound = new("Coupon.NotFound", "Coupon not found.", StatusCodes.Status404NotFound);
        public static readonly Error Invalid = new("Coupon.Invalid", "Coupon is invalid or expired.", StatusCodes.Status400BadRequest);
        public static readonly Error MinAmount = new("Coupon.MinAmount", "Order total does not reach the coupon minimum amount.", StatusCodes.Status400BadRequest);
        public static readonly Error Duplicated = new("Coupon.Duplicated", "Coupon code already exists.", StatusCodes.Status409Conflict);
    }
}
