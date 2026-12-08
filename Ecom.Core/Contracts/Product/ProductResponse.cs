namespace Ecom.Core.Contracts.Product
{
    public record ProductResponse(
        int Id,
        string Name,
        string Description,
        decimal Price,
        decimal? OldPrice,
        int Stock,
        bool IsActive,
        double AverageRating,
        int ReviewsCount,
        int CategoryId,
        string CategoryName,
        List<PhotoResponse> Photos,
        DateTime CreatedAt);

    public record PhotoResponse(int Id, string ImageName);
}
