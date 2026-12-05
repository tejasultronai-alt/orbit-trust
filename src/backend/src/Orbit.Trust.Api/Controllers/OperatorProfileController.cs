using Microsoft.AspNetCore.Mvc;
using Orbit.Trust.Application.Services;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Api.Controllers;

/// <summary>
/// OperatorProfile controller for managing individual proprietor business identity.
/// </summary>
[ApiController]
[Route("api/operator-profile")]
public class OperatorProfileController : ControllerBase
{
    private readonly IOperatorProfileService _service;

    public OperatorProfileController(IOperatorProfileService service)
    {
        _service = service;
    }

    /// <summary>
    /// Gets the default operator profile (singleton).
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var profile = await _service.GetDefaultAsync();
        if (profile == null)
        {
            return NotFound("Operator profile not configured.");
        }
        return Ok(profile);
    }

    /// <summary>
    /// Creates or updates the default operator profile.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateOrUpdate(OperatorProfile profile)
    {
        var result = await _service.CreateOrUpdateDefaultAsync(profile);
        return CreatedAtAction(nameof(Get), result);
    }
}