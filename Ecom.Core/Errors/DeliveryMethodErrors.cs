using Microsoft.AspNetCore.Http;

namespace Ecom.Core.Errors
{
    public static class DeliveryMethodErrors
    {
        public static readonly Error NotFound = new("DeliveryMethod.NotFound", "Delivery method not found.", StatusCodes.Status404NotFound);
        public static readonly Error InUse = new("DeliveryMethod.InUse", "Delivery method is used by orders.", StatusCodes.Status409Conflict);
    }
}
