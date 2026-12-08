using Ecom.Core.Abstractions;
using Ecom.Core.Contracts.Category;
using Ecom.Core.Entites;
using Ecom.Core.ErrorHandle;
using Ecom.Core.Repository_Contract;
using Ecom.Core.Service_Contract;
using Mapster;

namespace Ecom.Service.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task<IReadOnlyList<CategoryResponse>> GetAllAsync() =>
            _unitOfWork.Categories.GetAllWithProductsCountAsync();

        public async Task<Result<CategoryResponse>> GetByIdAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetWithProductsCountAsync(id);
            return category is null ? CategoryErrors.NotFound : Result.Success(category);
        }

        public async Task<Result<CategoryResponse>> AddAsync(CategoryRequest request)
        {
            if (await _unitOfWork.Categories.AnyAsync(c => c.Name == request.Name))
                return CategoryErrors.Duplicated;

            var category = request.Adapt<Category>();
            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.CompleteAsync();

            return Result.Success(new CategoryResponse(category.Id, category.Name, category.Description, 0));
        }

        public async Task<Result> UpdateAsync(int id, CategoryRequest request)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category is null)
                return Result.Failure(CategoryErrors.NotFound);

            if (await _unitOfWork.Categories.AnyAsync(c => c.Name == request.Name && c.Id != id))
                return Result.Failure(CategoryErrors.Duplicated);

            category.Name = request.Name;
            category.Description = request.Description;
            await _unitOfWork.CompleteAsync();

            return Result.Success();
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category is null)
                return Result.Failure(CategoryErrors.NotFound);

            if (await _unitOfWork.Products.AnyAsync(p => p.CategoryId == id))
                return Result.Failure(CategoryErrors.HasProducts);

            _unitOfWork.Categories.Delete(category);
            await _unitOfWork.CompleteAsync();

            return Result.Success();
        }
    }
}
