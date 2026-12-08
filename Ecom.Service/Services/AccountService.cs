using Ecom.Core.Common;
using Ecom.Core.Contracts.Account;
using Ecom.Core.Entities;
using Ecom.Core.Entities.Identity;
using Ecom.Core.Errors;
using Ecom.Core.Interfaces.Repositories;
using Ecom.Core.Interfaces.Services;
using Ecom.Core.Interfaces.Providers;
using Ecom.Service.Helpers;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Ecom.Service.Services
{
    public class AccountService : IAccountService
    {
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageManagementService _imageService;

        public AccountService(UserManager<ApplicationUser> userManager, IUnitOfWork unitOfWork, IImageManagementService imageService)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _imageService = imageService;
        }

        public async Task<Result<UserProfileResponse>> GetProfileAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            return user is null ? UserErrors.NotFound : Result.Success(user.Adapt<UserProfileResponse>());
        }

        public async Task<Result> UpdateProfileAsync(string userId, UpdateProfileRequest request)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return Result.Failure(UserErrors.NotFound);

            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.PhoneNumber = request.PhoneNumber;
            user.Gender = request.Gender;

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded ? Result.Success() : Result.Failure(result.ToError());
        }

        public async Task<Result> ChangePasswordAsync(string userId, ChangePasswordRequest request)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return Result.Failure(UserErrors.NotFound);

            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            return result.Succeeded ? Result.Success() : Result.Failure(result.ToError());
        }

        public async Task<Result<string>> UploadProfilePictureAsync(string userId, IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (file.Length == 0 || file.Length > 2 * 1024 * 1024 || !AllowedExtensions.Contains(extension))
                return new Error("User.InvalidImage", "Image must be jpg, png or webp and less than 2MB.", StatusCodes.Status400BadRequest);

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.NotFound;

            var path = (await _imageService.UploadImageAsync([file], "profiles")).First();

            if (user.ProfilePic is not null)
                _imageService.DeleteImage(user.ProfilePic);

            user.ProfilePic = path;
            await _userManager.UpdateAsync(user);

            return Result.Success(path);
        }

        public async Task<IReadOnlyList<AddressResponse>> GetAddressesAsync(string userId)
        {
            var addresses = await _unitOfWork.Addresses.FindAsync(a => a.UserId == userId);
            return addresses
                .OrderByDescending(a => a.IsDefault)
                .ThenByDescending(a => a.CreatedAt)
                .Adapt<List<AddressResponse>>();
        }

        public async Task<Result<AddressResponse>> AddAddressAsync(string userId, AddressRequest request)
        {
            var addresses = await _unitOfWork.Addresses.FindAsync(a => a.UserId == userId);

            var address = request.Adapt<Address>();
            address.UserId = userId;
            address.IsDefault = request.IsDefault || addresses.Count == 0;

            if (address.IsDefault)
                ClearDefault(addresses);

            await _unitOfWork.Addresses.AddAsync(address);
            await _unitOfWork.CompleteAsync();

            return Result.Success(address.Adapt<AddressResponse>());
        }

        public async Task<Result> UpdateAddressAsync(string userId, int id, AddressRequest request)
        {
            var addresses = await _unitOfWork.Addresses.FindAsync(a => a.UserId == userId);
            var address = addresses.FirstOrDefault(a => a.Id == id);
            if (address is null)
                return Result.Failure(AddressErrors.NotFound);

            var wasDefault = address.IsDefault;
            request.Adapt(address);

            if (address.IsDefault)
                ClearDefault(addresses.Where(a => a.Id != id));
            else if (wasDefault)
                address.IsDefault = true;

            await _unitOfWork.CompleteAsync();
            return Result.Success();
        }

        public async Task<Result> DeleteAddressAsync(string userId, int id)
        {
            var addresses = await _unitOfWork.Addresses.FindAsync(a => a.UserId == userId);
            var address = addresses.FirstOrDefault(a => a.Id == id);
            if (address is null)
                return Result.Failure(AddressErrors.NotFound);

            _unitOfWork.Addresses.Delete(address);

            if (address.IsDefault)
            {
                var next = addresses.Where(a => a.Id != id).OrderByDescending(a => a.CreatedAt).FirstOrDefault();
                if (next is not null)
                    next.IsDefault = true;
            }

            await _unitOfWork.CompleteAsync();
            return Result.Success();
        }

        private static void ClearDefault(IEnumerable<Address> addresses)
        {
            foreach (var a in addresses)
                a.IsDefault = false;
        }
    }
}
