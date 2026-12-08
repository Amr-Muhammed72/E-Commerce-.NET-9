using Ecom.Core.Contracts.Common;
using Ecom.Core.Contracts.Product;
using Ecom.Core.Abstractions;

namespace Ecom.Core.Service_Contract
{
    public interface IProductService
    {
        Task<PagedResponse<ProductResponse>> GetAllAsync(ProductQuery query);
        Task<Result<ProductResponse>> GetByIdAsync(int id, bool includeInactive = false);
        Task<Result<ProductResponse>> AddAsync(ProductRequest request);
        Task<Result<ProductResponse>> UpdateAsync(int id, ProductRequest request);
        Task<Result> DeleteAsync(int id);
        Task<Result> DeletePhotoAsync(int productId, int photoId);
    }
}
