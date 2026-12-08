namespace Ecom.Core.Interfaces.Providers
{
    public interface IEmailService
    {
        Task SendAsync(string to, string subject, string body);
    }
}
