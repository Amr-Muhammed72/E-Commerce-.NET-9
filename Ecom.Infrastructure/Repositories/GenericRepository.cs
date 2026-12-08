using Ecom.Core.Interfaces.Repositories;
using Ecom.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Ecom.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context;

        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<T>> GetAllAsync(params Expression<Func<T, object>>[] includes)
        {
            return await ApplyIncludes(_context.Set<T>().AsNoTracking(), includes).ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes)
        {
            if (includes.Length == 0)
                return await _context.Set<T>().FindAsync(id);

            return await ApplyIncludes(_context.Set<T>(), includes)
                .FirstOrDefaultAsync(x => EF.Property<int>(x, "Id") == id);
        }

        public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
        {
            return await ApplyIncludes(_context.Set<T>(), includes).FirstOrDefaultAsync(predicate);
        }

        public async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes)
        {
            return await ApplyIncludes(_context.Set<T>(), includes).Where(predicate).ToListAsync();
        }

        public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate) => _context.Set<T>().AnyAsync(predicate);

        public Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null) =>
            predicate is null ? _context.Set<T>().CountAsync() : _context.Set<T>().CountAsync(predicate);

        public async Task AddAsync(T entity) => await _context.Set<T>().AddAsync(entity);

        public void Update(T entity) => _context.Set<T>().Update(entity);

        public void Delete(T entity) => _context.Set<T>().Remove(entity);

        public void DeleteRange(IEnumerable<T> entities) => _context.Set<T>().RemoveRange(entities);

        private static IQueryable<T> ApplyIncludes(IQueryable<T> query, Expression<Func<T, object>>[] includes)
        {
            foreach (var include in includes)
                query = query.Include(include);
            return query;
        }
    }
}
