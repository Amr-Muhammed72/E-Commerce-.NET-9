namespace Ecom.Core.Entities.Orders
{
    public class Order : BaseEntity
    {
        public string UserId { get; set; } = string.Empty;
        public string BuyerEmail { get; set; } = string.Empty;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public PaymentMethod PaymentMethod { get; set; }
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
        public string? PaymentReference { get; set; }
        public ShippingAddress ShippingAddress { get; set; } = default!;

        public int DeliveryMethodId { get; set; }
        public DeliveryMethod DeliveryMethod { get; set; } = default!;

        public string? CouponCode { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }
        public decimal ShippingCost { get; set; }
        public decimal Total { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public List<OrderItem> Items { get; set; } = [];

        public bool CanBeCancelled => Status is OrderStatus.Pending or OrderStatus.Processing;
    }
}
