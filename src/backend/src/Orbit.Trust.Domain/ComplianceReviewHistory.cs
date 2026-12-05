using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// ComplianceReviewHistory — tracks the history of compliance reviews for a legal requirement.
/// </summary>
public class ComplianceReviewHistory
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Foreign key to LegalRequirement.
    /// </summary>
    [Required]
    public Guid LegalRequirementId { get; set; }

    /// <summary>
    /// Foreign key to Organization.
    /// </summary>
    [Required]
    public Guid OrganizationId { get; set; }

    /// <summary>
    /// Review type: 'initial', 'periodic', 'amendment_triggered', 'incident_triggered', 'audit'.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string ReviewType { get; set; } = string.Empty;

    /// <summary>
    /// Review status before this review.
    /// </summary>
    [MaxLength(30)]
    public string? PreviousStatus { get; set; }

    /// <summary>
    /// Review status after this review.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string NewStatus { get; set; } = string.Empty;

    /// <summary>
    /// Summary of findings.
    /// </summary>
    [MaxLength(2000)]
    public string? Findings { get; set; }

    /// <summary>
    /// Gaps identified.
    /// </summary>
    [MaxLength(2000)]
    public string? GapsIdentified { get; set; }

    /// <summary>
    /// Remediation actions required.
    /// </summary>
    [MaxLength(2000)]
    public string? RemediationActions { get; set; }

    /// <summary>
    /// Who performed the review.
    /// </summary>
    [Required]
    public Guid ReviewedBy { get; set; }

    /// <summary>
    /// Date of review.
    /// </summary>
    public DateTime ReviewedAt { get; set; }

    /// <summary>
    /// Next review due date.
    /// </summary>
    public DateTime? NextReviewDue { get; set; }

    /// <summary>
    /// Creation timestamp.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Navigation: The legal requirement reviewed.
    /// </summary>
    [ForeignKey("LegalRequirementId")]
    public virtual LegalRequirement? LegalRequirement { get; set; }

    /// <summary>
    /// Navigation: The organization reviewed.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }
}