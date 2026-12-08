using Ecom.Core.Contracts.Category;
using Ecom.Core.Common;

namespace Ecom.Core.Interfaces.Services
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
