using FluentValidation;

namespace Ecom.Core.Contracts.Delivery
{
    public record DeliveryMethodRequest(string Name, string Description, string DeliveryTime, decimal Price);

    public record DeliveryMethodResponse(int Id, string Name, string Description, string DeliveryTime, decimal Price);

    public class DeliveryMethodRequestValidator : AbstractValidator<DeliveryMethodRequest>
    {
        public DeliveryMethodRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Description).NotEmpty().MaximumLength(250);
            RuleFor(x => x.DeliveryTime).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        }
    }
}
