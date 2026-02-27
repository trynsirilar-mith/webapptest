using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAppBackend.data;
using WebAppBackend.models;
using Microsoft.EntityFrameworkCore;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class ProfilesController : ControllerBase
{
    private readonly AppDbContext _context;
    public ProfilesController(AppDbContext context) { _context = context; }

    [HttpPost]
    public async Task<IActionResult> CreateProfile(UserProfile profile)
    {
        _context.UserProfiles.Add(profile);
        await _context.SaveChangesAsync();
        return Ok(new { id = profile.Id, message = "save data success" });
    }
}