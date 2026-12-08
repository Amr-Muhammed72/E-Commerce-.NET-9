using Ecom.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecom.Infrastructure.Data.Configurations
{
    public class CouponConfiguration : IEntityTypeConfiguration<Coupon>
    {
        public void Configure(EntityTypeBuilder<Coupon> builder)
        {
            builder.Property(x => x.Code).IsRequired().HasMaxLength(30);
            builder.HasIndex(x => x.Code).IsUnique();
            builder.Property(x => x.MaxDiscount).HasPrecision(18, 2);
            builder.Property(x => x.MinOrderAmount).HasPrecision(18, 2);
            builder.Ignore(x => x.IsValid);
        }
    }
}
