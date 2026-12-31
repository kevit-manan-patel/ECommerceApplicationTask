using ECommerceApplicationTask.Data;
using ECommerceApplicationTask.DTOs;
using ECommerceApplicationTask.Models;
using ECommerceApplicationTask.Services.InterFaces;
using Microsoft.EntityFrameworkCore;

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

        public async Task<List<Product>> GetAllProducts()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<bool> DeleteProduct(int id)
        {

            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return false;
            }

             _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<Product?> GetProductById(int id)
        {
            return await _context.Products.FindAsync(id);
        }
    }
}
