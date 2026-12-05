using Microsoft.AspNetCore.Mvc;
using Orbit.Trust.Application.Services;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Api.Controllers;

/// <summary>
/// DataPrincipalRequest controller for managing Data Principal rights requests.
/// </summary>
[ApiController]
[Route("api/data-principal-requests")]
public class DataPrincipalRequestController : ControllerBase
{
    private readonly IDataPrincipalRequestService _service;

    public DataPrincipalRequestController(IDataPrincipalRequestService service)
    {
        _service = service;
    }

    /// <summary>
    /// Gets all data principal requests.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var requests = await _service.GetAllAsync();
        return Ok(requests);
    }

    /// <summary>
    /// Gets a data principal request by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var request = await _service.GetByIdAsync(id);
        if (request == null)
        {
            return NotFound();
        }
        return Ok(request);
    }

    /// <summary>
    /// Gets a data principal request by request ID.
    /// </summary>
    [HttpGet("reference/{requestId}")]
    public async Task<IActionResult> GetByRequestId(string requestId)
    {
        var request = await _service.GetByRequestIdAsync(requestId);
        if (request == null)
        {
            return NotFound();
        }
        return Ok(request);
    }

    /// <summary>
    /// Gets data principal requests for a data principal.
    /// </summary>
    [HttpGet("principal/{dataPrincipalId}")]
    public async Task<IActionResult> GetByDataPrincipal(string dataPrincipalId)
    {
        var requests = await _service.GetByDataPrincipalAsync(dataPrincipalId);
        return Ok(requests);
    }

    /// <summary>
    /// Gets data principal requests for a product.
    /// </summary>
    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetByProduct(Guid productId)
    {
        var requests = await _service.GetByProductAsync(productId);
        return Ok(requests);
    }

    /// <summary>
    /// Gets data principal requests by status.
    /// </summary>
    [HttpGet("status/{status}")]
    public async Task<IActionResult> GetByStatus(string status)
    {
        var requests = await _service.GetByStatusAsync(status);
        return Ok(requests);
    }

    /// <summary>
    /// Submits a new data principal request.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Submit(DataPrincipalRequest request)
    {
        var result = await _service.SubmitRequestAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Updates the status of a data principal request.
    /// </summary>
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateDataPrincipalRequestStatusRequest request)
    {
        try
        {
            var result = await _service.UpdateStatusAsync(id, request.Status, request.ResolutionSummary, request.RejectionReason);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Assigns a request to an operator.
    /// </summary>
    [HttpPatch("{id}/assign")]
    public async Task<IActionResult> Assign(Guid id, [FromBody] AssignDataPrincipalRequestRequest request)
    {
        try
        {
            var result = await _service.AssignToAsync(id, request.OperatorId);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Deletes a data principal request.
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
/// Request model for updating data principal request status.
/// </summary>
public record UpdateDataPrincipalRequestStatusRequest(
    string Status,
    string? ResolutionSummary = null,
    string? RejectionReason = null);

/// <summary>
/// Request model for assigning a request.
/// </summary>
public record AssignDataPrincipalRequestRequest(Guid OperatorId);