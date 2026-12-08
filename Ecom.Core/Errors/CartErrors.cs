using Microsoft.AspNetCore.Http;

namespace Ecom.Core.Errors
{
    public static class CartErrors
    {
        public static readonly Error ItemNotFound = new("Cart.ItemNotFound", "Item is not in the cart.", StatusCodes.Status404NotFound);
        public static readonly Error Empty = new("Cart.Empty", "Cart is empty.", StatusCodes.Status400BadRequest);
        public static readonly Error OutOfStock = new("Cart.OutOfStock", "Requested quantity is not available in stock.", StatusCodes.Status400BadRequest);
    }
}
