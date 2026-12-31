using ECommerceApplicationTask.DTOs;
using ECommerceApplicationTask.Services.InterFaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceApplicationTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productService.GetAllProducts();
            return Ok(products);

        }

        [HttpGet("{id:int}")]

        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _productService.GetProductById(id);

            if (product == null)
            {
                return NotFound("Product Not Found");
            }

            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> InsertProducts(ProductDTO dto)
        {

            var product = await _productService.InsertProduct(dto);

            return CreatedAtAction(
                nameof(GetProductById),
                new { id = product.ProductId },
                product);
        }

        [HttpDelete("{id:int}")]    

        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _productService.DeleteProduct(id);
            if(!product)
            {
                return NotFound("Product not found.");
            }

            return Ok("Product Deleted Successfully");
        }
        
    }
}
