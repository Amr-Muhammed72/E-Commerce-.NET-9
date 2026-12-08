using Ecom.Core.Entities.Identity;

namespace Ecom.Core.Entities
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
