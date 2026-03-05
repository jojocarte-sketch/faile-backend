using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

[ApiController]
[Route("api/save")]
[Authorize]
public class SaveController : ControllerBase
{
    private readonly GameDbContext _context;

    public SaveController(GameDbContext context)
    {
        _context = context;
    }

    [HttpGet("load")]
    public async Task<IActionResult> Load()
    {
        var playerId = int.Parse(User.FindFirst("playerId").Value);

        var player = await _context.Players.FindAsync(playerId);

        if (player == null)
            return NotFound();

        return Ok(player.SaveDataJson);
    }

    [HttpPost("save")]
    public async Task<IActionResult> Save([FromBody] string json)
    {
        var playerId = int.Parse(User.FindFirst("playerId").Value);

        var player = await _context.Players.FindAsync(playerId);

        if (player == null)
            return NotFound();

        player.SaveDataJson = json;
        await _context.SaveChangesAsync();

        return Ok();
    }
}