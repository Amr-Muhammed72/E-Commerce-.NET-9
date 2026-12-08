namespace Ecom.Core.Contracts.Common
{
    public class PagedRequest
    {
        private const int MaxPageSize = 50;
        private int _pageSize = 10;
        private int _pageNumber = 1;

        public int PageNumber
        {
            get => _pageNumber;
            init => _pageNumber = value < 1 ? 1 : value;
        }

        public int PageSize
        {
            get => _pageSize;
            init => _pageSize = value < 1 ? 10 : Math.Min(value, MaxPageSize);
        }
    }
}
