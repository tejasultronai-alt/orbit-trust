using Microsoft.AspNetCore.Mvc;
using Orbit.Trust.Domain;
using Orbit.Trust.Infrastructure;

namespace Orbit.Trust.Api.Controllers;

/// <summary>
/// Products controller for managing product registries.
/// </summary>
[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly OrbitTrustDbContext _db;

    public ProductsController(OrbitTrustDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Gets all active products.
    /// </summary>
    [HttpGet]
    public IActionResult Get()
    {
        var products = _db.ProductRegistry.Where(p => p.IsActive).ToList();
        return Ok(products);
    }

    /// <summary>
    /// Gets a product by code.
    /// </summary>
    [HttpGet("{code}")]
    public IActionResult GetByCode(string code)
    {
        var product = _db.ProductRegistry.FirstOrDefault(p => p.Code == p.Code && p.IsActive);
        if (product == null)
        {
            return NotFound();
        }
        return Ok(product);
    }

    /// <summary>
    /// Creates a new product.
    /// </summary>
    [HttpPost]
    public IActionResult Create(ProductRegistry product)
    {
        _db.ProductRegistry.Add(product);
        _db.SaveChanges();
        return CreatedAtAction(nameof(GetByCode), new { code = product.Code }, product);
    }
}