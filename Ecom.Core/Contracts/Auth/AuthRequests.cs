namespace Ecom.Core.Contracts.Auth
{
    public record RegisterRequest(string FirstName, string LastName, string Email, string Password, string? Gender);

    public record LoginRequest(string Email, string Password);

    public record RefreshTokenRequest(string Token, string RefreshToken);

    public record ConfirmEmailRequest(string UserId, string Code);

    public record EmailRequest(string Email);

    public record ResetPasswordRequest(string Email, string Code, string NewPassword);
}
