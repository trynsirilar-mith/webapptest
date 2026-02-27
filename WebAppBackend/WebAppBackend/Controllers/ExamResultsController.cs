using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAppBackend.data;
using WebAppBackend.models;

namespace WebAppBackend.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ExamResultsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ExamResultsController(AppDbContext context) { _context = context; }

        [HttpPost]
        public async Task<IActionResult> SaveResult(ExamResult result)
        {
            _context.ExamResults.Add(result);
            await _context.SaveChangesAsync();
            return Ok(result);
        }
    }
}
