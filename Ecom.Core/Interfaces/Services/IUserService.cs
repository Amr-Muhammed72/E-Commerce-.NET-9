using Ecom.Core.Contracts.Common;
using Ecom.Core.Contracts.Users;
using Ecom.Core.Common;

namespace Ecom.Core.Interfaces.Services
{
    public interface IUserService
    {
        Task<PagedResponse<UserResponse>> GetAllAsync(UserQuery query);
        Task<Result<UserResponse>> GetAsync(string id);
        Task<Result> ToggleLockAsync(string id, string currentUserId);
    }
}
