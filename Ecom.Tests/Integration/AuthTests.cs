using Ecom.Core.Contracts.Auth;
using Ecom.Tests.Infrastructure;
using System.Net;
using System.Net.Http.Json;

namespace Ecom.Tests.Integration
{
    [Collection(ApiCollection.Name)]
    public class AuthTests
    {
        private readonly EcomApiFactory _factory;
        private readonly HttpClient _client;

        public AuthTests(EcomApiFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Login_BeforeConfirmingEmail_ReturnsUnauthorized()
        {
            var email = $"{Guid.NewGuid():N}@test.com";
            await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequest("Mona", "Adel", email, TestHelpers.Password, null));

            var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, TestHelpers.Password));

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Register_WithDuplicatedEmail_ReturnsConflict()
        {
            var response = await _client.PostAsJsonAsync("/api/auth/register",
                new RegisterRequest("A", "B", TestHelpers.AdminEmail, TestHelpers.Password, null));

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Theory]
        [InlineData("short")]
        [InlineData("alllowercase1!")]
        [InlineData("NoSpecial123")]
        public async Task Register_WithWeakPassword_ReturnsBadRequest(string password)
        {
            var response = await _client.PostAsJsonAsync("/api/auth/register",
                new RegisterRequest("A", "B", $"{Guid.NewGuid():N}@test.com", password, null));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Login_WithWrongPassword_ReturnsUnauthorized()
        {
            var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest(TestHelpers.AdminEmail, "Wrong@1234"));

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Refresh_RotatesToken_AndOldOneCannotBeReused()
        {
            var (_, _, auth) = await _factory.CreateCustomerClientAsync();

            var first = await _client.PostAsJsonAsync("/api/auth/refresh", new RefreshTokenRequest(auth.Token, auth.RefreshToken));
            var refreshed = await first.ReadAsync<AuthResponse>();
            var second = await _client.PostAsJsonAsync("/api/auth/refresh", new RefreshTokenRequest(auth.Token, auth.RefreshToken));

            Assert.Equal(HttpStatusCode.OK, first.StatusCode);
            Assert.NotEqual(auth.RefreshToken, refreshed.RefreshToken);
            Assert.Equal(HttpStatusCode.Unauthorized, second.StatusCode);
        }

        [Fact]
        public async Task ResetPassword_WithEmailedCode_AllowsLoginWithNewPassword()
        {
            var email = await TestHelpers.RegisterConfirmedAsync(_factory, _client);
            await _client.PostAsJsonAsync("/api/auth/forgot-password", new EmailRequest(email));
            var code = _factory.Emails.GetResetCode(email);

            var reset = await _client.PostAsJsonAsync("/api/auth/reset-password", new ResetPasswordRequest(email, code, "Changed@123"));
            var oldLogin = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, TestHelpers.Password));
            var newLogin = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, "Changed@123"));

            Assert.Equal(HttpStatusCode.OK, reset.StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, oldLogin.StatusCode);
            Assert.Equal(HttpStatusCode.OK, newLogin.StatusCode);
        }
    }
}
