using Ecom.Core.Abstractions;
using Ecom.Core.Contracts.Common;
using Ecom.Core.Contracts.Users;
using Ecom.Core.Entites.Authentication;
using Ecom.Core.ErrorHandle;
using Ecom.Core.Service_Contract;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Service.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<PagedResponse<UserResponse>> GetAllAsync(UserQuery query)
        {
            var users = _userManager.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim();
                users = users.Where(u => u.Email!.Contains(search) || u.FirstName.Contains(search) || u.LastName.Contains(search));
            }

            var total = await users.CountAsync();
            var page = await users
                .OrderByDescending(u => u.CreatedAt)
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            var data = new List<UserResponse>();
            foreach (var user in page)
                data.Add(ToResponse(user, await _userManager.GetRolesAsync(user)));

            return PagedResponse<UserResponse>.Create(data, total, query);
        }

        public async Task<Result<UserResponse>> GetAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user is null)
                return UserErrors.NotFound;

            return Result.Success(ToResponse(user, await _userManager.GetRolesAsync(user)));
        }

        public async Task<Result> ToggleLockAsync(string id, string currentUserId)
        {
            if (id == currentUserId)
                return Result.Failure(UserErrors.CannotLockSelf);

            var user = await _userManager.FindByIdAsync(id);
            if (user is null)
                return Result.Failure(UserErrors.NotFound);

            if (await _userManager.IsLockedOutAsync(user))
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
                await _userManager.ResetAccessFailedCountAsync(user);
                return Result.Success();
            }

            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);

            foreach (var token in user.RefreshTokens.Where(t => t.IsActive))
                token.RevokedOn = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            return Result.Success();
        }

        private static UserResponse ToResponse(ApplicationUser user, IEnumerable<string> roles) => new(
            user.Id,
            user.Email ?? string.Empty,
            user.FirstName,
            user.LastName,
            user.PhoneNumber,
            user.EmailConfirmed,
            user.LockoutEnd.HasValue && user.LockoutEnd > DateTimeOffset.UtcNow,
            roles,
            user.CreatedAt);
    }
}
