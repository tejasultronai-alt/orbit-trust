using Microsoft.AspNetCore.Mvc;
using Orbit.Trust.Application.Services;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Api.Controllers;

/// <summary>
/// ProcessingActivity controller for managing processing activities with legal role assessment.
/// </summary>
[ApiController]
[Route("api/processing-activities")]
public class ProcessingActivityController : ControllerBase
{
    private readonly IProcessingActivityService _service;

    public ProcessingActivityController(IProcessingActivityService service)
    {
        _service = service;
    }

    /// <summary>
    /// Gets all processing activities.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var activities = await _service.GetAllAsync();
        return Ok(activities);
    }

    /// <summary>
    /// Gets a processing activity by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var activity = await _service.GetByIdAsync(id);
        if (activity == null)
        {
            return NotFound();
        }
        return Ok(activity);
    }

    /// <summary>
    /// Gets processing activities by product.
    /// </summary>
    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetByProduct(Guid productId)
    {
        var activities = await _service.GetByProductAsync(productId);
        return Ok(activities);
    }

    /// <summary>
    /// Gets processing activities by organization.
    /// </summary>
    [HttpGet("organization/{organizationId}")]
    public async Task<IActionResult> GetByOrganization(Guid organizationId)
    {
        var activities = await _service.GetByOrganizationAsync(organizationId);
        return Ok(activities);
    }

    /// <summary>
    /// Gets processing activities by legal role.
    /// </summary>
    [HttpGet("legal-role/{legalRole}")]
    public async Task<IActionResult> GetByLegalRole(string legalRole)
    {
        var activities = await _service.GetByLegalRoleAsync(legalRole);
        return Ok(activities);
    }

    /// <summary>
    /// Creates a new processing activity.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(ProcessingActivity activity)
    {
        var result = await _service.CreateAsync(activity);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Updates a processing activity.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, ProcessingActivity activity)
    {
        var result = await _service.UpdateAsync(id, activity);
        if (result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    /// <summary>
    /// Deletes a processing activity.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _service.DeleteAsync(id);
        if (!result)
        {
            return NotFound();
        }
        return NoContent();
    }
}