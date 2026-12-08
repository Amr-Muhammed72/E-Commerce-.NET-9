using Ecom.Core.Contracts.Product;
using Ecom.Core.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Service_Contract
{
    public interface IProductService
    {
        Task<IReadOnlyList<ProductResponse>> GetAllProductsAsync();
        Task<IReadOnlyList<ProductResponse>> GetAllProductsAsync(params Expression<Func<Product, object>>[] includes);
        Task<ProductResponse?> GetProductByIdAsync(int id);
        Task<ProductResponse?> GetProductByIdAsync(int id, params Expression<Func<Product, object>>[] includes);

        Task<ProductRequest> AddProductAsync(ProductRequest productRequest);
        Task<Product?> UpdateProductAsync(int id, ProductRequest productRequest);
        Task<bool> DeleteProductAsync(int id);
    }
}
