using Microsoft.AspNetCore.Http;

namespace Ecom.Core.Errors
{
    public static class ProductErrors
    {
        public static readonly Error NotFound = new("Product.NotFound", "Product not found.", StatusCodes.Status404NotFound);
        public static readonly Error PhotoNotFound = new("Product.PhotoNotFound", "Photo not found for this product.", StatusCodes.Status404NotFound);
        public static readonly Error InvalidCategory = new("Product.InvalidCategory", "Category does not exist.", StatusCodes.Status400BadRequest);
        public static readonly Error Unavailable = new("Product.Unavailable", "Product is not available.", StatusCodes.Status400BadRequest);
        public static readonly Error HasOrders = new("Product.HasOrders", "Product has orders, deactivate it instead.", StatusCodes.Status409Conflict);
    }
}
