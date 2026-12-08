using Ecom.Core.Contracts.Common;
using Ecom.Core.Entities.Orders;

namespace Ecom.Core.Contracts.Order
{
    public record CreateOrderRequest(int AddressId, int DeliveryMethodId, PaymentMethod PaymentMethod, string? CouponCode);

    public record UpdateOrderStatusRequest(OrderStatus Status);

    public record PayOrderRequest(string CardHolder, string CardNumber, int ExpiryMonth, int ExpiryYear, string Cvv);

    public record ShippingAddressResponse(string FullName, string PhoneNumber, string Street, string City, string? State, string? PostalCode);

    public record OrderItemResponse(int ProductId, string ProductName, string? PictureUrl, decimal UnitPrice, int Quantity, decimal LineTotal);

    public record OrderResponse(
        int Id,
        string BuyerEmail,
        OrderStatus Status,
        PaymentMethod PaymentMethod,
        PaymentStatus PaymentStatus,
        ShippingAddressResponse ShippingAddress,
        string DeliveryMethod,
        string? CouponCode,
        decimal Subtotal,
        decimal Discount,
        decimal ShippingCost,
        decimal Total,
        DateTime CreatedAt,
        DateTime? UpdatedAt,
        List<OrderItemResponse> Items);

    public record OrderSummaryResponse(
        int Id,
        string BuyerEmail,
        OrderStatus Status,
        PaymentStatus PaymentStatus,
        decimal Total,
        int ItemsCount,
        DateTime CreatedAt);

    public class OrderQuery : PagedRequest
    {
        public OrderStatus? Status { get; init; }
    }
}
