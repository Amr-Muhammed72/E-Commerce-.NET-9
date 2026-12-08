using Ecom.Core.Contracts.Category;
using Ecom.Core.Entites;

namespace Ecom.Core.Repository_Contract
{
    public interface ICategoryRepositry : IGenericRepositry<Category>
    {
        Task<IReadOnlyList<CategoryResponse>> GetAllWithProductsCountAsync();
        Task<CategoryResponse?> GetWithProductsCountAsync(int id);
    }
}
