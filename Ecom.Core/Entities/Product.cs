namespace Ecom.Core.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public int Stock { get; set; }
        public bool IsActive { get; set; } = true;
        public double AverageRating { get; set; }
        public int ReviewsCount { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public byte[] RowVersion { get; set; } = [];

        public int CategoryId { get; set; }
        public Category Category { get; set; } = default!;

        public List<Photo> Photos { get; set; } = [];
        public ICollection<Review> Reviews { get; set; } = new HashSet<Review>();
    }
}
