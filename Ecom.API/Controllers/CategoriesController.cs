using Ecom.Core.Contracts.Category;
using Ecom.Core.Service_Contract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet("All-Categories")]
        public async Task<IActionResult> GetAllCategories()
        {
            try
            {
                var categories = await _categoryService.GetAllCategoriesAsync();
                return Ok(categories);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("Get-Category/{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            try
            {
                var category = await _categoryService.GetCategoryByIdAsync(id);
                if (category is null)
                    return NotFound($"Category with ID {id} not found");
                
                return Ok(category);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Add-Category")]
        public async Task<IActionResult> AddCategory(CategoryRequest categoryRequest)
        {
            try
            {
                var category = await _categoryService.AddCategoryAsync(categoryRequest);
                return Ok(new { message = "Category has been added successfully", category });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("Update-Category/{id}")]
        public async Task<IActionResult> UpdateCategory(int id, CategoryRequest categoryRequest)
        {
            try
            {
                var category = await _categoryService.UpdateCategoryAsync(id, categoryRequest);
                if (category is null)
                    return NotFound($"Category with ID {id} not found");
                
                return Ok(new { message = "Category has been updated successfully", category });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("Delete-Category/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try
            {
                var result = await _categoryService.DeleteCategoryAsync(id);
                if (!result)
                    return NotFound($"Category with ID {id} not found");
                
                return Ok(new { message = "Category has been deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
