using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// ApplicabilityAssessment — records the assessment of whether a legal requirement
/// applies to a specific organization, product, or processing activity.
/// </summary>
public class ApplicabilityAssessment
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
    /// Foreign key to Product (optional).
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>
    /// Foreign key to ProcessingActivity (optional).
    /// </summary>
    public Guid? ProcessingActivityId { get; set; }

    /// <summary>
    /// Assessment result: 'APPLICABLE', 'NOT_APPLICABLE', 'LEGAL_REVIEW_REQUIRED',
    /// 'PENDING_ASSESSMENT', 'IMPLEMENTED', 'EVIDENCE_REQUIRED', 'OVERDUE'.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string AssessmentResult { get; set; } = "PENDING_ASSESSMENT";

    /// <summary>
    /// Reason for the assessment (required for NOT_APPLICABLE).
    /// </summary>
    [MaxLength(1000)]
    public string? Reason { get; set; }

    /// <summary>
    /// Legal basis for the assessment.
    /// </summary>
    [MaxLength(500)]
    public string? LegalBasis { get; set; }

    /// <summary>
    /// Factors considered in the assessment.
    /// </summary>
    [MaxLength(2000)]
    public string? FactorsConsidered { get; set; }

    /// <summary>
    /// Exemptions claimed (if any).
    /// </summary>
    [MaxLength(1000)]
    public string? ExemptionsClaimed { get; set; }

    /// <summary>
    /// Date of assessment.
    /// </summary>
    public DateTime AssessedAt { get; set; }

    /// <summary>
    /// Who performed the assessment.
    /// </summary>
    [Required]
    public Guid AssessedBy { get; set; }

    /// <summary>
    /// Whether this assessment has been reviewed by legal counsel.
    /// </summary>
    public bool LegalReviewCompleted { get; set; } = false;

    /// <summary>
    /// Date of legal review.
    /// </summary>
    public DateTime? LegalReviewedAt { get; set; }

    /// <summary>
    /// Who performed the legal review.
    /// </summary>
    public Guid? LegalReviewedBy { get; set; }

    /// <summary>
    /// Next review due date.
    /// </summary>
    public DateTime? NextReviewDue { get; set; }

    /// <summary>
    /// Creation timestamp.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last update timestamp.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Navigation: The legal requirement assessed.
    /// </summary>
    [ForeignKey("LegalRequirementId")]
    public virtual LegalRequirement? LegalRequirement { get; set; }

    /// <summary>
    /// Navigation: The organization assessed.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// Navigation: The product assessed (optional).
    /// </summary>
    [ForeignKey("ProductId")]
    public virtual ProductRegistry? Product { get; set; }

    /// <summary>
    /// Navigation: The processing activity assessed (optional).
    /// </summary>
    [ForeignKey("ProcessingActivityId")]
    public virtual ProcessingActivity? ProcessingActivity { get; set; }
}