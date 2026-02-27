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
    public class CommentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CommentsController(AppDbContext context) { _context = context; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PostComment>>> GetComments()
            => await _context.PostComments.OrderBy(c => c.CreatedAt).ToListAsync();

        [HttpPost]
        public async Task<IActionResult> AddComment(PostComment comment)
        {
            _context.PostComments.Add(comment);
            await _context.SaveChangesAsync();
            return Ok(comment);
        }
    }
}
