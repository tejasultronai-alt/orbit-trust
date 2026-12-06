using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// PrivacyRequest — data subject rights request.
/// Scoped to an organization.
/// </summary>
public class PrivacyRequest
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
    /// System-generated request reference code, e.g., 'OI-PR-XXXXXXXX'.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string RequestId { get; set; } = string.Empty;

    /// <summary>
    /// Foreign key to ProductRegistry.
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>
    /// Product code, e.g., 'product-sales'.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string ProductCode { get; set; } = string.Empty;

    /// <summary>
    /// Foreign key to Tenant.
    /// </summary>
    public Guid? TenantId { get; set; }

    /// <summary>
    /// User identity of the data principal who initiated the request.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Request type: access | correction | erasure | restriction | portability | grievance.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string RequestType { get; set; } = string.Empty;

    /// <summary>
    /// User's stated purpose for the request (optional).
    /// </summary>
    [MaxLength(500)]
    public string? StatedPurpose { get; set; }

    /// <summary>
    /// True if this request is linked to a consent withdrawal.
    /// </summary>
    [DefaultValue(false)]
    public bool ConsentWithdrawal { get; set; }

    /// <summary>
    /// Contact method: email | mobile | post.
    /// </summary>
    [MaxLength(20)]
    public string ContactMethod { get; set; } = string.Empty;

    /// <summary>
    /// Details of the privacy request.
    /// </summary>
    [MaxLength(500)]
    public string RequestDetails { get; set; } = string.Empty;

    /// <summary>
    /// Current request status: REQUESTED, IDENTITY_VERIFIED, IMPACT_REVIEW_PENDING, AUTHORIZED, PROCESSING, COMPLETED, CANCELLED, REJECTED.
    /// </summary>
    [MaxLength(20)]
    public string Status { get; set; } = "REQUESTED";

    /// <summary>
    /// When identity was verified (UTC, nullable).
    /// </summary>
    public DateTime? IdentityVerifiedAt { get; set; }

    /// <summary>
    /// When request was authorized (UTC, nullable).
    /// </summary>
    public DateTime? AuthorizedAt { get; set; }

    /// <summary>
    /// When request was completed (UTC, nullable).
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// When the request was created (UTC).
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// When the request was last updated (UTC).
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Correlation ID for request tracing.
    /// </summary>
    [MaxLength(36)]
    public string? CorrelationId { get; set; }

    /// <summary>
    /// Reason for rejection (if status = REJECTED).
    /// </summary>
    [MaxLength(500)]
    public string? RejectionReason { get; set; }

    /// <summary>
    /// Legal basis for the request handling.
    /// </summary>
    [MaxLength(500)]
    public string? LegalBasis { get; set; }

    /// <summary>
    /// When the request expires if not actioned (UTC, nullable).
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// Whether the request is still open (not completed/cancelled/rejected).
    /// </summary>
    public bool IsOpen =>
        Status switch
        {
            "REQUESTED" => true,
            "IDENTITY_VERIFIED" => true,
            "IMPACT_REVIEW_PENDING" => true,
            "AUTHORIZED" => true,
            "PROCESSING" => true,
            "COMPLETED" => false,
            "CANCELLED" => false,
            "REJECTED" => false,
            _ => false
        };

    /// <summary>
    /// Whether the request can be cancelled.
    /// </summary>
    public bool CanCancel =>
        Status switch
        {
            "REQUESTED" => true,
            "IDENTITY_VERIFIED" => true,
            "IMPACT_REVIEW_PENDING" => true,
            "AUTHORIZED" => false,
            "PROCESSING" => false,
            "COMPLETED" => false,
            "CANCELLED" => false,
            "REJECTED" => false,
            _ => false
        };

    /// <summary>
    /// Navigation property to Organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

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
}