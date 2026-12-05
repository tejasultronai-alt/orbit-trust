using Microsoft.AspNetCore.Mvc;

namespace Orbit.Trust.Api.Controllers;

/// <summary>
/// Health check endpoint.
/// </summary>
[ApiController]
[Route("[controller]")]
public class HealthController : ControllerBase
{
    /// <summary>
    /// Returns the health status of the service.
    /// </summary>
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { status = "healthy", time = DateTime.UtcNow });
    }
}