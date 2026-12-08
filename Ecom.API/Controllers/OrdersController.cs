using Ecom.API.Extensions;
using Ecom.Core.Contracts.Order;
using Ecom.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderRequest request)
        {
            var result = await _orderService.CreateAsync(User.GetUserId(), request);
            return result.IsSuccess
                ? CreatedAtAction(nameof(Get), new { id = result.Value.Id }, result.Value)
                : result.ToProblem();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] OrderQuery query)
        {
            return Ok(await _orderService.GetUserOrdersAsync(User.GetUserId(), query));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _orderService.GetUserOrderAsync(User.GetUserId(), id);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _orderService.CancelAsync(User.GetUserId(), id);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

        [HttpPost("{id:int}/pay")]
        public async Task<IActionResult> Pay(int id, PayOrderRequest request)
        {
            var result = await _orderService.PayAsync(User.GetUserId(), id, request);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
    }
}
