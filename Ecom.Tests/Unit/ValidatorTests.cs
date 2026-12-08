using Ecom.Core.Contracts.Auth;
using Ecom.Core.Contracts.Common;
using Ecom.Core.Contracts.Order;
using Ecom.Core.Contracts.Product;

namespace Ecom.Tests.Unit
{
    public class ValidatorTests
    {
        [Theory]
        [InlineData("Pass@1234", true)]
        [InlineData("pass@1234", false)]
        [InlineData("Pass1234", false)]
        [InlineData("P@1a", false)]
        public void RegisterValidator_ChecksPasswordStrength(string password, bool valid)
        {
            var result = new RegisterRequestValidator().Validate(new RegisterRequest("A", "B", "a@b.com", password, null));

            Assert.Equal(valid, result.IsValid);
        }

        [Fact]
        public void PayOrderValidator_RejectsExpiredCard()
        {
            var request = new PayOrderRequest("A", "4242424242424242", 1, DateTime.UtcNow.Year - 1, "123");

            Assert.False(new PayOrderRequestValidator().Validate(request).IsValid);
        }

        [Fact]
        public void ProductValidator_OldPriceMustBeGreaterThanPrice()
        {
            var request = new ProductRequest { Name = "x", Description = "y", Price = 100, OldPrice = 90, CategoryId = 1 };

            Assert.False(new ProductRequestValidator().Validate(request).IsValid);
        }

        [Theory]
        [InlineData(0, 1)]
        [InlineData(-3, 1)]
        [InlineData(4, 4)]
        public void PagedRequest_ClampsPageNumber(int input, int expected)
        {
            Assert.Equal(expected, new PagedRequest { PageNumber = input }.PageNumber);
        }

        [Fact]
        public void PagedRequest_ClampsPageSizeToMax()
        {
            Assert.Equal(50, new PagedRequest { PageSize = 1000 }.PageSize);
        }
    }
}
