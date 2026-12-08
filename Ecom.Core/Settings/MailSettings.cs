namespace Ecom.Core.Settings
{
    public class MailSettings
    {
        public const string SectionName = "MailSettings";

        public string Host { get; init; } = string.Empty;
        public int Port { get; init; } = 587;
        public string Email { get; init; } = string.Empty;
        public string DisplayName { get; init; } = "Ecom Store";
        public string Password { get; init; } = string.Empty;
    }

    public class AdminSettings
    {
        public const string SectionName = "Admin";

        public string Email { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
    }
}
