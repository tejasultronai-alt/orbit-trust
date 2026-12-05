using Microsoft.AspNetCore.Mvc;
using Orbit.Trust.Domain;
using Orbit.Trust.Infrastructure;

namespace Orbit.Trust.Api.Controllers;

/// <summary>
/// Consents controller for managing consent records.
/// </summary>
[ApiController]
[Route("api/consents")]
public class ConsentsController : ControllerBase
{
    private readonly OrbitTrustDbContext _db;

    public ConsentsController(OrbitTrustDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Gets consent records for a user and product.
    /// </summary>
    [HttpGet("user/{userId}/product/{productCode}")]
    public IActionResult GetByUserAndProduct(string userId, string productCode)
    {
        var records = _db.ConsentRecord
            .Where(c => c.UserId == userId && c.ProductCode == productCode && c.IsActive)
            .ToList();
        return Ok(records);
    }

    /// <summary>
    /// Creates a new consent record.
    /// </summary>
    [HttpPost]
    public IActionResult Create(ConsentRecord record)
    {
        _db.ConsentRecord.Add(record);
        _db.SaveChanges();
        return CreatedAtAction(nameof(GetByUserAndProduct), new { userId = record.UserId, productCode = record.ProductCode }, record);
    }
}