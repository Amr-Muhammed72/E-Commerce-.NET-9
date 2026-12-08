using Ecom.Core.Contracts.Product;
using Ecom.Core.Entites;

namespace Ecom.Core.Repository_Contract
{
    public interface IProductRepositry : IGenericRepositry<Product>
    {
        Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(ProductQuery query);
        Task<Product?> GetDetailsAsync(int id);
        Task<IReadOnlyList<Product>> GetByIdsAsync(IEnumerable<int> ids);
        Task<bool> HasOrdersAsync(int productId);
        Task<IReadOnlyList<Product>> GetLowStockAsync(int threshold, int take);
    }
}
