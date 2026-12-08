using System.ComponentModel.DataAnnotations;

namespace Ecom.Core.Settings
{
    public class JwtOptions
    {
        public const string SectionName = "Jwt";

        [Required, MinLength(32)]
        public string Key { get; init; } = string.Empty;
        [Required]
        public string Issuer { get; init; } = string.Empty;
        [Required]
        public string Audience { get; init; } = string.Empty;
        [Range(1, int.MaxValue)]
        public int ExpiryMinutes { get; init; } = 30;
        [Range(1, int.MaxValue)]
        public int RefreshTokenExpiryDays { get; init; } = 14;
    }
}
