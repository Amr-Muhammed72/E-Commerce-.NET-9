using Microsoft.AspNetCore.Http;

namespace Ecom.Core.Errors
{
    public static class AuthErrors
    {
        public static readonly Error InvalidCredentials = new("Auth.InvalidCredentials", "Invalid email or password.", StatusCodes.Status401Unauthorized);
        public static readonly Error EmailNotConfirmed = new("Auth.EmailNotConfirmed", "Email is not confirmed.", StatusCodes.Status401Unauthorized);
        public static readonly Error LockedOut = new("Auth.LockedOut", "Account is locked, try again later.", StatusCodes.Status423Locked);
        public static readonly Error InvalidToken = new("Auth.InvalidToken", "Invalid or expired token.", StatusCodes.Status401Unauthorized);
        public static readonly Error DuplicatedEmail = new("Auth.DuplicatedEmail", "Email is already registered.", StatusCodes.Status409Conflict);
        public static readonly Error InvalidCode = new("Auth.InvalidCode", "Invalid code.", StatusCodes.Status400BadRequest);
        public static readonly Error AlreadyConfirmed = new("Auth.AlreadyConfirmed", "Email already confirmed.", StatusCodes.Status400BadRequest);
    }
}
