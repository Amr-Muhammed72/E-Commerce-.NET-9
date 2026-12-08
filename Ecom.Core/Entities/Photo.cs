namespace Ecom.Core.Entities
{
    public class Photo
    {
        public int Id { get; set; }
        public string ImageName { get; set; } = string.Empty;

        public int ProductId { get; set; }
        public Product Product { get; set; } = default!;
    }
}
