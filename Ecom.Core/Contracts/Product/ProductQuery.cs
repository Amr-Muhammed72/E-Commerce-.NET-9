using Ecom.Core.Contracts.Common;

namespace Ecom.Core.Contracts.Product
{
    public class ProductQuery : PagedRequest
    {
        public string? Search { get; init; }
        public int? CategoryId { get; init; }
        public decimal? MinPrice { get; init; }
        public decimal? MaxPrice { get; init; }
        public bool? InStock { get; init; }
        public string? Sort { get; init; }
        public bool IncludeInactive { get; set; }
    }

    public static class ProductSort
    {
        public const string PriceAsc = "price_asc";
        public const string PriceDesc = "price_desc";
        public const string Newest = "newest";
        public const string Rating = "rating";
        public const string Name = "name";

        public static readonly string[] All = [PriceAsc, PriceDesc, Newest, Rating, Name];
    }
}
