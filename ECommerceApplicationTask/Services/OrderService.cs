using ECommerceApplicationTask.Data;
using ECommerceApplicationTask.DTOs;
using ECommerceApplicationTask.Models;
using ECommerceApplicationTask.Services.InterFaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerceApplicationTask.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Order?> Checkout(string userId, CheckoutDTO dto)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.CartItems.Any())
                return null;

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                ShippingAddress = dto.ShippingAddress,
                OrderStatus = "Pending",
                TotalOrderAmount = cart.CartItems.Sum(
                    ci => ci.Product!.ProductPrice * ci.CartItemQuantity)
            };

            foreach (var item in cart.CartItems)
            {
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.CartItemQuantity,
                    UnitPrice = item.Product!.ProductPrice
                });
            }

            _context.Orders.Add(order);

            _context.CartItems.RemoveRange(cart.CartItems);

            await _context.SaveChangesAsync();

            return order;
        }

        public async Task<List<Order>> GetOrders(string userId)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.UserId == userId)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderById(string userId, int id)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o =>
                    o.OrderId == id && o.UserId == userId);
        }
    }
}