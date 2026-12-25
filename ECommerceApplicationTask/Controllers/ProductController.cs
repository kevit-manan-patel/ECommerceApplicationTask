using ECommerceApplicationTask.Data;
using ECommerceApplicationTask.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceApplicationTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;

        
        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var getProducts = await _context.Products.ToListAsync();
            return Ok(getProducts);
        }

        [HttpDelete("{Id:int}")]
        public async Task<IActionResult> DeleteProducts(int Id)
        {
            var FindId = await _context.Products.FindAsync(Id);

            if(FindId == null)
            {
                return NotFound("Product not Found!!!");
            }

            _context.Products.Remove(FindId);

            await _context.SaveChangesAsync();
                
            return Ok("Record Deleted Succesfully.");
        }

        [HttpPost("")]
        public async Task<IActionResult> InsertProducts(ProductDTO dto)
        {


            await _context.SaveChangesAsync();

            return Ok();
        }

    }
}
