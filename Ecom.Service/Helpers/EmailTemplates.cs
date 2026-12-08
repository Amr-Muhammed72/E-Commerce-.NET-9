namespace Ecom.Service.Helpers
{
    internal static class EmailTemplates
    {
        public static string ConfirmEmail(string name, string userId, string code) => $"""
            <h3>Hi {name},</h3>
            <p>Thanks for joining us. Use the data below to confirm your email:</p>
            <p><b>User Id:</b> {userId}</p>
            <p><b>Code:</b> {code}</p>
            """;

        public static string ResetPassword(string name, string code) => $"""
            <h3>Hi {name},</h3>
            <p>We received a request to reset your password. Use this code:</p>
            <p><b>{code}</b></p>
            <p>If you didn't ask for this just ignore this email.</p>
            """;

        public static string OrderPlaced(int orderId, decimal total) => $"""
            <h3>Thanks for your order!</h3>
            <p>Your order <b>#{orderId}</b> has been placed successfully.</p>
            <p>Total: <b>{total:N2} EGP</b></p>
            """;

        public static string OrderStatusChanged(int orderId, string status) => $"""
            <h3>Order update</h3>
            <p>Your order <b>#{orderId}</b> is now <b>{status}</b>.</p>
            """;
    }
}
