using Ecom.Core.Contracts.Product;
using Ecom.Core.Entities;
using Ecom.Core.Interfaces.Repositories;
using Ecom.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Infrastructure.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(ProductQuery query)
        {
            var products = _context.Products.AsNoTracking();

            if (!query.IncludeInactive)
                products = products.Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim();
                products = products.Where(p => p.Name.Contains(search) || p.Description.Contains(search));
            }

            if (query.CategoryId.HasValue)
                products = products.Where(p => p.CategoryId == query.CategoryId);

            if (query.MinPrice.HasValue)
                products = products.Where(p => p.Price >= query.MinPrice);

            if (query.MaxPrice.HasValue)
                products = products.Where(p => p.Price <= query.MaxPrice);

            if (query.InStock == true)
                products = products.Where(p => p.Stock > 0);

            var total = await products.CountAsync();

            products = query.Sort?.ToLower() switch
            {
                ProductSort.PriceAsc => products.OrderBy(p => p.Price).ThenBy(p => p.Id),
                ProductSort.PriceDesc => products.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
                ProductSort.Rating => products.OrderByDescending(p => p.AverageRating).ThenBy(p => p.Id),
                ProductSort.Name => products.OrderBy(p => p.Name).ThenBy(p => p.Id),
                _ => products.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id)
            };

            var items = await products
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .Include(p => p.Category)
                .Include(p => p.Photos)
                .AsSplitQuery()
                .ToListAsync();

            return (items, total);
        }

        public Task<Product?> GetDetailsAsync(int id)
        {
            return _context.Products
                .Include(p => p.Category)
                .Include(p => p.Photos)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IReadOnlyList<Product>> GetByIdsAsync(IEnumerable<int> ids)
        {
            var list = ids.Distinct().ToList();
            return await _context.Products
                .Include(p => p.Photos)
                .Where(p => list.Contains(p.Id))
                .ToListAsync();
        }

        public Task<bool> HasOrdersAsync(int productId) =>
            _context.OrderItems.AnyAsync(i => i.ProductId == productId);

        public async Task<IReadOnlyList<Product>> GetLowStockAsync(int threshold, int take)
        {
            return await _context.Products.AsNoTracking()
                .Where(p => p.IsActive && p.Stock <= threshold)
                .OrderBy(p => p.Stock)
                .Take(take)
                .ToListAsync();
        }
    }
}
