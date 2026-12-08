using Ecom.API.Extensions;
using Ecom.Core.Constants;
using Ecom.Core.Contracts.Common;
using Ecom.Core.Contracts.Review;
using Ecom.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/products/{productId:int}/reviews")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int productId, [FromQuery] PagedRequest request)
        {
            var result = await _reviewService.GetProductReviewsAsync(productId, request);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Add(int productId, ReviewRequest request)
        {
            var result = await _reviewService.AddAsync(productId, User.GetUserId(), request);
            return result.IsSuccess ? Created(string.Empty, result.Value) : result.ToProblem();
        }

        [HttpPut("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Update(int productId, int id, ReviewRequest request)
        {
            var result = await _reviewService.UpdateAsync(productId, id, User.GetUserId(), request);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

        [HttpDelete("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Delete(int productId, int id)
        {
            var result = await _reviewService.DeleteAsync(productId, id, User.GetUserId(), User.IsInRole(Roles.Admin));
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }
    }
}
