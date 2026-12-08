using Ecom.Core.Entities.Identity;

namespace Ecom.Core.Interfaces.Providers
{
    public interface IJwtProvider
    {
        (string Token, int ExpiresIn) GenerateToken(ApplicationUser user, IEnumerable<string> roles);
        string? ValidateToken(string token);
    }
}
