using Ecom.Core.ErrorHandle;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Ecom.Service.Helpers
{
    internal static class IdentityResultExtensions
    {
        public static Error ToError(this IdentityResult result)
        {
            var error = result.Errors.First();
            return new Error(error.Code, error.Description, StatusCodes.Status400BadRequest);
        }
    }
}
