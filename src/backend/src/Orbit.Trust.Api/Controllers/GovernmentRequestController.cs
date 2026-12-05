using Microsoft.AspNetCore.Mvc;
using Orbit.Trust.Application.Services;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Api.Controllers;

/// <summary>
/// GovernmentRequest controller for managing government/regulatory requests and evidence exports.
/// </summary>
[ApiController]
[Route("api/government-requests")]
public class GovernmentRequestController : ControllerBase
{
    private readonly IGovernmentRequestService _service;

    public GovernmentRequestController(IGovernmentRequestService service)
    {
        _service = service;
    }

    /// <summary>
    /// Gets all government requests.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var requests = await _service.GetAllAsync();
        return Ok(requests);
    }

    /// <summary>
    /// Gets a government request by ID.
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
    /// Gets a government request by request ID.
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
    /// Gets government requests by product.
    /// </summary>
    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetByProduct(Guid productId)
    {
        var requests = await _service.GetByProductAsync(productId);
        return Ok(requests);
    }

    /// <summary>
    /// Gets government requests by status.
    /// </summary>
    [HttpGet("status/{status}")]
    public async Task<IActionResult> GetByStatus(string status)
    {
        var requests = await _service.GetByStatusAsync(status);
        return Ok(requests);
    }

    /// <summary>
    /// Registers a new government request.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Register(GovernmentRequest request)
    {
        var result = await _service.RegisterRequestAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Updates government request status.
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
    /// Approves a government request.
    /// </summary>
    [HttpPost("{id}/approve")]
    public async Task<IActionResult> Approve(Guid id, [FromBody] ApproveGovernmentRequestRequest request)
    {
        try
        {
            var result = await _service.ApproveRequestAsync(id, request.ApproverId, request.LegalBasis, request.ApprovalDetails);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Rejects a government request.
    /// </summary>
    [HttpPost("{id}/reject")]
    public async Task<IActionResult> Reject(Guid id, [FromBody] RejectGovernmentRequestRequest request)
    {
        try
        {
            var result = await _service.RejectRequestAsync(id, request.ReviewerId, request.RejectionReason);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Records a disclosure.
    /// </summary>
    [HttpPost("{id}/disclose")]
    public async Task<IActionResult> Disclose(Guid id, [FromBody] DiscloseGovernmentRequestRequest request)
    {
        try
        {
            var result = await _service.RecordDisclosureAsync(id, request.DisclosureMethod, request.EvidenceManifest, request.DeliveryAcknowledgement);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Creates an evidence export.
    /// </summary>
    [HttpPost("exports")]
    public async Task<IActionResult> CreateExport(EvidenceExport export)
    {
        var result = await _service.CreateEvidenceExportAsync(export);
        return CreatedAtAction(nameof(GetExport), new { exportId = result.Id }, result);
    }

    /// <summary>
    /// Gets an evidence export.
    /// </summary>
    [HttpGet("exports/{exportId}")]
    public async Task<IActionResult> GetExport(Guid exportId)
    {
        var export = await _service.GetEvidenceExportAsync(exportId);
        if (export == null)
        {
            return NotFound();
        }
        return Ok(export);
    }

    /// <summary>
    /// Approves an evidence export.
    /// </summary>
    [HttpPost("exports/{exportId}/approve")]
    public async Task<IActionResult> ApproveExport(Guid exportId, [FromBody] ApproveEvidenceExportRequest request)
    {
        try
        {
            var result = await _service.ApproveExportAsync(exportId, request.ApproverId);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Records an export download.
    /// </summary>
    [HttpPost("exports/{exportId}/download")]
    public async Task<IActionResult> RecordDownload(Guid exportId)
    {
        try
        {
            var result = await _service.RecordDownloadAsync(exportId);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Deletes a government request.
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
/// Request model for updating government request status.
/// </summary>
public record UpdateGovernmentRequestStatusRequest(string Status);

/// <summary>
/// Request model for approving a government request.
/// </summary>
public record ApproveGovernmentRequestRequest(Guid ApproverId, string LegalBasis, string ApprovalDetails);

/// <summary>
/// Request model for rejecting a government request.
/// </summary>
public record RejectGovernmentRequestRequest(Guid ReviewerId, string RejectionReason);

/// <summary>
/// Request model for recording disclosure.
/// </summary>
public record DiscloseGovernmentRequestRequest(string DisclosureMethod, string EvidenceManifest, string DeliveryAcknowledgement);

/// <summary>
/// Request model for approving an evidence export.
/// </summary>
public record ApproveEvidenceExportRequest(Guid ApproverId);