using Ecom.Core.Contracts.Account;
using Ecom.Core.Contracts.Cart;
using Ecom.Core.Contracts.Coupon;
using Ecom.Core.Contracts.Order;
using Ecom.Core.Contracts.Product;
using Ecom.Core.Contracts.Review;
using Ecom.Core.Entities.Orders;
using Ecom.Tests.Infrastructure;
using System.Net;
using System.Net.Http.Json;

namespace Ecom.Tests.Integration
{
    [Collection(ApiCollection.Name)]
    public class OrderFlowTests
    {
        private readonly EcomApiFactory _factory;

        public OrderFlowTests(EcomApiFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task CashOnDeliveryOrder_FullLifecycle_Works()
        {
            var admin = await _factory.CreateAdminClientAsync();
            var (client, _, _) = await _factory.CreateCustomerClientAsync();
            var product = await GetProductAsync(client, 3);
            var addressId = await AddAddressAsync(client);

            await client.PostAsJsonAsync("/api/cart/items", new AddToCartRequest(product.Id, 2));
            var create = await client.PostAsJsonAsync("/api/orders",
                new CreateOrderRequest(addressId, 1, PaymentMethod.CashOnDelivery, null));
            var order = await create.ReadAsync<OrderResponse>();

            Assert.Equal(HttpStatusCode.Created, create.StatusCode);
            Assert.Equal(product.Price * 2 + order.ShippingCost, order.Total);
            Assert.Equal(product.Stock - 2, (await GetProductAsync(client, product.Id)).Stock);
            Assert.Equal(0, (await (await client.GetAsync("/api/cart")).ReadAsync<CartResponse>()).TotalItems);

            foreach (var status in new[] { OrderStatus.Processing, OrderStatus.Shipped, OrderStatus.Delivered })
            {
                var update = await admin.PutAsJsonAsync($"/api/admin/orders/{order.Id}/status", new UpdateOrderStatusRequest(status), TestHelpers.Json);
                Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);
            }

            var delivered = await (await client.GetAsync($"/api/orders/{order.Id}")).ReadAsync<OrderResponse>();
            Assert.Equal(OrderStatus.Delivered, delivered.Status);
            Assert.Equal(PaymentStatus.Paid, delivered.PaymentStatus);

            var review = await client.PostAsJsonAsync($"/api/products/{product.Id}/reviews", new ReviewRequest(4, "Nice"));
            Assert.Equal(HttpStatusCode.Created, review.StatusCode);
        }

        [Fact]
        public async Task Order_WithCoupon_AppliesDiscount()
        {
            var admin = await _factory.CreateAdminClientAsync();
            var code = $"T{Guid.NewGuid():N}"[..10];
            await admin.PostAsJsonAsync("/api/coupons", new CouponRequest(code, 20, 100, 0, DateTime.UtcNow.AddDays(5), null));

            var (client, _, _) = await _factory.CreateCustomerClientAsync();
            var addressId = await AddAddressAsync(client);
            var product = await GetProductAsync(client, 5);
            await client.PostAsJsonAsync("/api/cart/items", new AddToCartRequest(product.Id, 1));

            var preview = await (await client.PostAsJsonAsync("/api/cart/apply-coupon", new ApplyCouponRequest(code))).ReadAsync<CouponPreviewResponse>();
            var order = await (await client.PostAsJsonAsync("/api/orders",
                new CreateOrderRequest(addressId, 3, PaymentMethod.CashOnDelivery, code), TestHelpers.Json)).ReadAsync<OrderResponse>();

            var expected = Math.Min(product.Price * 0.2m, 100);
            Assert.Equal(expected, preview.Discount);
            Assert.Equal(expected, order.Discount);
            Assert.Equal(product.Price - expected, order.Total);
        }

        [Fact]
        public async Task CardOrder_DeclinedThenPaid_ThenCancelled_RestoresStockAndRefunds()
        {
            var (client, _, _) = await _factory.CreateCustomerClientAsync();
            var addressId = await AddAddressAsync(client);
            var product = await GetProductAsync(client, 6);

            await client.PostAsJsonAsync("/api/cart/items", new AddToCartRequest(product.Id, 1));
            var order = await (await client.PostAsJsonAsync("/api/orders",
                new CreateOrderRequest(addressId, 2, PaymentMethod.Card, null), TestHelpers.Json)).ReadAsync<OrderResponse>();

            var declined = await client.PostAsJsonAsync($"/api/orders/{order.Id}/pay", Card("4000000000000002"));
            var paid = await client.PostAsJsonAsync($"/api/orders/{order.Id}/pay", Card("4242424242424242"));
            var paidOrder = await paid.ReadAsync<OrderResponse>();
            var cancel = await client.PostAsync($"/api/orders/{order.Id}/cancel", null);
            var cancelled = await (await client.GetAsync($"/api/orders/{order.Id}")).ReadAsync<OrderResponse>();

            Assert.Equal(HttpStatusCode.PaymentRequired, declined.StatusCode);
            Assert.Equal(PaymentStatus.Paid, paidOrder.PaymentStatus);
            Assert.Equal(HttpStatusCode.NoContent, cancel.StatusCode);
            Assert.Equal(PaymentStatus.Refunded, cancelled.PaymentStatus);
            Assert.Equal(product.Stock, (await GetProductAsync(client, product.Id)).Stock);
        }

        [Fact]
        public async Task AddToCart_MoreThanStock_ReturnsBadRequest()
        {
            var (client, _, _) = await _factory.CreateCustomerClientAsync();
            var product = await GetProductAsync(client, 1);

            var response = await client.PostAsJsonAsync("/api/cart/items", new AddToCartRequest(product.Id, Math.Min(product.Stock + 1, 100)));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Review_WithoutPurchase_ReturnsForbidden()
        {
            var (client, _, _) = await _factory.CreateCustomerClientAsync();

            var response = await client.PostAsJsonAsync("/api/products/1/reviews", new ReviewRequest(5, "great"));

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Customer_CannotSeeOtherUsersOrder()
        {
            var (owner, _, _) = await _factory.CreateCustomerClientAsync();
            var (other, _, _) = await _factory.CreateCustomerClientAsync();
            var addressId = await AddAddressAsync(owner);
            await owner.PostAsJsonAsync("/api/cart/items", new AddToCartRequest(10, 1));
            var order = await (await owner.PostAsJsonAsync("/api/orders",
                new CreateOrderRequest(addressId, 1, PaymentMethod.CashOnDelivery, null), TestHelpers.Json)).ReadAsync<OrderResponse>();

            var response = await other.GetAsync($"/api/orders/{order.Id}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        private static PayOrderRequest Card(string number) => new("Test User", number, 12, DateTime.UtcNow.Year + 2, "123");

        private static async Task<ProductResponse> GetProductAsync(HttpClient client, int id) =>
            await (await client.GetAsync($"/api/products/{id}")).ReadAsync<ProductResponse>();

        private static async Task<int> AddAddressAsync(HttpClient client)
        {
            var response = await client.PostAsJsonAsync("/api/account/addresses",
                new AddressRequest("Test User", "01012345678", "1 Main St", "Cairo", null, null, true));
            return (await response.ReadAsync<AddressResponse>()).Id;
        }
    }
}
