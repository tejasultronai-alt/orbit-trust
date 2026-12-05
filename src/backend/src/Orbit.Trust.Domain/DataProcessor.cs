using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// DataProcessor — processor/vendor registry.
/// Scoped to an organization.
/// </summary>
public class DataProcessor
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
    /// Processor/vendor name, e.g., BUSY, SMS provider, Email service.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Description of the processor or its capabilities.
    /// </summary>
    [MaxLength(500)]
    public string? Description { get; set; }

    /// <summary>
    /// Category of processing, e.g., accounting, communication, analytics.
    /// </summary>
    [MaxLength(50)]
    public string? Category { get; set; }

    /// <summary>
    /// Country of operation for the processor.
    /// </summary>
    [MaxLength(100)]
    public string? CountryOfOperation { get; set; }

    /// <summary>
    /// DPA status: pending | executed | expired | not_applicable.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string DpaStatus { get; set; } = string.Empty;

    /// <summary>
    /// DPA expiry date (UTC, nullable).
    /// </summary>
    [MaxLength(500)]
    public DateTime? DpaExpiryDate { get; set; }

    /// <summary>
    /// Foreign key to Product.
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>
    /// Foreign key to Tenant.
    /// </summary>
    public Guid? TenantId { get; set; }

    /// <summary>
    /// Is this processor active/registered?
    /// </summary>
    [DefaultValue(true)]
    public bool IsActive { get; set; }

    /// <summary>
    /// Timestamp when the processor was registered.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Timestamp when the processor was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Navigation property to Organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// The product this processor is registered for.
    /// </summary>
    [ForeignKey("ProductId")]
    public virtual ProductRegistry? Product { get; set; }

    /// <summary>
    /// The tenant this processor is registered under.
    /// </summary>
    [ForeignKey("TenantId")]
    public virtual Tenant? Tenant { get; set; }
}