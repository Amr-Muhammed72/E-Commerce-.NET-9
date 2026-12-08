using Ecom.Core.Contracts.Category;
using Ecom.Core.Entites;
using System.Linq.Expressions;

namespace Ecom.Core.Service_Contract
{
    public interface ICategoryService
    {
        Task<IReadOnlyList<CategoryResponse>> GetAllCategoriesAsync();
      //  Task<IReadOnlyList<Category>> GetAllCategoriesAsync(params Expression<Func<Category, object>>[] includes);
        Task<CategoryResponse?> GetCategoryByIdAsync(int id);
        //Task<Category?> GetCategoryByIdAsync(int id, params Expression<Func<Category, object>>[] includes);
        Task<Category> AddCategoryAsync(CategoryRequest categoryRequest);
        Task<Category?> UpdateCategoryAsync(int id, CategoryRequest categoryRequest);
        Task<bool> DeleteCategoryAsync(int id);
    }
}
