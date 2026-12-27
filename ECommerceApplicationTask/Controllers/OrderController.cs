using ECommerceApplicationTask.DTOs;
using ECommerceApplicationTask.Services.InterFaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerceApplicationTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout(CheckoutDTO dto)
        {
            var order = await _orderService.Checkout(GetUserId(), dto);

            if (order == null)
                return BadRequest("Your cart is empty.");

            return Ok(new
            {
                message = "Order placed successfully.",
                order
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var orders = await _orderService.GetOrders(GetUserId());
            return Ok(orders);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _orderService.GetOrderById(GetUserId(), id);

            if (order == null)
                return NotFound("Order not found.");

            return Ok(order);
        }
    }
}