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
    public class ExamsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ExamsController(AppDbContext context) { _context = context; }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExamQuestion>>> GetExams()
            => await _context.ExamQuestions.OrderBy(q => q.OrderNumber).ToListAsync();

        [HttpPost]
        public async Task<IActionResult> AddExam(ExamQuestion exam)
        {
            // กำหนดลำดับล่าสุด
            var count = await _context.ExamQuestions.CountAsync();
            exam.OrderNumber = count + 1;

            _context.ExamQuestions.Add(exam);
            await _context.SaveChangesAsync();
            return Ok(exam);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExam(int id)
        {
            var exam = await _context.ExamQuestions.FindAsync(id);
            if (exam == null) return NotFound();

            _context.ExamQuestions.Remove(exam);
            await _context.SaveChangesAsync();

            // Running Number ข้อสอบใหม่ 
            var remainingExams = await _context.ExamQuestions.OrderBy(q => q.OrderNumber).ToListAsync();
            for (int i = 0; i < remainingExams.Count; i++)
            {
                remainingExams[i].OrderNumber = i + 1;
            }
            await _context.SaveChangesAsync();

            return Ok(new { message = "ลบข้อสอบและเรียงลำดับใหม่สำเร็จ" });
        }
    }
}
