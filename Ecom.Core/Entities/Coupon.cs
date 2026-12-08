namespace Ecom.Core.Entities
{
    public class Coupon : BaseEntity
    {
        public string Code { get; set; } = string.Empty;
        public int DiscountPercent { get; set; }
        public decimal? MaxDiscount { get; set; }
        public decimal MinOrderAmount { get; set; }
        public DateTime ExpiresAt { get; set; }
        public int? UsageLimit { get; set; }
        public int TimesUsed { get; set; }
        public bool IsActive { get; set; } = true;

        public bool IsValid => IsActive && ExpiresAt > DateTime.UtcNow && (UsageLimit is null || TimesUsed < UsageLimit);

        public decimal CalculateDiscount(decimal subtotal)
        {
            var discount = Math.Round(subtotal * DiscountPercent / 100m, 2);
            return MaxDiscount.HasValue ? Math.Min(discount, MaxDiscount.Value) : discount;
        }
    }
}
