using Ecom.Core.Contracts.Category;
using Ecom.Core.Entities;

namespace Ecom.Core.Interfaces.Repositories
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<IReadOnlyList<CategoryResponse>> GetAllWithProductsCountAsync();
        Task<CategoryResponse?> GetWithProductsCountAsync(int id);
    }
}
