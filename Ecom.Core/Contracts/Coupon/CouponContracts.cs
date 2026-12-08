using FluentValidation;

namespace Ecom.Core.Contracts.Coupon
{
    public record CouponRequest(
        string Code,
        int DiscountPercent,
        decimal? MaxDiscount,
        decimal MinOrderAmount,
        DateTime ExpiresAt,
        int? UsageLimit,
        bool IsActive = true);

    public record CouponResponse(
        int Id,
        string Code,
        int DiscountPercent,
        decimal? MaxDiscount,
        decimal MinOrderAmount,
        DateTime ExpiresAt,
        int? UsageLimit,
        int TimesUsed,
        bool IsActive);

    public record ApplyCouponRequest(string Code);

    public record CouponPreviewResponse(string Code, decimal Subtotal, decimal Discount, decimal TotalAfterDiscount);

    public class CouponRequestValidator : AbstractValidator<CouponRequest>
    {
        public CouponRequestValidator()
        {
            RuleFor(x => x.Code).NotEmpty().MaximumLength(30).Matches("^[A-Za-z0-9_-]+$");
            RuleFor(x => x.DiscountPercent).InclusiveBetween(1, 90);
            RuleFor(x => x.MaxDiscount).GreaterThan(0).When(x => x.MaxDiscount.HasValue);
            RuleFor(x => x.MinOrderAmount).GreaterThanOrEqualTo(0);
            RuleFor(x => x.ExpiresAt).GreaterThan(DateTime.UtcNow).WithMessage("Expiry date must be in the future.");
            RuleFor(x => x.UsageLimit).GreaterThan(0).When(x => x.UsageLimit.HasValue);
        }
    }

    public class ApplyCouponRequestValidator : AbstractValidator<ApplyCouponRequest>
    {
        public ApplyCouponRequestValidator()
        {
            RuleFor(x => x.Code).NotEmpty();
        }
    }
}
