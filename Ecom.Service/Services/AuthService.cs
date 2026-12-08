using Ecom.Core.Common;
using Ecom.Core.Constants;
using Ecom.Core.Contracts.Auth;
using Ecom.Core.Entities.Identity;
using Ecom.Core.Errors;
using Ecom.Core.Interfaces.Services;
using Ecom.Core.Interfaces.Providers;
using Ecom.Core.Settings;
using Ecom.Service.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace Ecom.Service.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IJwtProvider _jwtProvider;
        private readonly IEmailService _emailService;
        private readonly JwtOptions _jwtOptions;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IJwtProvider jwtProvider,
            IEmailService emailService,
            IOptions<JwtOptions> jwtOptions,
            ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtProvider = jwtProvider;
            _emailService = emailService;
            _jwtOptions = jwtOptions.Value;
            _logger = logger;
        }

        public async Task<Result> RegisterAsync(RegisterRequest request)
        {
            if (await _userManager.FindByEmailAsync(request.Email) is not null)
                return Result.Failure(AuthErrors.DuplicatedEmail);

            var user = new ApplicationUser
            {
                Email = request.Email,
                UserName = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Gender = request.Gender
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
                return Result.Failure(result.ToError());

            await _userManager.AddToRoleAsync(user, Roles.Customer);
            await SendConfirmationEmailAsync(user);

            return Result.Success();
        }

        public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user is null)
                return AuthErrors.InvalidCredentials;

            var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);

            if (result.Succeeded)
                return Result.Success(await CreateAuthResponseAsync(user));

            if (result.IsLockedOut)
                return AuthErrors.LockedOut;

            if (result.IsNotAllowed)
                return AuthErrors.EmailNotConfirmed;

            return AuthErrors.InvalidCredentials;
        }

        public async Task<Result<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request)
        {
            var (user, refreshToken) = await GetActiveRefreshTokenAsync(request);
            if (user is null || refreshToken is null || await _userManager.IsLockedOutAsync(user))
                return AuthErrors.InvalidToken;

            refreshToken.RevokedOn = DateTime.UtcNow;
            return Result.Success(await CreateAuthResponseAsync(user));
        }

        public async Task<Result> RevokeRefreshTokenAsync(RefreshTokenRequest request)
        {
            var (user, refreshToken) = await GetActiveRefreshTokenAsync(request);
            if (user is null || refreshToken is null)
                return Result.Failure(AuthErrors.InvalidToken);

            refreshToken.RevokedOn = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            return Result.Success();
        }

        public async Task<Result> ConfirmEmailAsync(ConfirmEmailRequest request)
        {
            var user = await _userManager.FindByIdAsync(request.UserId);
            if (user is null)
                return Result.Failure(AuthErrors.InvalidCode);

            if (user.EmailConfirmed)
                return Result.Failure(AuthErrors.AlreadyConfirmed);

            var code = DecodeCode(request.Code);
            if (code is null)
                return Result.Failure(AuthErrors.InvalidCode);

            var result = await _userManager.ConfirmEmailAsync(user, code);
            return result.Succeeded ? Result.Success() : Result.Failure(AuthErrors.InvalidCode);
        }

        public async Task<Result> ResendConfirmationEmailAsync(EmailRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user is null)
                return Result.Success();

            if (user.EmailConfirmed)
                return Result.Failure(AuthErrors.AlreadyConfirmed);

            await SendConfirmationEmailAsync(user);
            return Result.Success();
        }

        public async Task<Result> ForgotPasswordAsync(EmailRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user is null || !user.EmailConfirmed)
                return Result.Success();

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            await SafeSendAsync(user.Email!, "Reset your password", EmailTemplates.ResetPassword(user.FirstName, code));
            return Result.Success();
        }

        public async Task<Result> ResetPasswordAsync(ResetPasswordRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            var code = DecodeCode(request.Code);

            if (user is null || code is null)
                return Result.Failure(AuthErrors.InvalidCode);

            var result = await _userManager.ResetPasswordAsync(user, code, request.NewPassword);
            if (!result.Succeeded)
                return Result.Failure(result.Errors.Any(e => e.Code == "InvalidToken") ? AuthErrors.InvalidCode : result.ToError());

            foreach (var token in user.RefreshTokens.Where(t => t.IsActive))
                token.RevokedOn = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            return Result.Success();
        }

        private async Task<AuthResponse> CreateAuthResponseAsync(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var (token, expiresIn) = _jwtProvider.GenerateToken(user, roles);

            var refreshToken = new RefreshToken
            {
                Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
                ExpiresOn = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenExpiryDays)
            };

            user.RefreshTokens.RemoveAll(t => !t.IsActive && t.CreatedOn < DateTime.UtcNow.AddDays(-_jwtOptions.RefreshTokenExpiryDays));
            user.RefreshTokens.Add(refreshToken);
            await _userManager.UpdateAsync(user);

            return new AuthResponse(user.Id, user.Email!, user.FirstName, user.LastName, roles,
                token, expiresIn, refreshToken.Token, refreshToken.ExpiresOn);
        }

        private async Task<(ApplicationUser?, RefreshToken?)> GetActiveRefreshTokenAsync(RefreshTokenRequest request)
        {
            var userId = _jwtProvider.ValidateToken(request.Token);
            if (userId is null)
                return (null, null);

            var user = await _userManager.FindByIdAsync(userId);
            var refreshToken = user?.RefreshTokens.SingleOrDefault(t => t.Token == request.RefreshToken && t.IsActive);

            return (user, refreshToken);
        }

        private async Task SendConfirmationEmailAsync(ApplicationUser user)
        {
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            await SafeSendAsync(user.Email!, "Confirm your email", EmailTemplates.ConfirmEmail(user.FirstName, user.Id, code));
        }

        private async Task SafeSendAsync(string to, string subject, string body)
        {
            try
            {
                await _emailService.SendAsync(to, subject, body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email}", to);
            }
        }

        private static string? DecodeCode(string code)
        {
            try
            {
                return Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            }
            catch (FormatException)
            {
                return null;
            }
        }
    }
}
