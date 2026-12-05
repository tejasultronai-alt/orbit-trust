using Microsoft.AspNetCore.Mvc;
using Orbit.Trust.Application.Services;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Api.Controllers;

/// <summary>
/// LegalRequirement controller for managing versioned legal requirements registry.
/// </summary>
[ApiController]
[Route("api/legal-requirements")]
public class LegalRequirementController : ControllerBase
{
    private readonly ILegalRequirementService _service;

    public LegalRequirementController(ILegalRequirementService service)
    {
        _service = service;
    }

    /// <summary>
    /// Gets all legal requirements.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var requirements = await _service.GetAllAsync();
        return Ok(requirements);
    }

    /// <summary>
    /// Gets a legal requirement by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var requirement = await _service.GetByIdAsync(id);
        if (requirement == null)
        {
            return NotFound();
        }
        return Ok(requirement);
    }

    /// <summary>
    /// Gets legal requirements by product.
    /// </summary>
    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetByProduct(Guid productId)
    {
        var requirements = await _service.GetByProductAsync(productId);
        return Ok(requirements);
    }

    /// <summary>
    /// Gets legal requirements by effective date range.
    /// </summary>
    [HttpGet("effective-date-range")]
    public async Task<IActionResult> GetByEffectiveDateRange([FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        var requirements = await _service.GetByEffectiveDateRangeAsync(from, to);
        return Ok(requirements);
    }

    /// <summary>
    /// Gets legal requirements by review status.
    /// </summary>
    [HttpGet("review-status/{status}")]
    public async Task<IActionResult> GetByReviewStatus(string status)
    {
        var requirements = await _service.GetByReviewStatusAsync(status);
        return Ok(requirements);
    }

    /// <summary>
    /// Gets applicable legal requirements for a product as of a specific date.
    /// </summary>
    [HttpGet("applicable")]
    public async Task<IActionResult> GetApplicable([FromQuery] Guid productId, [FromQuery] DateTime asOfDate)
    {
        var requirements = await _service.GetApplicableAsync(productId, asOfDate);
        return Ok(requirements);
    }

    /// <summary>
    /// Creates a new legal requirement.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(LegalRequirement requirement)
    {
        var result = await _service.CreateRequirementAsync(requirement);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Updates a legal requirement.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, LegalRequirement requirement)
    {
        var result = await _service.UpdateAsync(id, requirement);
        if (result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    /// <summary>
    /// Updates review status.
    /// </summary>
    [HttpPatch("{id}/review-status")]
    public async Task<IActionResult> UpdateReviewStatus(Guid id, [FromBody] ReviewStatusRequest request)
    {
        try
        {
            var result = await _service.UpdateReviewStatusAsync(id, request.Status, request.VerifiedAt);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Creates a new version of a legal requirement (marks original as historical).
    /// </summary>
    [HttpPost("{id}/new-version")]
    public async Task<IActionResult> CreateNewVersion(Guid id, [FromBody] LegalRequirement newVersion)
    {
        try
        {
            var result = await _service.CreateNewVersionAsync(id, newVersion);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Deletes a legal requirement.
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

/// <summary>
/// Request model for updating review status.
/// </summary>
public record ReviewStatusRequest(string Status, DateTime? VerifiedAt = null);