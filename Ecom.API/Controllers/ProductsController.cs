using Ecom.Core.Contracts.Category;
using Ecom.Core.Contracts.Product;
using Ecom.Core.Entites;
using Ecom.Core.Service_Contract;
using Ecom.Service.Services;
using Microsoft.AspNetCore.Http;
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
        [HttpGet("All-Products")]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                var products = await _productService.GetAllProductsAsync(x=>x.Category,x=>x.Photos);
                return Ok(products);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("Get-Product/{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id,x=>x.Category,x=>x.Photos);
                if (product is null)
                    return NotFound($"Product with ID {id} not found");

                return Ok(product);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Add-Product")]
        [Consumes("multipart/form-data")]

        public async Task<IActionResult> AddProduct([FromForm] ProductRequest productRequest)
        {
            try
            {
                var product = await _productService.AddProductAsync(productRequest);
                return Ok(new { message = "Product has been added successfully", product });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("Update-Product/{id}")]
        public async Task<IActionResult> UpdateProduct(int id, ProductRequest productRequest)
        {
            try
            {
                var product = await _productService.UpdateProductAsync(id, productRequest);
                if (product is null)
                    return NotFound($"Product with ID {id} not found");

                return Ok(new { message = "Product has been updated successfully", product });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("Delete-Product/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try
            {
                var result = await _productService.DeleteProductAsync(id);
                if (!result)
                    return NotFound($"Product with ID {id} not found");

                return Ok(new { message = "Product has been deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
