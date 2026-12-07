using Microsoft.AspNetCore.Mvc;
using ECommerce.Api.Data;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;

    public HealthController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var canConnectDb = await _dbContext.Database.CanConnectAsync();
        if (!canConnectDb)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                api = "ok",
                database = "unreachable"
            });
        }

        return Ok(new
        {
            api = "ok",
            database = "connected"
        });
    }
}