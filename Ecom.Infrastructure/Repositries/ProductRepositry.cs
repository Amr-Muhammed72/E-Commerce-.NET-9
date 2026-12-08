using Ecom.Core.Contracts.Product;
using Ecom.Core.Entites;
using Ecom.Core.Repository_Contract;
using Ecom.Core.Services;
using Ecom.Infrastructure.Data;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Infrastructure.Repositries
{
    public class ProductRepositry : GenericRepositry<Product>, IProductRepositry
    {
        private  readonly IMapper _mapper;
        private readonly IImageManagementService _imageManagementService;

        public ProductRepositry(ApplicationDbContext context, IMapper mapper, IImageManagementService imageManagementService) : base(context)
        {
            _mapper = mapper;
            _imageManagementService = imageManagementService;
        }
        public async Task<bool> AddProductAsync(ProductRequest productRequest)
        {
            if (productRequest == null)
                return false;
            
            // Check if category exists
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == productRequest.CategoryId);
            if (!categoryExists)
                throw new InvalidOperationException($"Category with ID {productRequest.CategoryId} does not exist.");
            
            // Map the request to product entity
            var product = _mapper.Map<Product>(productRequest);
            
            // Initialize Photos collection
            product.Photos = new List<Photo>();
            
            // Add and save the product first
            await AddAsync(product);
            await _context.SaveChangesAsync();
            
            // Upload images after product is saved to get the product ID
            if (productRequest.Photos != null && productRequest.Photos.Count > 0)
            {
                var imagePaths = await _imageManagementService.UploadImageAsync(productRequest.Photos, productRequest.Name);
                var productImages = imagePaths.Select(path => new Photo
                {
                    ImageName = path,
                    ProductId = product.Id
                }).ToList();
                
                await _context.Photos.AddRangeAsync(productImages);
                await _context.SaveChangesAsync();
            }
            
            return true;
        }

        public async Task<bool> DeleteProductWithImagesAsync(int id)
        {
            var product = await _context.Set<Product>()
                .Include(p => p.Photos)
                .FirstOrDefaultAsync(p => p.Id == id);
                
            if (product == null)
                return false;
            
            // Delete physical image files
            foreach (var photo in product.Photos)
            {
                await _imageManagementService.DeleteImageAsync(photo.ImageName);
            }
            
            // Remove photos from database
            _context.Photos.RemoveRange(product.Photos);
            
            // Remove product from database
            _context.Set<Product>().Remove(product);
            
            return true;
        }

    }
}
