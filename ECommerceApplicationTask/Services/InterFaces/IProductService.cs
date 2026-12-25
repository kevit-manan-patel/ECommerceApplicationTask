using ECommerceApplicationTask.Models;
using ECommerceApplicationTask.DTOs;
namespace ECommerceApplicationTask.Services.InterFaces
{
    public interface IProductService
    {
        Task<Product> InsertProduct(ProductDTO dto);
    }
}
