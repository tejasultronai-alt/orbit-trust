using Microsoft.AspNetCore.Mvc;
using Orbit.Trust.Domain;
using Orbit.Trust.Infrastructure;

namespace Orbit.Trust.Api.Controllers;

/// <summary>
/// Privacy requests controller for managing data subject rights requests.
/// </summary>
[ApiController]
[Route("api/privacy-requests")]
public class PrivacyRequestsController : ControllerBase
{
    private readonly OrbitTrustDbContext _db;

    public PrivacyRequestsController(OrbitTrustDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Submits a new privacy request.
    /// </summary>
    [HttpPost]
    public IActionResult Submit(PrivacyRequest request)
    {
        _db.PrivacyRequest.Add(request);
        _db.SaveChanges();
        return CreatedAtAction(nameof(GetById), new { id = request.RequestId }, request);
    }

    /// <summary>
    /// Gets a privacy request by ID.
    /// </summary>
    [HttpGet("{id}")]
    public IActionResult GetById(string id)
    {
        var request = _db.PrivacyRequest.FirstOrDefault(r => r.RequestId == id);
        if (request == null)
        {
            return NotFound();
        }
        return Ok(request);
    }

    /// <summary>
    /// Gets privacy requests for a user and product.
    /// </summary>
    [HttpGet("user/{userId}/product/{productCode}")]
    public IActionResult GetByUserAndProduct(string userId, string productCode)
    {
        var requests = _db.PrivacyRequest
            .Where(r => r.UserId == userId && r.ProductCode == productCode)
            .ToList();
        return Ok(requests);
    }
}