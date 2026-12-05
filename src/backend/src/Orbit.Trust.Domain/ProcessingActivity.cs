using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// ProcessingActivity — represents a specific personal data processing activity.
/// Legal role (Data Fiduciary / Data Processor) is assessed PER PROCESSING ACTIVITY,
/// not per product or organization. This is the core of DPDP compliance.
/// </summary>
public class ProcessingActivity
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Foreign key to ProductRegistry.
    /// </summary>
    public Guid ProductId { get; set; }

    /// <summary>
    /// Foreign key to Tenant (optional - some activities are cross-tenant).
    /// </summary>
    public Guid? TenantId { get; set; }

    /// <summary>
    /// Foreign key to Organization (the organization responsible for this activity).
    /// </summary>
    public Guid OrganizationId { get; set; }

    /// <summary>
    /// Name of the processing activity (e.g., "User registration", "Payment processing", "Analytics tracking").
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the processing activity.
    /// </summary>
    [MaxLength(1000)]
    public string? Description { get; set; }

    /// <summary>
    /// Legal role for THIS specific processing activity.
    /// Values: "data_fiduciary", "data_processor", "joint_fiduciary"
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string LegalRole { get; set; } = "data_fiduciary";

    /// <summary>
    /// Legal basis for processing (DPDP Section 7).
    /// Values: "consent", "legitimate_interest", "legal_obligation", "vital_interests", "public_task", "contract"
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string LegalBasis { get; set; } = "consent";

    /// <summary>
    /// Specific legal basis reference (e.g., "Section 7(1)(a)", "Section 7(1)(b)").
    /// </summary>
    [MaxLength(100)]
    public string? LegalBasisReference { get; set; }

    /// <summary>
    /// Categories of personal data processed in this activity.
    /// </summary>
    [MaxLength(500)]
    public string? DataCategories { get; set; }

    /// <summary>
    /// Purpose of processing (must be specific, explicit, and legitimate).
    /// </summary>
    [Required]
    [MaxLength(500)]
    public string Purpose { get; set; } = string.Empty;

    /// <summary>
    /// Whether this activity involves children's data (requires parental consent).
    /// </summary>
    public bool InvolvesChildrensData { get; set; }

    /// <summary>
    /// Age threshold for children's data (default 18 per DPDP).
    /// </summary>
    public int ChildAgeThreshold { get; set; } = 18;

    /// <summary>
    /// Whether cross-border transfer occurs.
    /// </summary>
    public bool CrossBorderTransfer { get; set; }

    /// <summary>
    /// Countries where data is transferred (if applicable).
    /// </summary>
    [MaxLength(200)]
    public string? TransferCountries { get; set; }

    /// <summary>
    /// Transfer mechanism (adequacy decision, SCCs, BCRs, etc.).
    /// </summary>
    [MaxLength(100)]
    public string? TransferMechanism { get; set; }

    /// <summary>
    /// Retention period for this activity's data.
    /// </summary>
    [MaxLength(100)]
    public string? RetentionPeriod { get; set; }

    /// <summary>
    /// Whether a DPIA (Data Protection Impact Assessment) is required.
    /// </summary>
    public bool DpiaRequired { get; set; }

    /// <summary>
    /// DPIA reference if completed.
    /// </summary>
    [MaxLength(100)]
    public string? DpiaReference { get; set; }

    /// <summary>
    /// Status of the processing activity.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "active";

    /// <summary>
    /// Date the activity was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Date the activity was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Date the activity was deprecated/closed (if applicable).
    /// </summary>
    public DateTime? DeprecatedAt { get; set; }

    /// <summary>
    /// Navigation property to Product.
    /// </summary>
    [ForeignKey("ProductId")]
    public virtual ProductRegistry? Product { get; set; }

    /// <summary>
    /// Navigation property to Tenant.
    /// </summary>
    [ForeignKey("TenantId")]
    public virtual Tenant? Tenant { get; set; }

    /// <summary>
    /// Navigation property to Organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }
}