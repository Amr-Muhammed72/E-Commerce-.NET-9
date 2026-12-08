using Microsoft.AspNetCore.Http;

namespace Ecom.Core.Errors
{
    public static class ReviewErrors
    {
        public static readonly Error NotFound = new("Review.NotFound", "Review not found.", StatusCodes.Status404NotFound);
        public static readonly Error NotPurchased = new("Review.NotPurchased", "You can only review products you received.", StatusCodes.Status403Forbidden);
        public static readonly Error AlreadyReviewed = new("Review.AlreadyReviewed", "You already reviewed this product.", StatusCodes.Status409Conflict);
        public static readonly Error Forbidden = new("Review.Forbidden", "You cannot modify this review.", StatusCodes.Status403Forbidden);
    }
}
