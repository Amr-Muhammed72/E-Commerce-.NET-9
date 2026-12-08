namespace Ecom.Core.Entities
{
    public class Cart : BaseEntity
    {
        public string UserId { get; set; } = string.Empty;
        public List<CartItem> Items { get; set; } = [];
    }

    public class CartItem
    {
        public int Id { get; set; }
        public int Quantity { get; set; }

        public int CartId { get; set; }
        public Cart Cart { get; set; } = default!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = default!;
    }
}
