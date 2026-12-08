using Ecom.API.Extensions;
using Ecom.Core.Constants;
using Ecom.Core.Contracts.Product;
using Ecom.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ProductQuery query)
        {
            query.IncludeInactive = query.IncludeInactive && User.IsInRole(Roles.Admin);
            return Ok(await _productService.GetAllAsync(query));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _productService.GetByIdAsync(id, User.IsInRole(Roles.Admin));
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Add([FromForm] ProductRequest request)
        {
            var result = await _productService.AddAsync(request);
            return result.IsSuccess
                ? CreatedAtAction(nameof(Get), new { id = result.Value.Id }, result.Value)
                : result.ToProblem();
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(int id, [FromForm] ProductRequest request)
        {
            var result = await _productService.UpdateAsync(id, request);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productService.DeleteAsync(id);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

        [HttpDelete("{id:int}/photos/{photoId:int}")]
        [Authorize(Roles = Roles.Admin)]
        public async Task<IActionResult> DeletePhoto(int id, int photoId)
        {
            var result = await _productService.DeletePhotoAsync(id, photoId);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }
    }
}
