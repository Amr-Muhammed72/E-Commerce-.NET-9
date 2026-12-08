using Microsoft.AspNetCore.Http;

namespace Ecom.Core.Errors
{
    public static class OrderErrors
    {
        public static readonly Error NotFound = new("Order.NotFound", "Order not found.", StatusCodes.Status404NotFound);
        public static readonly Error CannotCancel = new("Order.CannotCancel", "Order can no longer be cancelled.", StatusCodes.Status400BadRequest);
        public static readonly Error InvalidStatus = new("Order.InvalidStatus", "Invalid status change.", StatusCodes.Status400BadRequest);
        public static readonly Error NotCardPayment = new("Order.NotCardPayment", "Order is not paid by card.", StatusCodes.Status400BadRequest);
        public static readonly Error AlreadyPaid = new("Order.AlreadyPaid", "Order is already paid.", StatusCodes.Status400BadRequest);
        public static readonly Error PaymentFailed = new("Order.PaymentFailed", "Payment was declined.", StatusCodes.Status402PaymentRequired);
    }
}
