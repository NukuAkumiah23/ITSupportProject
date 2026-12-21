using ITSupportAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITSupportAPI.Controllers;

[ApiController]
[Route("health")]
public class HealthController : ControllerBase
{
    private readonly AppDbContext _context;

    public HealthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetHealth()
    {
        var databaseConnected = await _context.Database.CanConnectAsync();

        if (!databaseConnected)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                Status = "Unhealthy",
                Api = "Running",
                Database = "Disconnected"
            });
        }

        return Ok(new
        {
            Status = "Healthy",
            Api = "Running",
            Database = "Connected"
        });
    }
}
