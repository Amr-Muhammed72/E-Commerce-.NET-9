using Ecom.Core.Contracts.Auth;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Ecom.Tests.Infrastructure
{
    public static class TestHelpers
    {
        public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() }
        };

        public const string AdminEmail = "admin@ecom.com";
        public const string AdminPassword = "Admin@12345";
        public const string Password = "Pass@1234";

        public static async Task<T> ReadAsync<T>(this HttpResponseMessage response) =>
            (await response.Content.ReadFromJsonAsync<T>(Json))!;

        public static async Task<HttpClient> CreateAdminClientAsync(this EcomApiFactory factory)
        {
            var client = factory.CreateClient();
            var auth = await LoginAsync(client, AdminEmail, AdminPassword);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);
            return client;
        }

        public static async Task<(HttpClient Client, string Email, AuthResponse Auth)> CreateCustomerClientAsync(this EcomApiFactory factory)
        {
            var client = factory.CreateClient();
            var email = await RegisterConfirmedAsync(factory, client);
            var auth = await LoginAsync(client, email, Password);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);
            return (client, email, auth);
        }

        public static async Task<string> RegisterConfirmedAsync(EcomApiFactory factory, HttpClient client)
        {
            var email = $"user_{Guid.NewGuid():N}"[..17] + "@test.com";
            var register = await client.PostAsJsonAsync("/api/auth/register",
                new RegisterRequest("Test", "User", email, Password, "Male"));
            register.EnsureSuccessStatusCode();

            var (userId, code) = factory.Emails.GetConfirmation(email);
            var confirm = await client.PostAsJsonAsync("/api/auth/confirm-email", new ConfirmEmailRequest(userId, code));
            confirm.EnsureSuccessStatusCode();

            return email;
        }

        public static async Task<AuthResponse> LoginAsync(HttpClient client, string email, string password)
        {
            var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));
            response.EnsureSuccessStatusCode();
            return await response.ReadAsync<AuthResponse>();
        }
    }
}
