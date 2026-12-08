namespace Ecom.Core.Contracts.Wishlist
{
    public record WishlistItemResponse(int ProductId, string Name, decimal Price, string? PictureUrl, bool InStock, DateTime AddedAt);
}
