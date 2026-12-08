using Ecom.Core.Interfaces.Providers;
using System.Collections.Concurrent;
using System.Text.RegularExpressions;

namespace Ecom.Tests.Infrastructure
{
    public record SentEmail(string To, string Subject, string Body);

    public class FakeEmailService : IEmailService
    {
        public ConcurrentQueue<SentEmail> Sent { get; } = new();

        public Task SendAsync(string to, string subject, string body)
        {
            Sent.Enqueue(new SentEmail(to, subject, body));
            return Task.CompletedTask;
        }

        public SentEmail Last(string to, string subject) =>
            Sent.Last(e => e.To == to && e.Subject.Contains(subject));

        public (string UserId, string Code) GetConfirmation(string email)
        {
            var body = Last(email, "Confirm").Body;
            return (Match(body, @"User Id:</b> ([\w-]+)"), Match(body, @"Code:</b> ([\w-]+)"));
        }

        public string GetResetCode(string email) =>
            Match(Last(email, "Reset").Body, @"<p><b>([\w-]+)</b></p>");

        private static string Match(string text, string pattern) => Regex.Match(text, pattern).Groups[1].Value;
    }
}
