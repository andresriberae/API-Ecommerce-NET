using Ecommerce.Models.Dtos;
using Ecommerce.Services.IService;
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
        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            return Ok(await _orderService.GetOrdersAsync());
        }

        // Obtain one order
        // GET /api/orders/{id}
        [HttpGet("{orderId:int}")]
        public async Task<IActionResult> GetOrder(int orderId)
        {
            var order = await _orderService.GetOrderAsync(orderId);
            if (order == null)
                return NotFound();
            return Ok(order);
        }

        // Create buy or Order
        // POST /api/orders
        [HttpPost]
        public async Task<IActionResult> CreateOrder(CreateOrderDto dto)
        {
            var order = await _orderService.CreateOrderAsync(dto);
            return CreatedAtAction(nameof(GetOrder),
                new { orderId = order.OrderId },
                order);
        }

        [HttpPatch("{orderId:int}/cancel")]
        public async Task<IActionResult> CancelOrder(int orderId)
        {
            if (!await _orderService.CancelOrderAsync(orderId))
                return BadRequest();
            return NoContent();
        }

    }
}
