using Ecom.Core.Contracts.Product;
using Ecom.Core.Entites;
using Ecom.Core.Repository_Contract;
using Ecom.Core.Service_Contract;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IReadOnlyList<ProductResponse>> GetAllProductsAsync()
        {
            var products= await _unitOfWork.Products.GetAllAsync();
            if (products is null)
                return null;

            var result = products.Adapt<IReadOnlyList<ProductResponse>>();

            return result;
        }

        public async Task<IReadOnlyList<ProductResponse>> GetAllProductsAsync(params Expression<Func<Product, object>>[] includes)
        {
            var products =await _unitOfWork.Products.GetAllAsync(includes);

            if (products is null)
                return null;
            var result = products.Adapt<IReadOnlyList<ProductResponse>>();

            return result;
        }

        public async Task<ProductResponse?> GetProductByIdAsync(int id)
        {
            var product= await _unitOfWork.Products.GetByIdAsync(id);
            if (product is null)
                return null;
            var result = product.Adapt<ProductResponse>();


            return result;

        }

        public async Task<ProductResponse?> GetProductByIdAsync(int id, params Expression<Func<Product, object>>[] includes)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id, includes);
            if (product is null)
                return null;
            var result = product.Adapt<ProductResponse>();

            return result;

        }
        public async Task<ProductRequest> AddProductAsync(ProductRequest productRequest)
        {
           var check= await _unitOfWork.Products.AddProductAsync(productRequest);
            if(!check)
                return null;
            await _unitOfWork.CompleteAsync();
            return productRequest;
        }

        
        public async Task<Product?> UpdateProductAsync(int id, ProductRequest productRequest)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id);
            if (product is null)
                return null;
            productRequest.Adapt(product);
            await _unitOfWork.Products.UpdateAsync(product);
            await _unitOfWork.CompleteAsync();
            return product;
        }
        public async Task<bool> DeleteProductAsync(int id)
        {
            var result = await _unitOfWork.Products.DeleteProductWithImagesAsync(id);
            if (!result)
                return false;

            await _unitOfWork.CompleteAsync();
            return true;
        }

    }
}
