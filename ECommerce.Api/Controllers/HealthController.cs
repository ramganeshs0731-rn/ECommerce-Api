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
    public async Task<ActionResult<HealthCheckResponse>> Get()
    {
        var canConnectDb = await _dbContext.Database.CanConnectAsync();

        if (!canConnectDb)
        {
            return StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                new HealthCheckResponse("ok", "unreachable")
            );
        }

        return Ok(new HealthCheckResponse("ok", "connected"));
    }
}

public sealed record HealthCheckResponse(string Api, string Database);