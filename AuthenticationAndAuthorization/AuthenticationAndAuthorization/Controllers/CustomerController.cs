using AuthenticationAndAuthorization.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationAndAuthorization.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Customer")] // Yeh poore controller ko secure karta hai
    public class CustomerController : ControllerBase
    {

        private readonly ApplicationDbContext _context;
        public CustomerController(ApplicationDbContext context)
        {
            _context = context;
        }


        // ✅ GET: All Products
        [HttpGet("GetAllProducts")]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _context.Products.ToListAsync();
            return Ok(products);
        }


        // ✅ GET: Product by Id
        [HttpGet("GetProductById/{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound("Product not found");
            return Ok(product);
        }


        // ✅ POST: Add to Cart
        [HttpPost("AddToCart")]
        [Authorize(Policy = "RealCustomerOnly")] // sirf real customers access karenge
        public IActionResult AddToCart()
        {
            // Simple message return karenge, actual database operation abhi nahi
            return Ok("Product added to cart successfully!");
        }


    }
}
