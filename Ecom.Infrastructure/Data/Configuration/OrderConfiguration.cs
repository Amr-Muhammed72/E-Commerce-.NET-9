using Ecom.Core.Entites.Authentication;
using Ecom.Core.Entites.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecom.Infrastructure.Data.Configuration
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(x => x.BuyerEmail).IsRequired().HasMaxLength(256);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            builder.Property(x => x.PaymentMethod).HasConversion<string>().HasMaxLength(20);
            builder.Property(x => x.PaymentStatus).HasConversion<string>().HasMaxLength(20);
            builder.Property(x => x.PaymentReference).HasMaxLength(100);
            builder.Property(x => x.CouponCode).HasMaxLength(30);

            builder.Property(x => x.Subtotal).HasPrecision(18, 2);
            builder.Property(x => x.Discount).HasPrecision(18, 2);
            builder.Property(x => x.ShippingCost).HasPrecision(18, 2);
            builder.Property(x => x.Total).HasPrecision(18, 2);

            builder.Ignore(x => x.CanBeCancelled);
            builder.HasIndex(x => x.UserId);
            builder.HasIndex(x => x.Status);

            builder.OwnsOne(x => x.ShippingAddress, a =>
            {
                a.Property(p => p.FullName).HasMaxLength(100).IsRequired();
                a.Property(p => p.PhoneNumber).HasMaxLength(20).IsRequired();
                a.Property(p => p.Street).HasMaxLength(200).IsRequired();
                a.Property(p => p.City).HasMaxLength(100).IsRequired();
                a.Property(p => p.State).HasMaxLength(100);
                a.Property(p => p.PostalCode).HasMaxLength(20);
            });
            builder.Navigation(x => x.ShippingAddress).IsRequired();

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.DeliveryMethod)
                .WithMany()
                .HasForeignKey(x => x.DeliveryMethodId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Items)
                .WithOne(x => x.Order)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.Property(x => x.ProductName).IsRequired().HasMaxLength(150);
            builder.Property(x => x.PictureUrl).HasMaxLength(300);
            builder.Property(x => x.UnitPrice).HasPrecision(18, 2);
            builder.HasIndex(x => x.ProductId);
        }
    }
}
