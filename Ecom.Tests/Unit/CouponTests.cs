using Ecom.Core.Entities;

namespace Ecom.Tests.Unit
{
    public class CouponTests
    {
        [Fact]
        public void CalculateDiscount_UsesPercent()
        {
            var coupon = new Coupon { DiscountPercent = 10 };

            Assert.Equal(25m, coupon.CalculateDiscount(250));
        }

        [Fact]
        public void CalculateDiscount_IsCappedByMaxDiscount()
        {
            var coupon = new Coupon { DiscountPercent = 50, MaxDiscount = 100 };

            Assert.Equal(100m, coupon.CalculateDiscount(1000));
        }

        [Fact]
        public void IsValid_FalseWhenExpired()
        {
            var coupon = new Coupon { ExpiresAt = DateTime.UtcNow.AddMinutes(-1) };

            Assert.False(coupon.IsValid);
        }

        [Fact]
        public void IsValid_FalseWhenUsageLimitReached()
        {
            var coupon = new Coupon { ExpiresAt = DateTime.UtcNow.AddDays(1), UsageLimit = 3, TimesUsed = 3 };

            Assert.False(coupon.IsValid);
        }

        [Fact]
        public void IsValid_TrueForActiveCoupon()
        {
            var coupon = new Coupon { ExpiresAt = DateTime.UtcNow.AddDays(1), UsageLimit = 3, TimesUsed = 1 };

            Assert.True(coupon.IsValid);
        }
    }
}
