using Microsoft.AspNetCore.Identity;

namespace Ecom.Core.Entites.Authentication
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? ProfilePic { get; set; }
        public string? Gender { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<RefreshToken> RefreshTokens { get; set; } = [];
        public ICollection<Address> Addresses { get; set; } = new HashSet<Address>();
    }
}
