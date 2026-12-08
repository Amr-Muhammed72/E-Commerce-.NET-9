using Ecom.API.Extensions;
using Ecom.Core.Constants;
using Ecom.Core.Contracts.Users;
using Ecom.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.Admin)]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] UserQuery query)
        {
            return Ok(await _userService.GetAllAsync(query));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var result = await _userService.GetAsync(id);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPut("{id}/toggle-lock")]
        public async Task<IActionResult> ToggleLock(string id)
        {
            var result = await _userService.ToggleLockAsync(id, User.GetUserId());
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }
    }
}
