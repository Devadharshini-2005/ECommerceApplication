using ECommerce.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController(ECommerceDbContext context, ILogger<HealthController> logger)
    : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        bool connected;
        try
        {
            connected = await context.Database.CanConnectAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Database health check failed.");
            connected = false;
        }

        var response = new
        {
            ApiStatus = "Running",
            DatabaseStatus = connected ? "Connected" : "Disconnected",
            Time = DateTime.UtcNow
        };

        return connected ? Ok(response) : StatusCode(StatusCodes.Status503ServiceUnavailable, response);
    }
}
