using Ecom.API.Extensions;
using Ecom.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;

        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _wishlistService.GetAsync(User.GetUserId()));
        }

        [HttpPost("{productId:int}")]
        public async Task<IActionResult> Add(int productId)
        {
            var result = await _wishlistService.AddAsync(User.GetUserId(), productId);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

        [HttpDelete("{productId:int}")]
        public async Task<IActionResult> Remove(int productId)
        {
            var result = await _wishlistService.RemoveAsync(User.GetUserId(), productId);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }
    }
}
