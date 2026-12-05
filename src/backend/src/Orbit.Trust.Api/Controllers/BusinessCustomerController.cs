using Microsoft.AspNetCore.Mvc;
using Orbit.Trust.Application.Services;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Api.Controllers;

/// <summary>
/// BusinessCustomer controller for managing B2B customer registry.
/// </summary>
[ApiController]
[Route("api/business-customers")]
public class BusinessCustomerController : ControllerBase
{
    private readonly IBusinessCustomerService _service;

    public BusinessCustomerController(IBusinessCustomerService service)
    {
        _service = service;
    }

    /// <summary>
    /// Gets all business customers.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var customers = await _service.GetAllAsync();
        return Ok(customers);
    }

    /// <summary>
    /// Gets a business customer by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var customer = await _service.GetByIdAsync(id);
        if (customer == null)
        {
            return NotFound();
        }
        return Ok(customer);
    }

    /// <summary>
    /// Gets a business customer by legal name and country.
    /// </summary>
    [HttpGet("by-name")]
    public async Task<IActionResult> GetByName([FromQuery] string legalName, [FromQuery] string country)
    {
        var customer = await _service.GetByLegalNameAsync(legalName, country);
        if (customer == null)
        {
            return NotFound();
        }
        return Ok(customer);
    }

    /// <summary>
    /// Gets business customers by product.
    /// </summary>
    [HttpGet("product/{productCode}")]
    public async Task<IActionResult> GetByProduct(string productCode)
    {
        var customers = await _service.GetByProductAsync(productCode);
        return Ok(customers);
    }

    /// <summary>
    /// Gets active business customers.
    /// </summary>
    [HttpGet("active")]
    public async Task<IActionResult> GetActive()
    {
        var customers = await _service.GetActiveAsync();
        return Ok(customers);
    }

    /// <summary>
    /// Creates a new business customer.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(BusinessCustomer customer)
    {
        var result = await _service.CreateAsync(customer);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Updates a business customer.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, BusinessCustomer customer)
    {
        var result = await _service.UpdateAsync(id, customer);
        if (result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    /// <summary>
    /// Deletes a business customer.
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