using ECommerceApplicationTask.Data;
using ECommerceApplicationTask.DTOs;
using ECommerceApplicationTask.Models;
using ECommerceApplicationTask.Services.InterFaces;

namespace ECommerceApplicationTask.Services
{
    public class ProductService : IProductService
    {

        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Product> InsertProduct(ProductDTO dto)
        {
            var product = new Product
            {
                ProductName = dto.ProductName,
                ProductPrice = dto.ProductPrice,
                ProductDescription = dto.ProductDescription,
                StockQuantity = dto.StockQuantity,
                ImageUrl = dto.ImageUrl,
                ProductRating = dto.ProductRating
            };

            _context.Products.Add(product);

            await _context.SaveChangesAsync();

            return product;
        }
    }
}
