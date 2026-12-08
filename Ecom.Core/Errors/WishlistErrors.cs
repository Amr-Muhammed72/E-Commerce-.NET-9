using Microsoft.AspNetCore.Http;

namespace Ecom.Core.Errors
{
    public static class WishlistErrors
    {
        public static readonly Error AlreadyExists = new("Wishlist.AlreadyExists", "Product is already in your wishlist.", StatusCodes.Status409Conflict);
        public static readonly Error NotFound = new("Wishlist.NotFound", "Product is not in your wishlist.", StatusCodes.Status404NotFound);
    }
}
