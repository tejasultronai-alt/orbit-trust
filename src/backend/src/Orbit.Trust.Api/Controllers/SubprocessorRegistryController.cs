using Microsoft.AspNetCore.Mvc;
using Orbit.Trust.Application.Services;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Api.Controllers;

/// <summary>
/// SubprocessorRegistry controller for managing subprocessor registry.
/// </summary>
[ApiController]
[Route("api/subprocessors")]
public class SubprocessorRegistryController : ControllerBase
{
    private readonly ISubprocessorRegistryService _service;

    public SubprocessorRegistryController(ISubprocessorRegistryService service)
    {
        _service = service;
    }

    /// <summary>
    /// Gets all subprocessors.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var subprocessors = await _service.GetAllAsync();
        return Ok(subprocessors);
    }

    /// <summary>
    /// Gets a subprocessor by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var subprocessor = await _service.GetByIdAsync(id);
        if (subprocessor == null)
        {
            return NotFound();
        }
        return Ok(subprocessor);
    }

    /// <summary>
    /// Gets subprocessors by DPA.
    /// </summary>
    [HttpGet("dpa/{dpaId}")]
    public async Task<IActionResult> GetByDpa(Guid dpaId)
    {
        var subprocessors = await _service.GetByDpaAsync(dpaId);
        return Ok(subprocessors);
    }

    /// <summary>
    /// Gets a subprocessor by name within a DPA.
    /// </summary>
    [HttpGet("dpa/{dpaId}/by-name/{name}")]
    public async Task<IActionResult> GetByName(Guid dpaId, string name)
    {
        var subprocessor = await _service.GetByNameAsync(dpaId, name);
        if (subprocessor == null)
        {
            return NotFound();
        }
        return Ok(subprocessor);
    }

    /// <summary>
    /// Registers a new subprocessor.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Register(SubprocessorRegistry subprocessor)
    {
        var result = await _service.RegisterSubprocessorAsync(subprocessor);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Updates a subprocessor.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, SubprocessorRegistry subprocessor)
    {
        var result = await _service.UpdateAsync(id, subprocessor);
        if (result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    /// <summary>
    /// Updates subprocessor status.
    /// </summary>
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateStatusRequest request)
    {
        try
        {
            var result = await _service.UpdateStatusAsync(id, request.Status);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Marks subprocessor DPA as signed.
    /// </summary>
    [HttpPatch("{id}/dpa-signed")]
    public async Task<IActionResult> MarkDpaSigned(Guid id, [FromBody] SubprocessorDpaSignedRequest request)
    {
        try
        {
            var result = await _service.MarkDpaSignedAsync(id, request.SignedDate);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Notifies Data Principals about new subprocessor.
    /// </summary>
    [HttpPatch("{id}/notify")]
    public async Task<IActionResult> NotifyDataPrincipals(Guid id)
    {
        try
        {
            var result = await _service.NotifyDataPrincipalsAsync(id);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Deletes a subprocessor.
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
/// Request model for updating subprocessor status.
/// </summary>
public record UpdateSubprocessorStatusRequest(string Status);

/// <summary>
/// Request model for marking DPA as signed.
/// </summary>
public record SubprocessorDpaSignedRequest(DateTime SignedDate);