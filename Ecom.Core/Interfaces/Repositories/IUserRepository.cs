using Ecom.Core.Contracts.Users;
using Ecom.Core.Entities.Identity;

namespace Ecom.Core.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<(IReadOnlyList<ApplicationUser> Items, int TotalCount)> GetPagedAsync(UserQuery query);
        Task<int> CountAsync();
    }
}
