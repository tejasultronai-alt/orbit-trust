using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// RetentionPolicy — retention rule configuration per data category per product and tenant.
/// Supports purpose-based retention (per processing purpose), customer-specific retention,
/// legal hold prevention of deletion, and Rule 8 / Rule 6 compliance schedules.
/// No universal one-year retention policy is applied without checking the applicable statutory provision.
/// Scoped to an organization.
/// </summary>
public class RetentionPolicy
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
    /// Data category this policy applies to, e.g., 'journal_vouchers', 'email'.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string DataCategory { get; set; } = string.Empty;

    /// <summary>
    /// Processing purpose this retention applies to (e.g., 'billing', 'consent management', 'shipping').
    /// Allows purpose-specific retention periods without a universal policy.
    /// </summary>
    [MaxLength(100)]
    public string? ProcessingPurpose { get; set; }

    /// <summary>
    /// Retention period, e.g., '7 years', '3 years', 'indefinite'.
    /// Must be consistent with the applicable statutory provision (Rule 8, tax law, etc.).
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string RetentionPeriod { get; set; } = string.Empty;

    /// <summary>
    /// Legal basis for the retention period, e.g., 'GST Law §36/44', 'DPDP §8(7)', 'Income Tax Act 1961'.
    /// No retention policy is valid without a traceable legal basis to a Gazette-notified provision.
    /// </summary>
    [Required]
    [MaxLength(300)]
    public string LegalBasis { get; set; } = string.Empty;

    /// <summary>
    /// Foreign key to Product.
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>
    /// Foreign key to Tenant.
    /// </summary>
    public Guid? TenantId { get; set; }

    /// <summary>
    /// Applies to: 'all' | 'personal'.
    /// </summary>
    [MaxLength(20)]
    public string AppliesTo { get; set; } = "all";

    /// <summary>
    /// Is this retention policy active?
    /// </summary>
    [DefaultValue(true)]
    public bool IsActive { get; set; }

    /// <summary>
    /// Legal hold flag: when true, deletion is prevented for this policy entry
    /// regardless of retention period expiry, until the hold is lifted by authorized personnel.
    /// </summary>
    public bool LegalHold { get; set; }

    /// <summary>
    /// Hold reason — e.g., 'litigation', 'regulatory investigation', 'audit', 'court order'.
    /// </summary>
    [MaxLength(200)]
    public string? HoldReason { get; set; }

    /// <summary>
    /// UTC when the legal hold was applied.
    /// </summary>
    public DateTime? HoldAppliedAt { get; set; }

    /// <summary>
    /// UTC when the legal hold was lifted.
    /// </summary>
    public DateTime? HoldLiftedAt { get; set; }

    /// <summary>
    /// Who applied the legal hold (operator ID or system).
    /// </summary>
    [MaxLength(200)]
    public string? HoldAppliedBy { get; set; }

    /// <summary>
    /// Timestamp when the retention policy was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Timestamp when the retention policy was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Navigation property to Organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// The product this retention policy applies to.
    /// </summary>
    [ForeignKey("ProductId")]
    public virtual ProductRegistry? Product { get; set; }

    /// <summary>
    /// The tenant this retention policy applies under.
    /// </summary>
    [ForeignKey("TenantId")]
    public virtual Tenant? Tenant { get; set; }
}