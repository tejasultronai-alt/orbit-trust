using Microsoft.AspNetCore.Mvc;
using Orbit.Trust.Application.Services;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Api.Controllers;

/// <summary>
/// SecurityIncident controller for managing security incidents and personal data breaches.
/// </summary>
[ApiController]
[Route("api/security-incidents")]
public class SecurityIncidentController : ControllerBase
{
    private readonly ISecurityIncidentService _service;

    public SecurityIncidentController(ISecurityIncidentService service)
    {
        _service = service;
    }

    /// <summary>
    /// Gets all security incidents.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var incidents = await _service.GetAllAsync();
        return Ok(incidents);
    }

    /// <summary>
    /// Gets a security incident by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var incident = await _service.GetByIdAsync(id);
        if (incident == null)
        {
            return NotFound();
        }
        return Ok(incident);
    }

    /// <summary>
    /// Gets a security incident by incident ID.
    /// </summary>
    [HttpGet("reference/{incidentId}")]
    public async Task<IActionResult> GetByIncidentId(string incidentId)
    {
        var incident = await _service.GetByIncidentIdAsync(incidentId);
        if (incident == null)
        {
            return NotFound();
        }
        return Ok(incident);
    }

    /// <summary>
    /// Gets security incidents by product.
    /// </summary>
    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetByProduct(Guid productId)
    {
        var incidents = await _service.GetByProductAsync(productId);
        return Ok(incidents);
    }

    /// <summary>
    /// Gets security incidents by status.
    /// </summary>
    [HttpGet("status/{status}")]
    public async Task<IActionResult> GetByStatus(string status)
    {
        var incidents = await _service.GetByStatusAsync(status);
        return Ok(incidents);
    }

    /// <summary>
    /// Reports a new security incident.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Report(SecurityIncident incident)
    {
        var result = await _service.ReportIncidentAsync(incident);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Updates security incident status.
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
    /// Adds containment measures.
    /// </summary>
    [HttpPatch("{id}/containment")]
    public async Task<IActionResult> AddContainment(Guid id, [FromBody] SecurityIncidentContainmentRequest request)
    {
        try
        {
            var result = await _service.AddContainmentMeasuresAsync(id, request.Measures);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Adds root cause analysis.
    /// </summary>
    [HttpPatch("{id}/root-cause")]
    public async Task<IActionResult> AddRootCause(Guid id, [FromBody] SecurityIncidentRootCauseRequest request)
    {
        try
        {
            var result = await _service.AddRootCauseAsync(id, request.RootCause);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Adds remediation actions.
    /// </summary>
    [HttpPatch("{id}/remediation")]
    public async Task<IActionResult> AddRemediation(Guid id, [FromBody] SecurityIncidentRemediationRequest request)
    {
        try
        {
            var result = await _service.AddRemediationAsync(id, request.Remediation);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Notifies the Board.
    /// </summary>
    [HttpPost("{id}/notify-board")]
    public async Task<IActionResult> NotifyBoard(Guid id)
    {
        try
        {
            var result = await _service.NotifyBoardAsync(id);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Notifies regulatory authority.
    /// </summary>
    [HttpPost("{id}/notify-regulatory")]
    public async Task<IActionResult> NotifyRegulatory(Guid id, [FromBody] SecurityIncidentNotifyRegulatoryRequest request)
    {
        try
        {
            var result = await _service.NotifyRegulatoryAuthorityAsync(id, request.ReferenceNumber);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Creates a personal data breach record.
    /// </summary>
    [HttpPost("{id}/breach")]
    public async Task<IActionResult> CreateBreach(Guid id, [FromBody] PersonalDataBreach breach)
    {
        breach.SecurityIncidentId = id;
        var result = await _service.CreateBreachRecordAsync(breach);
        return CreatedAtAction(nameof(GetBreach), new { id = result.Id }, result);
    }

    /// <summary>
    /// Gets the personal data breach for an incident.
    /// </summary>
    [HttpGet("{id}/breach")]
    public async Task<IActionResult> GetBreach(Guid id)
    {
        var breach = await _service.GetBreachByIncidentAsync(id);
        if (breach == null)
        {
            return NotFound();
        }
        return Ok(breach);
    }

    /// <summary>
    /// Deletes a security incident.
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
/// Request model for updating security incident status.
/// </summary>
public record UpdateSecurityIncidentStatusRequest(string Status);

/// <summary>
/// Request model for containment measures.
/// </summary>
public record SecurityIncidentContainmentRequest(string Measures);

/// <summary>
/// Request model for root cause.
/// </summary>
public record SecurityIncidentRootCauseRequest(string RootCause);

/// <summary>
/// Request model for remediation.
/// </summary>
public record SecurityIncidentRemediationRequest(string Remediation);

/// <summary>
/// Request model for regulatory notification.
/// </summary>
public record SecurityIncidentNotifyRegulatoryRequest(string ReferenceNumber);