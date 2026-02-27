using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppBackend.data;
using WebAppBackend.models;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class ItemsController : ControllerBase
{
    private readonly AppDbContext _context;
    public ItemsController(AppDbContext context) { _context = context; }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Item>>> GetItems() => await _context.Items.ToListAsync();

    [HttpPost("update-status")]
    public async Task<IActionResult> UpdateStatus(UpdateStatusRequest req)
    {
        var items = await _context.Items.Where(i => req.Ids.Contains(i.Id)).ToListAsync();
        foreach (var item in items)
        {
            if (item.Status == "อนุมัติ" && req.Status == "อนุมัติ") continue;

            item.Status = req.Status;
            item.Reason = req.Reason;
        }
        await _context.SaveChangesAsync();
        return Ok(new { message = "อัปเดตสถานะสำเร็จ" });
    }
}

public class UpdateStatusRequest
{
    public List<int> Ids { get; set; } = new();
    public string Status { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}