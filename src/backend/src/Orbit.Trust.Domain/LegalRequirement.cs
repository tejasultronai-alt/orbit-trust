using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// LegalRequirement — versioned legal requirements registry with Gazette-sourced effective dates.
/// Supports DPDP Act effective dates: 13 November 2025 (Rules 1,2,17-21),
/// 13 November 2026 (S6(9), S27(1)(d), Rule 4), 13 May 2027 (remaining provisions Rules 3,5-16,22,23).
/// All effective dates are configurable and traceable to Gazette notifications.
/// Versioned: previous records preserved when new versions are added.
/// Scoped to an organization (optional for global requirements).
/// Linked to LegalFrameworkRegistry for jurisdiction-specific compliance packs.
/// </summary>
public class LegalRequirement
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Foreign key to LegalFrameworkRegistry.
    /// </summary>
    [Required]
    public Guid LegalFrameworkId { get; set; }

    /// <summary>
    /// Foreign key to Organization (optional — some requirements are global).
    /// </summary>
    public Guid? OrganizationId { get; set; }

    /// <summary>
    /// Requirement code/identifier within the framework (e.g., 'DPDP-S7-1', 'GDPR-A6-1').
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string RequirementCode { get; set; } = string.Empty;

    /// <summary>
    /// Act number, e.g., 'Act 26 of 2023', 'Digital Personal Data Protection Act'.
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string ActNumber { get; set; } = string.Empty;

    /// <summary>
    /// Rule or Section number, e.g., 'Rule 4', 'Section 36(2)', 'Rule 7(1)'.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string RuleSection { get; set; } = string.Empty;

    /// <summary>
    /// Official Gazette notification reference, e.g., 'Gazette Notification No. 12/2025 dated 13-11-2025'.
    /// </summary>
    [Required]
    [MaxLength(300)]
    public string GazetteReference { get; set; } = string.Empty;

    /// <summary>
    /// Source URL for the Gazette notification or full text.
    /// </summary>
    [Required]
    [MaxLength(500)]
    public string SourceUrl { get; set; } = string.Empty;

    /// <summary>
    /// Publication date of the Gazette notification.
    /// </summary>
    public DateTime PublicationDate { get; set; }

    /// <summary>
    /// Effective date when this rule/section provision becomes applicable.
    /// </summary>
    [Required]
    public DateTime EffectiveDate { get; set; }

    /// <summary>
    /// Applicability condition, e.g., 'all products', 'selected products', 'B2B customers only'.
    /// </summary>
    [MaxLength(200)]
    public string ApplicabilityCondition { get; set; } = "all products";

    /// <summary>
    /// Responsible role for compliance: 'data_fiduciary', 'data_processor', 'customer'.
    /// </summary>
    [MaxLength(30)]
    public string ResponsibleRole { get; set; } = "data_fiduciary";

    /// <summary>
    /// Software implementation requirement, e.g., 'must track consent version', 'must support erasure request'.
    /// </summary>
    [MaxLength(500)]
    public string SoftwareImplementation { get; set; } = string.Empty;

    /// <summary>
    /// Evidence requirement for this legal provision, e.g., 'consent records must be exportable', 'breach must be notified within 72 hours'.
    /// </summary>
    [MaxLength(500)]
    public string EvidenceRequirement { get; set; } = string.Empty;

    /// <summary>
    /// Current review status: 'pending_review', 'verified', 'out_of_date', 'superseded'.
    /// </summary>
    [MaxLength(30)]
    public string ReviewStatus { get; set; } = "PENDING_REVIEW";

    /// <summary>
    /// UTC when the requirement was last verified for compliance.
    /// </summary>
    public DateTime? LastVerifiedAt { get; set; }

    /// <summary>
    /// Indicates whether this is a historical/previous version.
    /// </summary>
    public bool IsHistorical { get; set; }

    /// <summary>
    /// Creation timestamp.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last update timestamp.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Foreign key to the product this requirement applies to (optional — some apply across all products).
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>
    /// Foreign key to the tenant this requirement applies under (optional).
    /// </summary>
    public Guid? TenantId { get; set; }

    /// <summary>
    /// Navigation property to LegalFrameworkRegistry.
    /// </summary>
    [ForeignKey("LegalFrameworkId")]
    public virtual LegalFrameworkRegistry? LegalFramework { get; set; }

    /// <summary>
    /// Navigation property to Organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// The product this legal requirement applies to.
    /// </summary>
    [ForeignKey("ProductId")]
    public virtual ProductRegistry? Product { get; set; }

    /// <summary>
    /// The tenant this legal requirement applies under.
    /// </summary>
    [ForeignKey("TenantId")]
    public virtual Tenant? Tenant { get; set; }

    /// <summary>
    /// Navigation: Compliance mappings for this requirement.
    /// </summary>
    public virtual ICollection<ComplianceMapping> ComplianceMappings { get; set; } = new List<ComplianceMapping>();

    /// <summary>
    /// Navigation: Applicability assessments for this requirement.
    /// </summary>
    public virtual ICollection<ApplicabilityAssessment> ApplicabilityAssessments { get; set; } = new List<ApplicabilityAssessment>();

    /// <summary>
    /// Navigation: Evidence requirements for this requirement.
    /// </summary>
    public virtual ICollection<ComplianceEvidenceRequirement> EvidenceRequirements { get; set; } = new List<ComplianceEvidenceRequirement>();

    /// <summary>
    /// Navigation: Review history for this requirement.
    /// </summary>
    public virtual ICollection<ComplianceReviewHistory> ReviewHistory { get; set; } = new List<ComplianceReviewHistory>();

    /// <summary>
    /// Navigation: Legal effective dates for this requirement.
    /// </summary>
    public virtual ICollection<LegalEffectiveDate> EffectiveDates { get; set; } = new List<LegalEffectiveDate>();
}