using Microsoft.AspNetCore.Http;

namespace Ecom.Core.Errors
{
    public static class UserErrors
    {
        public static readonly Error NotFound = new("User.NotFound", "User not found.", StatusCodes.Status404NotFound);
        public static readonly Error CannotLockSelf = new("User.CannotLockSelf", "You cannot lock your own account.", StatusCodes.Status400BadRequest);
    }
}
