using Ecom.API.Extensions;
using Ecom.Core.Contracts.Account;
using Ecom.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var result = await _accountService.GetProfileAsync(User.GetUserId());
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile(UpdateProfileRequest request)
        {
            var result = await _accountService.UpdateProfileAsync(User.GetUserId(), request);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
        {
            var result = await _accountService.ChangePasswordAsync(User.GetUserId(), request);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

        [HttpPost("profile-picture")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadProfilePicture(IFormFile file)
        {
            var result = await _accountService.UploadProfilePictureAsync(User.GetUserId(), file);
            return result.IsSuccess ? Ok(new { profilePic = result.Value }) : result.ToProblem();
        }

        [HttpGet("addresses")]
        public async Task<IActionResult> GetAddresses()
        {
            return Ok(await _accountService.GetAddressesAsync(User.GetUserId()));
        }

        [HttpPost("addresses")]
        public async Task<IActionResult> AddAddress(AddressRequest request)
        {
            var result = await _accountService.AddAddressAsync(User.GetUserId(), request);
            return result.IsSuccess ? Created(string.Empty, result.Value) : result.ToProblem();
        }

        [HttpPut("addresses/{id:int}")]
        public async Task<IActionResult> UpdateAddress(int id, AddressRequest request)
        {
            var result = await _accountService.UpdateAddressAsync(User.GetUserId(), id, request);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

        [HttpDelete("addresses/{id:int}")]
        public async Task<IActionResult> DeleteAddress(int id)
        {
            var result = await _accountService.DeleteAddressAsync(User.GetUserId(), id);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }
    }
}
