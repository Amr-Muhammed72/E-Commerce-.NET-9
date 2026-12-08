using FluentValidation;

namespace Ecom.Core.Contracts.Cart
{
    public record AddToCartRequest(int ProductId, int Quantity = 1);

    public record UpdateCartItemRequest(int Quantity);

    public record CartItemResponse(
        int ProductId,
        string ProductName,
        string? PictureUrl,
        decimal UnitPrice,
        int Quantity,
        int Stock,
        decimal LineTotal);

    public record CartResponse(IReadOnlyList<CartItemResponse> Items, int TotalItems, decimal Subtotal);

    public class AddToCartRequestValidator : AbstractValidator<AddToCartRequest>
    {
        public AddToCartRequestValidator()
        {
            RuleFor(x => x.ProductId).GreaterThan(0);
            RuleFor(x => x.Quantity).InclusiveBetween(1, 100);
        }
    }

    public class UpdateCartItemRequestValidator : AbstractValidator<UpdateCartItemRequest>
    {
        public UpdateCartItemRequestValidator()
        {
            RuleFor(x => x.Quantity).InclusiveBetween(1, 100);
        }
    }
}
