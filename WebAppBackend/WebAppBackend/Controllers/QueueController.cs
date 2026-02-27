using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAppBackend.data;
using WebAppBackend.models;

namespace WebAppBackend.Controllers
{

        [Authorize]
        [Route("api/[controller]")]
        [ApiController]
        public class QueueController : ControllerBase
        {
            private readonly AppDbContext _context;
            private static readonly object _lock = new object(); // ป้องกันการกดพร้อมกัน 

            public QueueController(AppDbContext context) { _context = context; }

            [HttpPost("generate")]
            public async Task<IActionResult> GenerateQueue()
            {
                lock (_lock) // ล็อกไว้ให้เข้าได้ทีละ Thread
                {
                    var lastQueue = _context.Queues.OrderByDescending(q => q.Id).FirstOrDefault();
                    string nextLetter = "A";
                    int nextNumber = 0;

                    if (lastQueue != null)
                    {
                        if (lastQueue.Number < 9)
                        {
                            nextNumber = lastQueue.Number + 1;
                            nextLetter = lastQueue.Letter;
                        }
                        else
                        {
                            char currentLetter = lastQueue.Letter[0];
                            nextLetter = ((char)(currentLetter + 1)).ToString();
                            nextNumber = 0;
                        }
                    }

                    var newQueue = new QueueRecord { Letter = nextLetter, Number = nextNumber };
                    _context.Queues.Add(newQueue);
                    _context.SaveChanges();

                    return Ok(new
                    {
                        queueNumber = $"{nextLetter}{nextNumber}",
                        date = newQueue.CreatedAt.ToString("dd/MM/yyyy"),
                        time = newQueue.CreatedAt.ToString("HH:mm น.")
                    });
                }
            }

            [HttpPost("reset")]
            public async Task<IActionResult> ResetQueue()
            {
                _context.Queues.RemoveRange(_context.Queues); 
                await _context.SaveChangesAsync();
                return Ok(new { message = "ล้างคิวเรียบร้อย", queueNumber = "00" });
            }
        }
    }

