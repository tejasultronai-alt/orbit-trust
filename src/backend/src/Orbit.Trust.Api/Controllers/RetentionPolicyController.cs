using Microsoft.AspNetCore.Mvc;
using Orbit.Trust.Application.Services;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Api.Controllers;

/// <summary>
/// RetentionPolicy controller for managing retention policies and legal holds.
/// </summary>
[ApiController]
[Route("api/retention-policies")]
public class RetentionPolicyController : ControllerBase
{
    private readonly IRetentionPolicyService _service;

    public RetentionPolicyController(IRetentionPolicyService service)
    {
        _service = service;
    }

    /// <summary>
    /// Gets all retention policies.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var policies = await _service.GetAllAsync();
        return Ok(policies);
    }

    /// <summary>
    /// Gets a retention policy by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var policy = await _service.GetByIdAsync(id);
        if (policy == null)
        {
            return NotFound();
        }
        return Ok(policy);
    }

    /// <summary>
    /// Gets retention policies by product.
    /// </summary>
    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetByProduct(Guid productId)
    {
        var policies = await _service.GetByProductAsync(productId);
        return Ok(policies);
    }

    /// <summary>
    /// Gets retention policies by tenant.
    /// </summary>
    [HttpGet("tenant/{tenantId}")]
    public async Task<IActionResult> GetByTenant(Guid tenantId)
    {
        var policies = await _service.GetByTenantAsync(tenantId);
        return Ok(policies);
    }

    /// <summary>
    /// Gets retention policies by data category.
    /// </summary>
    [HttpGet("data-category/{dataCategory}")]
    public async Task<IActionResult> GetByDataCategory(string dataCategory)
    {
        var policies = await _service.GetByDataCategoryAsync(dataCategory);
        return Ok(policies);
    }

    /// <summary>
    /// Gets active retention policies.
    /// </summary>
    [HttpGet("active")]
    public async Task<IActionResult> GetActive()
    {
        var policies = await _service.GetActiveAsync();
        return Ok(policies);
    }

    /// <summary>
    /// Gets retention policies with legal hold.
    /// </summary>
    [HttpGet("legal-hold")]
    public async Task<IActionResult> GetWithLegalHold()
    {
        var policies = await _service.GetWithLegalHoldAsync();
        return Ok(policies);
    }

    /// <summary>
    /// Creates a new retention policy.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(RetentionPolicy policy)
    {
        var result = await _service.CreatePolicyAsync(policy);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Updates a retention policy.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, RetentionPolicy policy)
    {
        var result = await _service.UpdateAsync(id, policy);
        if (result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    /// <summary>
    /// Applies legal hold to a retention policy.
    /// </summary>
    [HttpPost("{id}/legal-hold")]
    public async Task<IActionResult> ApplyLegalHold(Guid id, [FromBody] LegalHoldRequest request)
    {
        try
        {
            var result = await _service.ApplyLegalHoldAsync(id, request.Reason, request.AppliedBy);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Releases legal hold from a retention policy.
    /// </summary>
    [HttpPost("{id}/release-hold")]
    public async Task<IActionResult> ReleaseLegalHold(Guid id, [FromBody] ReleaseHoldRequest request)
    {
        try
        {
            var result = await _service.ReleaseLegalHoldAsync(id, request.ReleasedBy);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Evaluates applicable retention policy.
    /// </summary>
    [HttpGet("evaluate")]
    public async Task<IActionResult> Evaluate(
        [FromQuery] Guid productId,
        [FromQuery] string dataCategory,
        [FromQuery] string processingPurpose)
    {
        var policy = await _service.EvaluateRetentionAsync(productId, dataCategory, processingPurpose);
        if (policy == null)
        {
            return NotFound("No applicable retention policy found.");
        }
        return Ok(policy);
    }

    /// <summary>
    /// Deletes a retention policy.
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
/// Request model for applying legal hold.
/// </summary>
public record LegalHoldRequest(string Reason, Guid AppliedBy);

/// <summary>
/// Request model for releasing legal hold.
/// </summary>
public record ReleaseHoldRequest(Guid ReleasedBy);