namespace Ecom.Core.Contracts.Common
{
    public sealed class PagedResponse<T>
    {
        public IReadOnlyList<T> Data { get; init; } = [];
        public int PageNumber { get; init; }
        public int PageSize { get; init; }
        public int TotalCount { get; init; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
        public bool HasNext => PageNumber < TotalPages;
        public bool HasPrevious => PageNumber > 1;

        public static PagedResponse<T> Create(IReadOnlyList<T> data, int totalCount, PagedRequest request) => new()
        {
            Data = data,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}
