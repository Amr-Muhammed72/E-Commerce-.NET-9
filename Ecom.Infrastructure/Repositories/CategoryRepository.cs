using Ecom.Core.Contracts.Category;
using Ecom.Core.Entities;
using Ecom.Core.Interfaces.Repositories;
using Ecom.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Infrastructure.Repositories
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IReadOnlyList<CategoryResponse>> GetAllWithProductsCountAsync()
        {
            return await _context.Categories
                .OrderBy(c => c.Name)
                .Select(c => new CategoryResponse(c.Id, c.Name, c.Description, c.Products.Count(p => p.IsActive)))
                .ToListAsync();
        }

        public Task<CategoryResponse?> GetWithProductsCountAsync(int id)
        {
            return _context.Categories
                .Where(c => c.Id == id)
                .Select(c => new CategoryResponse(c.Id, c.Name, c.Description, c.Products.Count(p => p.IsActive)))
                .FirstOrDefaultAsync();
        }
    }
}
