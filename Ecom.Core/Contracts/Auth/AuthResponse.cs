namespace Ecom.Core.Contracts.Auth
{
    public record AuthResponse(
        string Id,
        string Email,
        string FirstName,
        string LastName,
        IEnumerable<string> Roles,
        string Token,
        int ExpiresIn,
        string RefreshToken,
        DateTime RefreshTokenExpiration);
}
