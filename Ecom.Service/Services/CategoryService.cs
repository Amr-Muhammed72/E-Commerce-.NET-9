
using Ecom.Core.Contracts.Category;
using Ecom.Core.Entites;
using Ecom.Core.Repository_Contract;
using Ecom.Core.Service_Contract;
using Mapster;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Ecom.Service.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<CategoryResponse>> GetAllCategoriesAsync()
        {
            var categories= await _unitOfWork.Categories.GetAllAsync();
            if (categories is null)
                return null;
            var result = categories.Adapt<IReadOnlyList<CategoryResponse>>();
            return result;
        }
        //public async Task<IReadOnlyList<Category>> GetAllCategoriesAsync(params Expression<Func<Category, object>>[] includes)
        //{
        //    return await _unitOfWork.Categories.GetAllAsync(includes);
        //}


        public async Task<CategoryResponse?> GetCategoryByIdAsync(int id)
        {
            var categoy= await _unitOfWork.Categories.GetByIdAsync(id);
            if (categoy is null)
                return null;
            var result = categoy.Adapt<CategoryResponse>();

            return result;
        }
        //public async Task<Category?> GetCategoryByIdAsync(int id, params Expression<Func<Category, object>>[] includes)
        //{
        //    return await _unitOfWork.Categories.GetByIdAsync(id,includes);

        //}

        public async Task<Category> AddCategoryAsync(CategoryRequest categoryRequest)
        {
            var category = categoryRequest.Adapt<Category>();

            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.CompleteAsync();
            
            return category;
        }

        public async Task<Category?> UpdateCategoryAsync(int id, CategoryRequest categoryRequest)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category is null)
                return null;

            categoryRequest.Adapt(category);
            await _unitOfWork.Categories.UpdateAsync(category);
            await _unitOfWork.CompleteAsync();

            return category;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null)
                return false;

            await _unitOfWork.Categories.DeleteAsync(id);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        
    }
}
