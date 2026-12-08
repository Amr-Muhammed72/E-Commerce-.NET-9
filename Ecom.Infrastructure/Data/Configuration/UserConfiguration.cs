using Ecom.Core.Entites.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecom.Infrastructure.Data.Configuration
{
    public class UserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.Property(x => x.FirstName).HasMaxLength(50);
            builder.Property(x => x.LastName).HasMaxLength(50);
            builder.Property(x => x.Gender).HasMaxLength(10);
            builder.Property(x => x.ProfilePic).HasMaxLength(300);

            builder.OwnsMany(x => x.RefreshTokens, rt =>
            {
                rt.ToTable("RefreshTokens");
                rt.WithOwner().HasForeignKey("UserId");
                rt.Property(x => x.Token).HasMaxLength(200);
            });
        }
    }
}
