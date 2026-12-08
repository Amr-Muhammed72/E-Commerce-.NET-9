using FluentValidation;

namespace Ecom.Core.Contracts.Order
{
    public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
    {
        public CreateOrderRequestValidator()
        {
            RuleFor(x => x.AddressId).GreaterThan(0);
            RuleFor(x => x.DeliveryMethodId).GreaterThan(0);
            RuleFor(x => x.PaymentMethod).IsInEnum();
        }
    }

    public class UpdateOrderStatusRequestValidator : AbstractValidator<UpdateOrderStatusRequest>
    {
        public UpdateOrderStatusRequestValidator()
        {
            RuleFor(x => x.Status).IsInEnum();
        }
    }

    public class PayOrderRequestValidator : AbstractValidator<PayOrderRequest>
    {
        public PayOrderRequestValidator()
        {
            RuleFor(x => x.CardHolder).NotEmpty().MaximumLength(100);
            RuleFor(x => x.CardNumber).NotEmpty().Matches("^[0-9]{16}$").WithMessage("Card number must be 16 digits.");
            RuleFor(x => x.ExpiryMonth).InclusiveBetween(1, 12);
            RuleFor(x => x.ExpiryYear).GreaterThanOrEqualTo(DateTime.UtcNow.Year);
            RuleFor(x => x).Must(x => new DateTime(x.ExpiryYear, Math.Clamp(x.ExpiryMonth, 1, 12), 1).AddMonths(1) > DateTime.UtcNow)
                .WithName("Expiry").WithMessage("Card is expired.")
                .When(x => x.ExpiryYear >= DateTime.UtcNow.Year && x.ExpiryYear < 10000);
            RuleFor(x => x.Cvv).NotEmpty().Matches("^[0-9]{3,4}$");
        }
    }
}
