using Ecom.Core.Contracts.Users;
using Ecom.Core.Entities.Identity;
using Ecom.Core.Interfaces.Repositories;
using Ecom.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(IReadOnlyList<ApplicationUser> Items, int TotalCount)> GetPagedAsync(UserQuery query)
        {
            var users = _context.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim();
                users = users.Where(u => u.Email!.Contains(search) || u.FirstName.Contains(search) || u.LastName.Contains(search));
            }

            var total = await users.CountAsync();
            var items = await users
                .OrderByDescending(u => u.CreatedAt)
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return (items, total);
        }

        public Task<int> CountAsync() => _context.Users.CountAsync();
    }
}
