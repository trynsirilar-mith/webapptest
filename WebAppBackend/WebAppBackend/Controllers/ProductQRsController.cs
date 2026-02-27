using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppBackend.data;
using WebAppBackend.models;

namespace WebAppBackend.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductQRsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ProductQRsController(AppDbContext context) { _context = context; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductQR>>> GetProducts() => await _context.ProductQRs.ToListAsync();

        [HttpPost]
        public async Task<IActionResult> AddProduct(ProductQR product)
        {
            // รหัสสินค้าห้ามซ้ำกัน 
            if (await _context.ProductQRs.AnyAsync(p => p.Code == product.Code))
            {
                return BadRequest(new { message = "รหัสสินค้านี้มีอยู่ในระบบแล้ว" });
            }

            _context.ProductQRs.Add(product);
            await _context.SaveChangesAsync();
            return Ok(product);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.ProductQRs.FindAsync(id);
            if (product == null) return NotFound();
            _context.ProductQRs.Remove(product);
            await _context.SaveChangesAsync();
            return Ok(new { message = "ลบข้อมูลสำเร็จ" });
        }
    }
}
