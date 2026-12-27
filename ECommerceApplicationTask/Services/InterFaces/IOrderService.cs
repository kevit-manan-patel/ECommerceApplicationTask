using ECommerceApplicationTask.DTOs;
using ECommerceApplicationTask.Models;

namespace ECommerceApplicationTask.Services.InterFaces
{
    public interface IOrderService
    {
        Task<Order?> Checkout(string userId, CheckoutDTO dto);
        Task<List<Order>> GetOrders(string userId);
        Task<Order?> GetOrderById(string userId, int id);
    }
}