using Ecom.Core.Common;
using Ecom.Core.Contracts.Common;
using Ecom.Core.Contracts.Product;
using Ecom.Core.Entities;
using Ecom.Core.Errors;
using Ecom.Core.Interfaces.Repositories;
using Ecom.Core.Interfaces.Services;
using Ecom.Core.Interfaces.Providers;
using Mapster;

namespace Ecom.Service.Services
{
    public class ProductService : IProductService
    {
        private const string ImagesFolder = "products";

        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageManagementService _imageService;

        public ProductService(IUnitOfWork unitOfWork, IImageManagementService imageService)
        {
            _unitOfWork = unitOfWork;
            _imageService = imageService;
        }

        public async Task<PagedResponse<ProductResponse>> GetAllAsync(ProductQuery query)
        {
            var (items, total) = await _unitOfWork.Products.GetPagedAsync(query);
            return PagedResponse<ProductResponse>.Create(items.Adapt<List<ProductResponse>>(), total, query);
        }

        public async Task<Result<ProductResponse>> GetByIdAsync(int id, bool includeInactive = false)
        {
            var product = await _unitOfWork.Products.GetDetailsAsync(id);
            if (product is null || (!product.IsActive && !includeInactive))
                return ProductErrors.NotFound;

            return Result.Success(product.Adapt<ProductResponse>());
        }

        public async Task<Result<ProductResponse>> AddAsync(ProductRequest request)
        {
            if (!await _unitOfWork.Categories.AnyAsync(c => c.Id == request.CategoryId))
                return ProductErrors.InvalidCategory;

            var product = request.Adapt<Product>();

            if (request.Photos is { Count: > 0 })
            {
                var paths = await _imageService.UploadImageAsync(request.Photos, ImagesFolder);
                product.Photos = paths.Select(p => new Photo { ImageName = p }).ToList();
            }

            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.CompleteAsync();

            return await GetByIdAsync(product.Id, includeInactive: true);
        }

        public async Task<Result<ProductResponse>> UpdateAsync(int id, ProductRequest request)
        {
            var product = await _unitOfWork.Products.GetDetailsAsync(id);
            if (product is null)
                return ProductErrors.NotFound;

            if (product.CategoryId != request.CategoryId && !await _unitOfWork.Categories.AnyAsync(c => c.Id == request.CategoryId))
                return ProductErrors.InvalidCategory;

            request.Adapt(product);
            product.UpdatedAt = DateTime.UtcNow;

            if (request.Photos is { Count: > 0 })
            {
                var paths = await _imageService.UploadImageAsync(request.Photos, ImagesFolder);
                product.Photos.AddRange(paths.Select(p => new Photo { ImageName = p }));
            }

            await _unitOfWork.CompleteAsync();

            return await GetByIdAsync(id, includeInactive: true);
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var product = await _unitOfWork.Products.GetDetailsAsync(id);
            if (product is null)
                return Result.Failure(ProductErrors.NotFound);

            if (await _unitOfWork.Products.HasOrdersAsync(id))
                return Result.Failure(ProductErrors.HasOrders);

            var images = product.Photos.Select(p => p.ImageName).ToList();

            _unitOfWork.Products.Delete(product);
            await _unitOfWork.CompleteAsync();

            images.ForEach(i => _imageService.DeleteImage(i));
            return Result.Success();
        }

        public async Task<Result> DeletePhotoAsync(int productId, int photoId)
        {
            var photo = await _unitOfWork.Photos.FirstOrDefaultAsync(p => p.Id == photoId && p.ProductId == productId);
            if (photo is null)
                return Result.Failure(ProductErrors.PhotoNotFound);

            _unitOfWork.Photos.Delete(photo);
            await _unitOfWork.CompleteAsync();

            _imageService.DeleteImage(photo.ImageName);
            return Result.Success();
        }
    }
}
