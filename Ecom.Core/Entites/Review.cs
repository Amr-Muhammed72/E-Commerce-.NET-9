using Ecom.Core.Entites.Authentication;

namespace Ecom.Core.Entites
{
    public class Review : BaseEntity
    {
        public int Rating { get; set; }
        public string? Comment { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; } = default!;

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = default!;
    }
}
