namespace Ecom.Core.Contracts.Account
{
    public record UserProfileResponse(
        string Id,
        string Email,
        string FirstName,
        string LastName,
        string? PhoneNumber,
        string? Gender,
        string? ProfilePic,
        DateTime CreatedAt);

    public record UpdateProfileRequest(string FirstName, string LastName, string? PhoneNumber, string? Gender);

    public record ChangePasswordRequest(string CurrentPassword, string NewPassword);

    public record AddressRequest(
        string FullName,
        string PhoneNumber,
        string Street,
        string City,
        string? State,
        string? PostalCode,
        bool IsDefault);

    public record AddressResponse(
        int Id,
        string FullName,
        string PhoneNumber,
        string Street,
        string City,
        string? State,
        string? PostalCode,
        bool IsDefault);
}
