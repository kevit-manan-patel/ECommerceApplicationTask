using ECommerceApplicationTask.DTOs;
using ECommerceApplicationTask.Models;

namespace ECommerceApplicationTask.Services.InterFaces
{
    public interface ICartService
    {
        Task<Cart> GetCart(string userId);
        Task<bool> AddToCart(string userId, AddToCartDTO dto);
        Task<bool> UpdateCart(string userId, UpdateCartDTO dto);
        Task<bool> RemoveFromCart(string userId, int productId);
    }
}