using Ecom.Core.Interfaces.Providers;

namespace Ecom.Infrastructure.Providers
{
    public class MockPaymentService : IPaymentService
    {
        // 0002 = declined
        public async Task<PaymentResult> ChargeAsync(decimal amount, string cardNumber, string cvv)
        {
            await Task.Delay(200);

            if (cardNumber.EndsWith("0002"))
                return new PaymentResult(false, null, "Card declined");

            return new PaymentResult(true, $"MOCK-{Guid.NewGuid():N}"[..20].ToUpper(), null);
        }
    }
}
