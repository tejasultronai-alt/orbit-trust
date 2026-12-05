using Microsoft.AspNetCore.Mvc;
using Orbit.Trust.Application.Services;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Api.Controllers;

/// <summary>
/// ComplianceEvidence controller for the central compliance evidence dashboard.
/// </summary>
[ApiController]
[Route("api/compliance-evidence")]
public class ComplianceEvidenceController : ControllerBase
{
    private readonly IComplianceEvidenceService _service;

    public ComplianceEvidenceController(IComplianceEvidenceService service)
    {
        _service = service;
    }

    /// <summary>
    /// Gets all compliance evidence.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var evidence = await _service.GetAllAsync();
        return Ok(evidence);
    }

    /// <summary>
    /// Gets a compliance evidence item by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var evidence = await _service.GetByIdAsync(id);
        if (evidence == null)
        {
            return NotFound();
        }
        return Ok(evidence);
    }

    /// <summary>
    /// Gets compliance evidence by product.
    /// </summary>
    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetByProduct(Guid productId)
    {
        var evidence = await _service.GetByProductAsync(productId);
        return Ok(evidence);
    }

    /// <summary>
    /// Gets compliance evidence by tenant.
    /// </summary>
    [HttpGet("tenant/{tenantId}")]
    public async Task<IActionResult> GetByTenant(Guid tenantId)
    {
        var evidence = await _service.GetByTenantAsync(tenantId);
        return Ok(evidence);
    }

    /// <summary>
    /// Gets compliance evidence by customer.
    /// </summary>
    [HttpGet("customer/{customerId}")]
    public async Task<IActionResult> GetByCustomer(Guid customerId)
    {
        var evidence = await _service.GetByCustomerAsync(customerId);
        return Ok(evidence);
    }

    /// <summary>
    /// Gets compliance evidence by status.
    /// </summary>
    [HttpGet("status/{status}")]
    public async Task<IActionResult> GetByStatus(string status)
    {
        var evidence = await _service.GetByStatusAsync(status);
        return Ok(evidence);
    }

    /// <summary>
    /// Gets compliance evidence by date range.
    /// </summary>
    [HttpGet("date-range")]
    public async Task<IActionResult> GetByDateRange([FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        var evidence = await _service.GetByDateRangeAsync(from, to);
        return Ok(evidence);
    }

    /// <summary>
    /// Gets compliance evidence by legal role.
    /// </summary>
    [HttpGet("legal-role/{legalRole}")]
    public async Task<IActionResult> GetByLegalRole(string legalRole)
    {
        var evidence = await _service.GetByLegalRoleAsync(legalRole);
        return Ok(evidence);
    }

    /// <summary>
    /// Gets the compliance dashboard with filters.
    /// </summary>
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard(
        [FromQuery] Guid? productId = null,
        [FromQuery] Guid? tenantId = null,
        [FromQuery] Guid? customerId = null,
        [FromQuery] string? status = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null)
    {
        var evidence = await _service.GetDashboardAsync(productId, tenantId, customerId, status, from, to);
        return Ok(evidence);
    }

    /// <summary>
    /// Registers new compliance evidence.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Register(ComplianceEvidence evidence)
    {
        var result = await _service.RegisterEvidenceAsync(evidence);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Updates a compliance evidence item.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, ComplianceEvidence evidence)
    {
        var result = await _service.UpdateAsync(id, evidence);
        if (result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    /// <summary>
    /// Updates evidence status.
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
    /// Reviews compliance evidence.
    /// </summary>
    [HttpPost("{id}/review")]
    public async Task<IActionResult> Review(Guid id, [FromBody] ReviewRequest request)
    {
        try
        {
            var result = await _service.ReviewEvidenceAsync(id, request.ReviewerId, request.Status, request.Notes);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Deletes compliance evidence.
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
/// Request model for updating evidence status.
/// </summary>
public record UpdateStatusRequest(string Status);

/// <summary>
/// Request model for reviewing evidence.
/// </summary>
public record ReviewRequest(Guid ReviewerId, string Status, string? Notes = null);