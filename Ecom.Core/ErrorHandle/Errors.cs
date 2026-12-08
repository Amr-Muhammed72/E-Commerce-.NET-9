using Microsoft.AspNetCore.Http;

namespace Ecom.Core.ErrorHandle
{
    public static class ProductErrors
    {
        public static readonly Error NotFound = new("Product.NotFound", "Product not found.", StatusCodes.Status404NotFound);
        public static readonly Error PhotoNotFound = new("Product.PhotoNotFound", "Photo not found for this product.", StatusCodes.Status404NotFound);
        public static readonly Error InvalidCategory = new("Product.InvalidCategory", "Category does not exist.", StatusCodes.Status400BadRequest);
        public static readonly Error Unavailable = new("Product.Unavailable", "Product is not available.", StatusCodes.Status400BadRequest);
        public static readonly Error HasOrders = new("Product.HasOrders", "Product has orders, deactivate it instead.", StatusCodes.Status409Conflict);
    }

    public static class CategoryErrors
    {
        public static readonly Error NotFound = new("Category.NotFound", "Category not found.", StatusCodes.Status404NotFound);
        public static readonly Error Duplicated = new("Category.Duplicated", "Another category with the same name already exists.", StatusCodes.Status409Conflict);
        public static readonly Error HasProducts = new("Category.HasProducts", "Category has products and cannot be deleted.", StatusCodes.Status409Conflict);
    }

    public static class AuthErrors
    {
        public static readonly Error InvalidCredentials = new("Auth.InvalidCredentials", "Invalid email or password.", StatusCodes.Status401Unauthorized);
        public static readonly Error EmailNotConfirmed = new("Auth.EmailNotConfirmed", "Email is not confirmed.", StatusCodes.Status401Unauthorized);
        public static readonly Error LockedOut = new("Auth.LockedOut", "Account is locked, try again later.", StatusCodes.Status423Locked);
        public static readonly Error InvalidToken = new("Auth.InvalidToken", "Invalid or expired token.", StatusCodes.Status401Unauthorized);
        public static readonly Error DuplicatedEmail = new("Auth.DuplicatedEmail", "Email is already registered.", StatusCodes.Status409Conflict);
        public static readonly Error InvalidCode = new("Auth.InvalidCode", "Invalid code.", StatusCodes.Status400BadRequest);
        public static readonly Error AlreadyConfirmed = new("Auth.AlreadyConfirmed", "Email already confirmed.", StatusCodes.Status400BadRequest);
    }

    public static class UserErrors
    {
        public static readonly Error NotFound = new("User.NotFound", "User not found.", StatusCodes.Status404NotFound);
        public static readonly Error CannotLockSelf = new("User.CannotLockSelf", "You cannot lock your own account.", StatusCodes.Status400BadRequest);
    }

    public static class AddressErrors
    {
        public static readonly Error NotFound = new("Address.NotFound", "Address not found.", StatusCodes.Status404NotFound);
    }

    public static class CartErrors
    {
        public static readonly Error ItemNotFound = new("Cart.ItemNotFound", "Item is not in the cart.", StatusCodes.Status404NotFound);
        public static readonly Error Empty = new("Cart.Empty", "Cart is empty.", StatusCodes.Status400BadRequest);
        public static readonly Error OutOfStock = new("Cart.OutOfStock", "Requested quantity is not available in stock.", StatusCodes.Status400BadRequest);
    }

    public static class WishlistErrors
    {
        public static readonly Error AlreadyExists = new("Wishlist.AlreadyExists", "Product is already in your wishlist.", StatusCodes.Status409Conflict);
        public static readonly Error NotFound = new("Wishlist.NotFound", "Product is not in your wishlist.", StatusCodes.Status404NotFound);
    }

    public static class DeliveryMethodErrors
    {
        public static readonly Error NotFound = new("DeliveryMethod.NotFound", "Delivery method not found.", StatusCodes.Status404NotFound);
        public static readonly Error InUse = new("DeliveryMethod.InUse", "Delivery method is used by orders.", StatusCodes.Status409Conflict);
    }

    public static class CouponErrors
    {
        public static readonly Error NotFound = new("Coupon.NotFound", "Coupon not found.", StatusCodes.Status404NotFound);
        public static readonly Error Invalid = new("Coupon.Invalid", "Coupon is invalid or expired.", StatusCodes.Status400BadRequest);
        public static readonly Error MinAmount = new("Coupon.MinAmount", "Order total does not reach the coupon minimum amount.", StatusCodes.Status400BadRequest);
        public static readonly Error Duplicated = new("Coupon.Duplicated", "Coupon code already exists.", StatusCodes.Status409Conflict);
    }

    public static class OrderErrors
    {
        public static readonly Error NotFound = new("Order.NotFound", "Order not found.", StatusCodes.Status404NotFound);
        public static readonly Error CannotCancel = new("Order.CannotCancel", "Order can no longer be cancelled.", StatusCodes.Status400BadRequest);
        public static readonly Error InvalidStatus = new("Order.InvalidStatus", "Invalid status change.", StatusCodes.Status400BadRequest);
        public static readonly Error NotCardPayment = new("Order.NotCardPayment", "Order is not paid by card.", StatusCodes.Status400BadRequest);
        public static readonly Error AlreadyPaid = new("Order.AlreadyPaid", "Order is already paid.", StatusCodes.Status400BadRequest);
        public static readonly Error PaymentFailed = new("Order.PaymentFailed", "Payment was declined.", StatusCodes.Status402PaymentRequired);
    }

    public static class ReviewErrors
    {
        public static readonly Error NotFound = new("Review.NotFound", "Review not found.", StatusCodes.Status404NotFound);
        public static readonly Error NotPurchased = new("Review.NotPurchased", "You can only review products you received.", StatusCodes.Status403Forbidden);
        public static readonly Error AlreadyReviewed = new("Review.AlreadyReviewed", "You already reviewed this product.", StatusCodes.Status409Conflict);
        public static readonly Error Forbidden = new("Review.Forbidden", "You cannot modify this review.", StatusCodes.Status403Forbidden);
    }
}
