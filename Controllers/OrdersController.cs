using System.Security.Claims;
using Ecommerce.Models.Dtos;
using Ecommerce.Services.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {

        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // Obtain all orders
        // GET /api/orders
        [Authorize(Roles = "ADMIN")]
        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            return Ok(await _orderService.GetOrdersAsync());
        }

        [Authorize]
        [HttpGet("my-orders")]
        public async Task<IActionResult> GetMyOrders()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var orders = await _orderService.GetOrdersByUserAsync(userId);

            return Ok(orders);
        }

        // Obtain one order
        // GET /api/orders/{id}
        [Authorize]
        [HttpGet("{orderId:int}")]
        public async Task<IActionResult> GetOrder(int orderId)
        {

            var order = await _orderService.GetOrderAsync(orderId);
            if (order == null)
                return NotFound();
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Si no es administrador y la orden no le pertenece
            if (!User.IsInRole("ADMIN") && order.UserId != userId)
                return Forbid();
            return Ok(order);
        }

        // Created order
        // POST /api/orders
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateOrder(CreateOrderDto dto)
        {
            var order = await _orderService.CreateOrderAsync(dto);
            return CreatedAtAction(nameof(GetOrder),
                new { orderId = order.OrderId },
                order);
        }

        [Authorize]
        [HttpPatch("{orderId:int}/cancel")]
        public async Task<IActionResult> CancelOrder(int orderId)
        {
            if (!await _orderService.CancelOrderAsync(orderId))
                return BadRequest();
            return NoContent();
        }

        [Authorize(Roles = "ADMIN")]
        [HttpPatch("{orderId:int}/pay")]
        public async Task<IActionResult> PayOrder(int orderId)
        {
            if (!await _orderService.PayOrderAsync(orderId))
                return BadRequest();

            return NoContent();
        }

    }
}
