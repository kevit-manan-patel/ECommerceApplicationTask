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
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var cart = await _cartService.GetCart(GetUserId());
            return Ok(cart);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddToCart(AddToCartDTO dto)
        {
            var result = await _cartService.AddToCart(GetUserId(), dto);

            if (!result)
                return NotFound("Product not found.");

            return Ok("Product added to cart.");
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateCart(UpdateCartDTO dto)
        {
            var result = await _cartService.UpdateCart(GetUserId(), dto);

            if (!result)
                return NotFound("Cart item not found.");

            return Ok("Cart updated successfully.");
        }

        [HttpDelete("remove/{productId:int}")]
        public async Task<IActionResult> RemoveFromCart(int productId)
        {
            var result = await _cartService.RemoveFromCart(
                GetUserId(), productId);

            if (!result)
                return NotFound("Cart item not found.");

            return Ok("Product removed from cart.");
        }
    }
}