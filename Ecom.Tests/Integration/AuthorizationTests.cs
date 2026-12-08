using Ecom.Tests.Infrastructure;
using System.Net;

namespace Ecom.Tests.Integration
{
    [Collection(ApiCollection.Name)]
    public class AuthorizationTests
    {
        private readonly EcomApiFactory _factory;

        public AuthorizationTests(EcomApiFactory factory)
        {
            _factory = factory;
        }

        [Theory]
        [InlineData("/api/cart")]
        [InlineData("/api/orders")]
        [InlineData("/api/wishlist")]
        [InlineData("/api/account/profile")]
        public async Task ProtectedEndpoints_WithoutToken_ReturnUnauthorized(string url)
        {
            var response = await _factory.CreateClient().GetAsync(url);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Theory]
        [InlineData("/api/admin/dashboard")]
        [InlineData("/api/admin/orders")]
        [InlineData("/api/users")]
        [InlineData("/api/coupons")]
        public async Task AdminEndpoints_WithCustomerToken_ReturnForbidden(string url)
        {
            var (client, _, _) = await _factory.CreateCustomerClientAsync();

            var response = await client.GetAsync(url);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Dashboard_WithAdminToken_ReturnsOk()
        {
            var client = await _factory.CreateAdminClientAsync();

            var response = await client.GetAsync("/api/admin/dashboard");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
