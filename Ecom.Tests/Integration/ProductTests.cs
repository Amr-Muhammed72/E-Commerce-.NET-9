using Ecom.Core.Contracts.Common;
using Ecom.Core.Contracts.Product;
using Ecom.Tests.Infrastructure;
using System.Net;
using System.Net.Http.Headers;

namespace Ecom.Tests.Integration
{
    [Collection(ApiCollection.Name)]
    public class ProductTests
    {
        private static readonly byte[] Png = Convert.FromHexString(
            "89504E470D0A1A0A0000000D49484452000000010000000108060000001F15C4890000000D49444154789C63000100000500010D0A2DB40000000049454E44AE426082");

        private readonly EcomApiFactory _factory;

        public ProductTests(EcomApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetProducts_ReturnsPagedResult()
        {
            var response = await _factory.CreateClient().GetAsync("/api/products?pageSize=5");
            var page = await response.ReadAsync<PagedResponse<ProductResponse>>();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(5, page.Data.Count);
            Assert.True(page.TotalCount >= 12);
            Assert.True(page.HasNext);
        }

        [Fact]
        public async Task GetProducts_SortedByPrice_IsOrdered()
        {
            var response = await _factory.CreateClient().GetAsync("/api/products?sort=price_asc&pageSize=50");
            var prices = (await response.ReadAsync<PagedResponse<ProductResponse>>()).Data.Select(p => p.Price).ToList();

            Assert.Equal(prices.OrderBy(p => p), prices);
        }

        [Fact]
        public async Task GetProducts_WithPriceRange_FiltersCorrectly()
        {
            var response = await _factory.CreateClient().GetAsync("/api/products?minPrice=500&maxPrice=1000&pageSize=50");
            var page = await response.ReadAsync<PagedResponse<ProductResponse>>();

            Assert.NotEmpty(page.Data);
            Assert.All(page.Data, p => Assert.InRange(p.Price, 500, 1000));
        }

        [Fact]
        public async Task GetProduct_NotFound_Returns404()
        {
            var response = await _factory.CreateClient().GetAsync("/api/products/999999");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task AddProduct_AsAdmin_WithPhoto_CreatesProduct()
        {
            var client = await _factory.CreateAdminClientAsync();

            var response = await client.PostAsync("/api/products", ProductForm("Test Lamp", "250", "1"));
            var product = await response.ReadAsync<ProductResponse>();

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            Assert.Single(product.Photos);
            Assert.Equal("Electronics", product.CategoryName);
        }

        [Fact]
        public async Task AddProduct_WithInvalidData_ReturnsBadRequest()
        {
            var client = await _factory.CreateAdminClientAsync();

            var response = await client.PostAsync("/api/products", ProductForm("", "-5", "1"));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task AddProduct_WithUnknownCategory_ReturnsBadRequest()
        {
            var client = await _factory.CreateAdminClientAsync();

            var response = await client.PostAsync("/api/products", ProductForm("Thing", "100", "9999"));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task AddProduct_AsCustomer_ReturnsForbidden()
        {
            var (client, _, _) = await _factory.CreateCustomerClientAsync();

            var response = await client.PostAsync("/api/products", ProductForm("Hack", "1", "1"));

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        private static MultipartFormDataContent ProductForm(string name, string price, string categoryId)
        {
            var photo = new ByteArrayContent(Png);
            photo.Headers.ContentType = new MediaTypeHeaderValue("image/png");

            return new MultipartFormDataContent
            {
                { new StringContent(name), "Name" },
                { new StringContent("Some description"), "Description" },
                { new StringContent(price), "Price" },
                { new StringContent("10"), "Stock" },
                { new StringContent(categoryId), "CategoryId" },
                { photo, "Photos", "photo.png" }
            };
        }
    }
}
