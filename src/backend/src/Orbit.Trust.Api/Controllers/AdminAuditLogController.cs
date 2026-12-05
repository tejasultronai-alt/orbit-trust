using Microsoft.AspNetCore.Mvc;
using Orbit.Trust.Application.Services;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Api.Controllers;

/// <summary>
/// AdminAuditLog controller for administrative action tracking.
/// </summary>
[ApiController]
[Route("api/admin-audit")]
public class AdminAuditLogController : ControllerBase
{
    private readonly IAdminAuditLogService _service;

    public AdminAuditLogController(IAdminAuditLogService service)
    {
        _service = service;
    }

    /// <summary>
    /// Gets all admin audit logs.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var logs = await _service.GetAllAsync();
        return Ok(logs);
    }

    /// <summary>
    /// Gets an admin audit log by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var log = await _service.GetByIdAsync(id);
        if (log == null)
        {
            return NotFound();
        }
        return Ok(log);
    }

    /// <summary>
    /// Gets admin audit logs by operator.
    /// </summary>
    [HttpGet("operator/{operatorId}")]
    public async Task<IActionResult> GetByOperator(Guid operatorId)
    {
        var logs = await _service.GetByOperatorAsync(operatorId);
        return Ok(logs);
    }

    /// <summary>
    /// Gets admin audit logs by action type.
    /// </summary>
    [HttpGet("action-type/{actionType}")]
    public async Task<IActionResult> GetByActionType(string actionType)
    {
        var logs = await _service.GetByActionTypeAsync(actionType);
        return Ok(logs);
    }

    /// <summary>
    /// Gets admin audit logs by product.
    /// </summary>
    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetByProduct(Guid productId)
    {
        var logs = await _service.GetByProductAsync(productId);
        return Ok(logs);
    }

    /// <summary>
    /// Gets admin audit logs by date range.
    /// </summary>
    [HttpGet("date-range")]
    public async Task<IActionResult> GetByDateRange([FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        var logs = await _service.GetByDateRangeAsync(from, to);
        return Ok(logs);
    }

    /// <summary>
    /// Gets MFA events.
    /// </summary>
    [HttpGet("mfa-events")]
    public async Task<IActionResult> GetMfaEvents(
        [FromQuery] Guid? operatorId = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null)
    {
        var logs = await _service.GetMfaEventsAsync(operatorId, from, to);
        return Ok(logs);
    }

    /// <summary>
    /// Gets export events.
    /// </summary>
    [HttpGet("export-events")]
    public async Task<IActionResult> GetExportEvents(
        [FromQuery] Guid? operatorId = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null)
    {
        var logs = await _service.GetExportEventsAsync(operatorId, from, to);
        return Ok(logs);
    }

    /// <summary>
    /// Logs an administrative action.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> LogAction(AdminAuditLog auditLog)
    {
        var result = await _service.LogActionAsync(auditLog);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Deletes an admin audit log (not normally allowed - audit logs are immutable).
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return StatusCode(405, "Audit logs are immutable and cannot be deleted.");
    }
}