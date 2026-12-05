using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// GovernmentRequest — government and regulatory request management entity.
/// Captures legally valid requests from authorities under DPDP Act, Rule 23,
/// Section 36, and other applicable provisions.
/// Never auto-discloses personal data to government authorities.
/// Legal verification required BEFORE any disclosure.
/// Human approval required for each release.
/// Scoped to an organization.
/// </summary>
public class GovernmentRequest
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
    /// Unique request reference code.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string RequestId { get; set; } = string.Empty;

    /// <summary>
    /// Receiving date of the request.
    /// </summary>
    public DateTime ReceivingDate { get; set; }

    /// <summary>
    /// Issuing authority department or ministry.
    /// </summary>
    [MaxLength(200)]
    public string? IssuingAuthority { get; set; }

    /// <summary>
    /// Specific officer or contact making the request.
    /// </summary>
    [MaxLength(200)]
    public string? OfficerName { get; set; }

    /// <summary>
    /// Reference number from the requesting authority.
    /// </summary>
    [MaxLength(100)]
    public string? ReferenceNumber { get; set; }

    /// <summary>
    /// Document date of the request/order.
    /// </summary>
    public DateTime? DocumentDate { get; set; }

    /// <summary>
    /// Applicable statutory provision, e.g., 'DPDP §36', 'Rule 23', 'Section 36(2)'.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string ApplicableProvision { get; set; } = string.Empty;

    /// <summary>
    /// Legal purpose of the request.
    /// </summary>
    [MaxLength(500)]
    public string? LegalPurpose { get; set; }

    /// <summary>
    /// Scope of the request: what data categories, what time period, which products.
    /// </summary>
    [Column(TypeName = "text")]
    public string? Scope { get; set; }

    /// <summary>
    /// Requested data categories.
    /// </summary>
    [MaxLength(500)]
    public string? RequestedDataCategories { get; set; }

    /// <summary>
    /// Requested product codes.
    /// </summary>
    [MaxLength(200)]
    public string? RequestedProducts { get; set; }

    /// <summary>
    /// Requested data period (start and end dates).
    /// </summary>
    [MaxLength(100)]
    public string? RequestedDataPeriod { get; set; }

    /// <summary>
    /// Response deadline per the statutory provision.
    /// </summary>
    public DateTime ResponseDeadline { get; set; }

    /// <summary>
    /// Confidentiality restrictions imposed by the requesting authority.
    /// </summary>
    [MaxLength(500)]
    public string? ConfidentialityRestrictions { get; set; }

    /// <summary>
    /// Current status: PENDING_REVIEW, APPROVED, REJECTED, PARTIALLY_DISCLOSED, FULLY_DISCLOSED, CLOSED.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "PENDING_REVIEW";

    /// <summary>
    /// Reviewer who assessed the request (operator ID or legal counsel).
    /// </summary>
    [MaxLength(200)]
    public string? Reviewer { get; set; }

    /// <summary>
    /// Approval details — who approved and when.
    /// </summary>
    [MaxLength(500)]
    public string? ApprovalDetails { get; set; }

    /// <summary>
    /// Legal basis for approval or rejection decision.
    /// </summary>
    [MaxLength(500)]
    public string? LegalBasisForDecision { get; set; }

    /// <summary>
    /// Evidence manifest (SHA-256 hashes) of what was exported, if any.
    /// </summary>
    [MaxLength(500)]
    public string? EvidenceManifest { get; set; }

    /// <summary>
    /// How the disclosure was delivered: 'secure_portal', 'encrypted_email', 'physical_copy', 'none'.
    /// </summary>
    [MaxLength(30)]
    public string DisclosureMethod { get; set; } = "none";

    /// <summary>
    /// UTC when the disclosure was delivered, if applicable.
    /// </summary>
    public DateTime? DisclosureTime { get; set; }

    /// <summary>
    /// Delivery acknowledgement from the receiving authority, if applicable.
    /// </summary>
    [MaxLength(200)]
    public string? DeliveryAcknowledgement { get; set; }

    /// <summary>
    /// Rejection reason if request was rejected.
    /// </summary>
    [MaxLength(500)]
    public string? RejectionReason { get; set; }

    /// <summary>
    /// Approver operator ID.
    /// </summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>
    /// Approval timestamp.
    /// </summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>
    /// Creation timestamp.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last update timestamp.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Foreign key to the product the request relates to.
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>
    /// Foreign key to the tenant the request relates to.
    /// </summary>
    public Guid? TenantId { get; set; }

    /// <summary>
    /// Foreign key to the operator profile who created/is managing the request.
    /// </summary>
    public Guid? OperatorId { get; set; }

    /// <summary>
    /// Navigation property to Organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// The product the request relates to.
    /// </summary>
    [ForeignKey("ProductId")]
    public virtual ProductRegistry? Product { get; set; }

    /// <summary>
    /// The tenant the request relates to.
    /// </summary>
    [ForeignKey("TenantId")]
    public virtual Tenant? Tenant { get; set; }

    /// <summary>
    /// The operator profile who created/is managing the request.
    /// </summary>
    [ForeignKey("OperatorId")]
    public virtual OperatorProfile? Operator { get; set; }
}