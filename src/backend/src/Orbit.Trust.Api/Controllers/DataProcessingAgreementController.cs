using Microsoft.AspNetCore.Mvc;
using Orbit.Trust.Application.Services;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Api.Controllers;

/// <summary>
/// DataProcessingAgreement controller for managing DPAs and subprocessors.
/// </summary>
[ApiController]
[Route("api/dpas")]
public class DataProcessingAgreementController : ControllerBase
{
    private readonly IDataProcessingAgreementService _service;

    public DataProcessingAgreementController(IDataProcessingAgreementService service)
    {
        _service = service;
    }

    /// <summary>
    /// Gets all DPAs.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var dpas = await _service.GetAllAsync();
        return Ok(dpas);
    }

    /// <summary>
    /// Gets a DPA by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var dpa = await _service.GetByIdAsync(id);
        if (dpa == null)
        {
            return NotFound();
        }
        return Ok(dpa);
    }

    /// <summary>
    /// Gets a DPA by agreement ID.
    /// </summary>
    [HttpGet("reference/{agreementId}")]
    public async Task<IActionResult> GetByAgreementId(string agreementId)
    {
        var dpa = await _service.GetByAgreementIdAsync(agreementId);
        if (dpa == null)
        {
            return NotFound();
        }
        return Ok(dpa);
    }

    /// <summary>
    /// Gets DPAs by customer.
    /// </summary>
    [HttpGet("customer/{customerId}")]
    public async Task<IActionResult> GetByCustomer(Guid customerId)
    {
        var dpas = await _service.GetByCustomerAsync(customerId);
        return Ok(dpas);
    }

    /// <summary>
    /// Gets DPAs by product.
    /// </summary>
    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetByProduct(Guid productId)
    {
        var dpas = await _service.GetByProductAsync(productId);
        return Ok(dpas);
    }

    /// <summary>
    /// Gets DPAs by status.
    /// </summary>
    [HttpGet("status/{status}")]
    public async Task<IActionResult> GetByStatus(string status)
    {
        var dpas = await _service.GetByStatusAsync(status);
        return Ok(dpas);
    }

    /// <summary>
    /// Creates a new DPA.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(DataProcessingAgreement dpa)
    {
        var result = await _service.CreateAgreementAsync(dpa);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Updates a DPA.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, DataProcessingAgreement dpa)
    {
        var result = await _service.UpdateAsync(id, dpa);
        if (result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    /// <summary>
    /// Updates DPA status.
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
    /// Adds a subprocessor to a DPA.
    /// </summary>
    [HttpPost("{id}/subprocessors")]
    public async Task<IActionResult> AddSubprocessor(Guid id, [FromBody] SubprocessorRegistry subprocessor)
    {
        try
        {
            var result = await _service.AddSubprocessorAsync(id, subprocessor);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    /// <summary>
    /// Gets subprocessors for a DPA.
    /// </summary>
    [HttpGet("{id}/subprocessors")]
    public async Task<IActionResult> GetSubprocessors(Guid id)
    {
        var subprocessors = await _service.GetSubprocessorsAsync(id);
        return Ok(subprocessors);
    }

    /// <summary>
    /// Deletes a DPA.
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
/// Request model for updating DPA status.
/// </summary>
public record UpdateDpaStatusRequest(string Status);