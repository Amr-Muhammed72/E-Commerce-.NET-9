using Ecom.Core.Contracts.Account;
using Ecom.Core.Contracts.Cart;
using Ecom.Core.Contracts.Order;
using Ecom.Core.Contracts.Product;
using Ecom.Core.Contracts.Review;
using Ecom.Core.Contracts.Wishlist;
using Ecom.Core.Entites;
using Ecom.Core.Entites.Authentication;
using Ecom.Core.Entites.Orders;
using Mapster;

namespace Ecom.Core.Mapping
{
    public class MappingConfigurations : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Product, ProductResponse>()
                .Map(d => d.CategoryName, s => s.Category != null ? s.Category.Name : string.Empty);

            config.NewConfig<ProductRequest, Product>()
                .Ignore(d => d.Id)
                .Ignore(d => d.Photos)
                .Ignore(d => d.Category)
                .Ignore(d => d.CreatedAt)
                .Ignore(d => d.RowVersion);

            config.NewConfig<Review, ReviewResponse>()
                .Map(d => d.UserName, s => $"{s.User.FirstName} {s.User.LastName}");

            config.NewConfig<CartItem, CartItemResponse>()
                .Map(d => d.ProductName, s => s.Product.Name)
                .Map(d => d.PictureUrl, s => s.Product.Photos.Select(p => p.ImageName).FirstOrDefault())
                .Map(d => d.UnitPrice, s => s.Product.Price)
                .Map(d => d.Stock, s => s.Product.Stock)
                .Map(d => d.LineTotal, s => s.Product.Price * s.Quantity);

            config.NewConfig<WishlistItem, WishlistItemResponse>()
                .Map(d => d.Name, s => s.Product.Name)
                .Map(d => d.Price, s => s.Product.Price)
                .Map(d => d.PictureUrl, s => s.Product.Photos.Select(p => p.ImageName).FirstOrDefault())
                .Map(d => d.InStock, s => s.Product.Stock > 0)
                .Map(d => d.AddedAt, s => s.CreatedAt);

            config.NewConfig<AddressRequest, ShippingAddress>();
            config.NewConfig<Address, ShippingAddress>();

            config.NewConfig<OrderItem, OrderItemResponse>()
                .Map(d => d.LineTotal, s => s.UnitPrice * s.Quantity);

            config.NewConfig<Order, OrderResponse>()
                .Map(d => d.DeliveryMethod, s => s.DeliveryMethod != null ? s.DeliveryMethod.Name : string.Empty);

            config.NewConfig<Order, OrderSummaryResponse>()
                .Map(d => d.ItemsCount, s => s.Items.Sum(i => i.Quantity));

            config.NewConfig<ApplicationUser, UserProfileResponse>()
                .Map(d => d.Email, s => s.Email ?? string.Empty);
        }
    }
}
