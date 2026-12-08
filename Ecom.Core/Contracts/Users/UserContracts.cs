using Ecom.Core.Contracts.Common;

namespace Ecom.Core.Contracts.Users
{
    public record UserResponse(
        string Id,
        string Email,
        string FirstName,
        string LastName,
        string? PhoneNumber,
        bool EmailConfirmed,
        bool IsLocked,
        IEnumerable<string> Roles,
        DateTime CreatedAt);

    public class UserQuery : PagedRequest
    {
        public string? Search { get; init; }
    }
}
