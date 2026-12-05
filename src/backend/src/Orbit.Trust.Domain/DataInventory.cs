using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// DataInventory — personal data category registry per product and tenant.
/// ORBIT TRUST stores metadata references only; actual personal records remain in product databases.
/// </summary>
public class DataInventory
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
    /// Foreign key to Product.
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>
    /// Foreign key to Tenant.
    /// </summary>
    public Guid? TenantId { get; set; }

    /// <summary>
    /// Personal data category, e.g., 'name', 'email', 'mobile', 'aadhaar'.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string DataCategory { get; set; } = string.Empty;

    /// <summary>
    /// Processing purpose this data category supports.
    /// </summary>
    [MaxLength(200)]
    public string? ProcessingPurpose { get; set; }

    /// <summary>
    /// Legal basis for processing this data (e.g., 'DPDP §7', 'Section 7(1)(a)', 'consent').
    /// </summary>
    [MaxLength(50)]
    public string? LegalBasis { get; set; }

    /// <summary>
    /// Whether consent was obtained for this data category.
    /// </summary>
    public bool? ConsentObtained { get; set; }

    /// <summary>
    /// Processor or vendor name handling this data category.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Processor { get; set; } = string.Empty;

    /// <summary>
    /// Foreign key to RetentionPolicy.
    /// </summary>
    public Guid? RetentionPolicyId { get; set; }

    /// <summary>
    /// UTC when the data inventory entry was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// UTC when the data inventory entry was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// The organization this data inventory entry belongs to.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// The product this data inventory entry belongs to.
    /// </summary>
    [ForeignKey("ProductId")]
    public virtual ProductRegistry? Product { get; set; }

    /// <summary>
    /// The tenant this data inventory entry belongs to.
    /// </summary>
    [ForeignKey("TenantId")]
    public virtual Tenant? Tenant { get; set; }

    /// <summary>
    /// The retention policy associated with this entry.
    /// </summary>
    [ForeignKey("RetentionPolicyId")]
    public virtual RetentionPolicy? RetentionPolicy { get; set; }
}