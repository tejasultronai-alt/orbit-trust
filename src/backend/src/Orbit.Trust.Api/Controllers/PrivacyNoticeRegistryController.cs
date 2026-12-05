using Microsoft.AspNetCore.Mvc;
using Orbit.Trust.Application.Services;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Api.Controllers;

/// <summary>
/// PrivacyNoticeRegistry controller for managing versioned privacy notices.
/// </summary>
[ApiController]
[Route("api/privacy-notices")]
public class PrivacyNoticeRegistryController : ControllerBase
{
    private readonly IPrivacyNoticeRegistryService _service;

    public PrivacyNoticeRegistryController(IPrivacyNoticeRegistryService service)
    {
        _service = service;
    }

    /// <summary>
    /// Gets all privacy notices.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var notices = await _service.GetAllAsync();
        return Ok(notices);
    }

    /// <summary>
    /// Gets a privacy notice by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var notice = await _service.GetByIdAsync(id);
        if (notice == null)
        {
            return NotFound();
        }
        return Ok(notice);
    }

    /// <summary>
    /// Gets privacy notices by product.
    /// </summary>
    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetByProduct(Guid productId)
    {
        var notices = await _service.GetByProductAsync(productId);
        return Ok(notices);
    }

    /// <summary>
    /// Gets the active privacy notice version for a product.
    /// </summary>
    [HttpGet("product/{productId}/active")]
    public async Task<IActionResult> GetActive(Guid productId, [FromQuery] string language = "en")
    {
        var notice = await _service.GetActiveVersionAsync(productId, language);
        if (notice == null)
        {
            return NotFound("No active privacy notice found.");
        }
        return Ok(notice);
    }

    /// <summary>
    /// Gets a specific version of a privacy notice.
    /// </summary>
    [HttpGet("product/{productId}/version/{version}")]
    public async Task<IActionResult> GetByVersion(Guid productId, string version, [FromQuery] string language = "en")
    {
        var notice = await _service.GetByVersionAsync(productId, version, language);
        if (notice == null)
        {
            return NotFound();
        }
        return Ok(notice);
    }

    /// <summary>
    /// Gets published privacy notices for a product.
    /// </summary>
    [HttpGet("product/{productId}/published")]
    public async Task<IActionResult> GetPublished(Guid productId)
    {
        var notices = await _service.GetPublishedAsync(productId);
        return Ok(notices);
    }

    /// <summary>
    /// Creates a new privacy notice version.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(PrivacyNoticeRegistry notice)
    {
        var result = await _service.CreateAsync(notice);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Updates a privacy notice.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, PrivacyNoticeRegistry notice)
    {
        var result = await _service.UpdateAsync(id, notice);
        if (result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    /// <summary>
    /// Publishes a privacy notice (makes it active).
    /// </summary>
    [HttpPost("{id}/publish")]
    public async Task<IActionResult> Publish(Guid id)
    {
        try
        {
            var result = await _service.PublishAsync(id);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Deprecates a privacy notice.
    /// </summary>
    [HttpPost("{id}/deprecate")]
    public async Task<IActionResult> Deprecate(Guid id)
    {
        try
        {
            var result = await _service.DeprecateAsync(id);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Deletes a privacy notice.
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