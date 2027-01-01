using ECommerceApplicationTask.Models;
using ECommerceApplicationTask.DTOs;
namespace ECommerceApplicationTask.Services.InterFaces
{
    public interface IProductService
    {
        Task<Product> InsertProduct(ProductDTO dto);

        Task<List<ProductDTO>> GetAllProducts();

        Task<Product?> GetProductById(int id);

        Task<bool> DeleteProduct(int id);
    }
}
