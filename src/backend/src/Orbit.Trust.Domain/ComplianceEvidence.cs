using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// ComplianceEvidence — central compliance evidence tracking for the Evidence Center dashboard.
/// Tracks evidence items by product, tenant, customer, status, and date range.
/// Neutral statuses: COMPLIANT_EVIDENCE_AVAILABLE, ACTION_REQUIRED, PENDING_REVIEW,
/// NOT_APPLICABLE, LEGAL_REVIEW_REQUIRED, OVERDUE.
/// Never shows COMPLETE solely because documentation or configuration exists.
/// Scoped to an organization.
/// </summary>
public class ComplianceEvidence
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
    /// Unique evidence reference code.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string EvidenceId { get; set; } = string.Empty;

    /// <summary>
    /// The product this evidence relates to.
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>
    /// The tenant this evidence relates to.
    /// </summary>
    public Guid? TenantId { get; set; }

    /// <summary>
    /// The customer this evidence relates to (if B2B).
    /// </summary>
    public Guid? CustomerId { get; set; }

    /// <summary>
    /// The legal role associated with this evidence item.
    /// </summary>
    [MaxLength(30)]
    public string? LegalRole { get; set; }

    /// <summary>
    /// The type of compliance evidence: privacy_notice, consent_record, retention_policy,
    /// data_inventory_entry, security_incident, government_request, dpa, etc.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string EvidenceType { get; set; } = string.Empty;

    /// <summary>
    /// Current neutral status of the evidence item.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "PENDING_REVIEW";

    /// <summary>
    /// Date the evidence item was created or recorded.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Date the evidence item was last reviewed or updated.
    /// </summary>
    public DateTime? LastReviewedAt { get; set; }

    /// <summary>
    /// Date the evidence item becomes overdue for review, if applicable.
    /// </summary>
    public DateTime? OverdueDate { get; set; }

    /// <summary>
    /// Last update timestamp.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Summary of the evidence content or reference.
    /// </summary>
    [MaxLength(500)]
    public string? EvidenceSummary { get; set; }

    /// <summary>
    /// Reference path or identifier to the actual evidence file/record.
    /// </summary>
    [MaxLength(500)]
    public string? EvidenceReference { get; set; }

    /// <summary>
    /// SHA-256 hash of the evidence for integrity verification.
    /// </summary>
    [MaxLength(64)]
    public string? Sha256Hash { get; set; }

    /// <summary>
    /// Creator/owner of the evidence record.
    /// </summary>
    public Guid? OperatorId { get; set; }

    /// <summary>
    /// Navigation property to Organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// Foreign key to the product.
    /// </summary>
    [ForeignKey("ProductId")]
    public virtual ProductRegistry? Product { get; set; }

    /// <summary>
    /// Foreign key to the tenant.
    /// </summary>
    [ForeignKey("TenantId")]
    public virtual Tenant? Tenant { get; set; }

    /// <summary>
    /// Foreign key to the business customer.
    /// </summary>
    [ForeignKey("CustomerId")]
    public virtual BusinessCustomer? Customer { get; set; }

    /// <summary>
    /// Foreign key to the operator profile.
    /// </summary>
    [ForeignKey("OperatorId")]
    public virtual OperatorProfile? Operator { get; set; }
}