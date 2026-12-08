using Ecom.Core.Contracts.Common;
using Ecom.Core.Contracts.Users;
using Ecom.Core.Abstractions;

namespace Ecom.Core.Service_Contract
{
    public interface IUserService
    {
        Task<PagedResponse<UserResponse>> GetAllAsync(UserQuery query);
        Task<Result<UserResponse>> GetAsync(string id);
        Task<Result> ToggleLockAsync(string id, string currentUserId);
    }
}
