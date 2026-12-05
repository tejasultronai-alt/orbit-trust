using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// BusinessCustomer — B2B customer registry for ORBIT TRUST.
/// Represents a business customer organization that uses ORBIT products.
/// Scoped to an organization.
/// </summary>
public class BusinessCustomer
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Foreign key to Organization.
    /// </summary>
    [Required]
    public Guid OrganizationId { get; set; }

    /// <summary>
    /// Legal business name of the customer.
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string LegalName { get; set; } = string.Empty;

    /// <summary>
    /// Trade name / operating name.
    /// </summary>
    [MaxLength(200)]
    public string? TradeName { get; set; }

    /// <summary>
    /// Customer industry sector classification.
    /// </summary>
    [MaxLength(100)]
    public string? IndustrySector { get; set; }

    /// <summary>
    /// Country of registration (ISO 3166-1 alpha-2).
    /// </summary>
    [Required]
    [MaxLength(2)]
    public string Country { get; set; } = "IN";

    /// <summary>
    /// Primary contact name.
    /// </summary>
    [MaxLength(200)]
    public string? PrimaryContact { get; set; }

    /// <summary>
    /// Primary contact email.
    /// </summary>
    [MaxLength(200)]
    [EmailAddress]
    public string? ContactEmail { get; set; }

    /// <summary>
    /// Primary contact phone.
    /// </summary>
    [MaxLength(50)]
    public string? ContactPhone { get; set; }

    /// <summary>
    /// GST/VAT registration number (optional).
    /// </summary>
    [MaxLength(20)]
    public string? GSTNumber { get; set; }

    /// <summary>
    /// Udyam/MSME registration number (optional).
    /// </summary>
    [MaxLength(50)]
    public string? UdyamNumber { get; set; }

    /// <summary>
    /// The product(s) this customer uses (product code).
    /// </summary>
    [MaxLength(50)]
    public string? ProductCode { get; set; }

    /// <summary>
    /// Foreign key to ProductRegistry.
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>
    /// Date the customer relationship began.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Date the customer relationship was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Whether the customer relationship is active.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Navigation: The organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// Navigation: The product.
    /// </summary>
    [ForeignKey("ProductId")]
    public virtual ProductRegistry? Product { get; set; }
}