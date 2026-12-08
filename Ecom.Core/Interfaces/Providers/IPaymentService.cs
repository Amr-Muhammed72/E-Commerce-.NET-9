namespace Ecom.Core.Interfaces.Providers
{
    public record PaymentResult(bool Succeeded, string? Reference, string? FailureReason);

    public interface IPaymentService
    {
        Task<PaymentResult> ChargeAsync(decimal amount, string cardNumber, string cvv);
    }
}
