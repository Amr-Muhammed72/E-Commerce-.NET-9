namespace Ecom.Core.Contracts
{
    public record  PagedRequest
    (
         int PageNumber  = 1,
         int PageSize  = 10
    );
    

    public sealed class PagedResponse<T>
    {
        public IEnumerable<T> Data { get; set; } = Array.Empty<T>();
        public int PageNumber { get; set; } 
        public int PageSize { get; set; } 
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
    }
}
