using Ecom.Core.Contracts.Account;
using Ecom.Core.Abstractions;
using Microsoft.AspNetCore.Http;

namespace Ecom.Core.Service_Contract
{
    public interface IAccountService
    {
        Task<Result<UserProfileResponse>> GetProfileAsync(string userId);
        Task<Result> UpdateProfileAsync(string userId, UpdateProfileRequest request);
        Task<Result> ChangePasswordAsync(string userId, ChangePasswordRequest request);
        Task<Result<string>> UploadProfilePictureAsync(string userId, IFormFile file);

        Task<IReadOnlyList<AddressResponse>> GetAddressesAsync(string userId);
        Task<Result<AddressResponse>> AddAddressAsync(string userId, AddressRequest request);
        Task<Result> UpdateAddressAsync(string userId, int id, AddressRequest request);
        Task<Result> DeleteAddressAsync(string userId, int id);
    }
}
