using Microsoft.AspNetCore.Mvc;
using Orbit.Trust.Application.Services;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Api.Controllers;

/// <summary>
/// ConsentLedger controller for managing append-only consent evidence ledger.
/// </summary>
[ApiController]
[Route("api/consent-ledger")]
public class ConsentLedgerController : ControllerBase
{
    private readonly IConsentLedgerService _service;

    public ConsentLedgerController(IConsentLedgerService service)
    {
        _service = service;
    }

    /// <summary>
    /// Gets all consent ledger entries.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var entries = await _service.GetAllAsync();
        return Ok(entries);
    }

    /// <summary>
    /// Gets a consent ledger entry by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var entry = await _service.GetByIdAsync(id);
        if (entry == null)
        {
            return NotFound();
        }
        return Ok(entry);
    }

    /// <summary>
    /// Gets consent ledger entries for a data principal.
    /// </summary>
    [HttpGet("principal/{dataPrincipalId}")]
    public async Task<IActionResult> GetByDataPrincipal(string dataPrincipalId, [FromQuery] Guid productId)
    {
        var entries = await _service.GetByDataPrincipalAsync(dataPrincipalId, productId);
        return Ok(entries);
    }

    /// <summary>
    /// Gets consent ledger entries for a processing activity.
    /// </summary>
    [HttpGet("activity/{processingActivityId}")]
    public async Task<IActionResult> GetByProcessingActivity(Guid processingActivityId)
    {
        var entries = await _service.GetByProcessingActivityAsync(processingActivityId);
        return Ok(entries);
    }

    /// <summary>
    /// Gets the latest consent entry for a data principal and processing activity.
    /// </summary>
    [HttpGet("principal/{dataPrincipalId}/activity/{processingActivityId}/latest")]
    public async Task<IActionResult> GetLatest(string dataPrincipalId, Guid processingActivityId)
    {
        var entry = await _service.GetLatestByDataPrincipalAsync(dataPrincipalId, processingActivityId);
        if (entry == null)
        {
            return NotFound();
        }
        return Ok(entry);
    }

    /// <summary>
    /// Records a new consent grant.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> RecordConsent(ConsentLedger entry)
    {
        var result = await _service.RecordConsentAsync(entry);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Records a consent withdrawal.
    /// </summary>
    [HttpPost("withdraw")]
    public async Task<IActionResult> WithdrawConsent([FromBody] WithdrawConsentRequest request)
    {
        try
        {
            var result = await _service.RecordWithdrawalAsync(
                request.DataPrincipalId,
                request.ProcessingActivityId,
                request.ProductId,
                request.OrganizationId,
                request.CorrelationId);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Verifies the integrity of the consent ledger chain.
    /// </summary>
    [HttpGet("verify/{productId}")]
    public async Task<IActionResult> VerifyIntegrity(Guid productId)
    {
        var isValid = await _service.VerifyChainIntegrityAsync(productId);
        return Ok(new { productId, isValid });
    }

    /// <summary>
    /// Deletes a consent ledger entry (not normally allowed - append only).
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        // Consent ledger is append-only - delete not allowed
        return StatusCode(405, "Consent ledger is append-only. Deletion not permitted.");
    }
}

/// <summary>
/// Request model for consent withdrawal.
/// </summary>
public record WithdrawConsentRequest(
    string DataPrincipalId,
    Guid ProcessingActivityId,
    Guid ProductId,
    Guid OrganizationId,
    string? CorrelationId = null);