using Microsoft.AspNetCore.Http;

namespace Ecom.Core.Errors
{
    public static class AddressErrors
    {
        public static readonly Error NotFound = new("Address.NotFound", "Address not found.", StatusCodes.Status404NotFound);
    }
}
