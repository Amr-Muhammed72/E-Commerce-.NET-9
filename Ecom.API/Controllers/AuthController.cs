using Ecom.API.Extensions;
using Ecom.Core.Contracts.Auth;
using Ecom.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableRateLimiting(DependencyInjection.AuthRateLimitPolicy)]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var result = await _authService.RegisterAsync(request);
            return result.IsSuccess
                ? Ok(new { message = "Account created, check your email to confirm it." })
                : result.ToProblem();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(RefreshTokenRequest request)
        {
            var result = await _authService.RefreshTokenAsync(request);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("revoke-refresh-token")]
        public async Task<IActionResult> RevokeRefreshToken(RefreshTokenRequest request)
        {
            var result = await _authService.RevokeRefreshTokenAsync(request);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

        [HttpPost("confirm-email")]
        public async Task<IActionResult> ConfirmEmail(ConfirmEmailRequest request)
        {
            var result = await _authService.ConfirmEmailAsync(request);
            return result.IsSuccess ? Ok(new { message = "Email confirmed." }) : result.ToProblem();
        }

        [HttpPost("resend-confirmation-email")]
        public async Task<IActionResult> ResendConfirmationEmail(EmailRequest request)
        {
            var result = await _authService.ResendConfirmationEmailAsync(request);
            return result.IsSuccess ? Ok(new { message = "If the email exists a confirmation code was sent." }) : result.ToProblem();
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(EmailRequest request)
        {
            await _authService.ForgotPasswordAsync(request);
            return Ok(new { message = "If the email exists a reset code was sent." });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)
        {
            var result = await _authService.ResetPasswordAsync(request);
            return result.IsSuccess ? Ok(new { message = "Password changed successfully." }) : result.ToProblem();
        }
    }
}
