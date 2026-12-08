using Ecom.API.Extensions;
using Ecom.Core.Contracts.Cart;
using Ecom.Core.Contracts.Coupon;
using Ecom.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly ICouponService _couponService;

        public CartController(ICartService cartService, ICouponService couponService)
        {
            _cartService = cartService;
            _couponService = couponService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _cartService.GetAsync(User.GetUserId()));
        }

        [HttpPost("items")]
        public async Task<IActionResult> AddItem(AddToCartRequest request)
        {
            var result = await _cartService.AddItemAsync(User.GetUserId(), request);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPut("items/{productId:int}")]
        public async Task<IActionResult> UpdateItem(int productId, UpdateCartItemRequest request)
        {
            var result = await _cartService.UpdateItemAsync(User.GetUserId(), productId, request);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpDelete("items/{productId:int}")]
        public async Task<IActionResult> RemoveItem(int productId)
        {
            var result = await _cartService.RemoveItemAsync(User.GetUserId(), productId);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("apply-coupon")]
        public async Task<IActionResult> ApplyCoupon(ApplyCouponRequest request)
        {
            var result = await _couponService.PreviewAsync(User.GetUserId(), request);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpDelete]
        public async Task<IActionResult> Clear()
        {
            await _cartService.ClearAsync(User.GetUserId());
            return NoContent();
        }
    }
}
