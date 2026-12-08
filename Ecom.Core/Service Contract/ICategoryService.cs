using Ecom.Core.Contracts.Category;
using Ecom.Core.Abstractions;

namespace Ecom.Core.Service_Contract
{
    public interface ICategoryService
    {
        Task<IReadOnlyList<CategoryResponse>> GetAllAsync();
        Task<Result<CategoryResponse>> GetByIdAsync(int id);
        Task<Result<CategoryResponse>> AddAsync(CategoryRequest request);
        Task<Result> UpdateAsync(int id, CategoryRequest request);
        Task<Result> DeleteAsync(int id);
    }
}
