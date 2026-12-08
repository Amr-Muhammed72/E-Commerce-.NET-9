using Ecom.Core.Contracts.Product;
using Ecom.Core.Entities;

namespace Ecom.Core.Interfaces.Repositories
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(ProductQuery query);
        Task<Product?> GetDetailsAsync(int id);
        Task<IReadOnlyList<Product>> GetByIdsAsync(IEnumerable<int> ids);
        Task<bool> HasOrdersAsync(int productId);
        Task<IReadOnlyList<Product>> GetLowStockAsync(int threshold, int take);
    }
}
