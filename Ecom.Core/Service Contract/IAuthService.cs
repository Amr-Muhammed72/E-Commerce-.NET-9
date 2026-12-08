using Ecom.Core.Contracts.Auth;
using Ecom.Core.Abstractions;

namespace Ecom.Core.Service_Contract
{
    public interface IAuthService
    {
        Task<Result> RegisterAsync(RegisterRequest request);
        Task<Result<AuthResponse>> LoginAsync(LoginRequest request);
        Task<Result<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request);
        Task<Result> RevokeRefreshTokenAsync(RefreshTokenRequest request);
        Task<Result> ConfirmEmailAsync(ConfirmEmailRequest request);
        Task<Result> ResendConfirmationEmailAsync(EmailRequest request);
        Task<Result> ForgotPasswordAsync(EmailRequest request);
        Task<Result> ResetPasswordAsync(ResetPasswordRequest request);
    }
}
