using ECommerceApplicationTask.Data;
using ECommerceApplicationTask.DTOs;
using ECommerceApplicationTask.Models;
using ECommerceApplicationTask.Services.InterFaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerceApplicationTask.Services
{
    public class CartService : ICartService
    {
        private readonly AppDbContext _context;

        public CartService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Cart> GetCart(string userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return cart;
        }

        public async Task<bool> AddToCart(string userId, AddToCartDTO dto)
        {
            var product = await _context.Products.FindAsync(dto.ProductId);

            if (product == null)
                return false;

            var cart = await GetCart(userId);

            var existingItem = cart.CartItems
                .FirstOrDefault(ci => ci.ProductId == dto.ProductId);

            if (existingItem != null)
            {
                existingItem.CartItemQuantity += dto.Quantity;
            }
            else
            {
                cart.CartItems.Add(new CartItem
                {
                    ProductId = dto.ProductId,
                    CartItemQuantity = dto.Quantity
                });
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateCart(string userId, UpdateCartDTO dto)
        {
            var cart = await GetCart(userId);

            var item = cart.CartItems
                .FirstOrDefault(ci => ci.ProductId == dto.ProductId);

            if (item == null)
                return false;

            item.CartItemQuantity = dto.Quantity;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveFromCart(string userId, int productId)
        {
            var cart = await GetCart(userId);

            var item = cart.CartItems
                .FirstOrDefault(ci => ci.ProductId == productId);

            if (item == null)
                return false;

            _context.CartItems.Remove(item);

            await _context.SaveChangesAsync();
            return true;
        }
    }
}