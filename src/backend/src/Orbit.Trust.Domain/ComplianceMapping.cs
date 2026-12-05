using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// ComplianceMapping — maps legal requirements to specific software capabilities
/// and operational processes. This enables traceability from law to implementation.
/// </summary>
public class ComplianceMapping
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
    /// Foreign key to Organization (for organization-specific mappings).
    /// </summary>
    public Guid? OrganizationId { get; set; }

    /// <summary>
    /// Software capability that implements this requirement.
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string SoftwareCapability { get; set; } = string.Empty;

    /// <summary>
    /// API endpoint or module that implements this capability.
    /// </summary>
    [MaxLength(200)]
    public string? ApiEndpoint { get; set; }

    /// <summary>
    /// Operational process that implements this requirement.
    /// </summary>
    [MaxLength(500)]
    public string? OperationalProcess { get; set; }

    /// <summary>
    /// Evidence type needed to demonstrate compliance.
    /// </summary>
    [MaxLength(100)]
    public string? EvidenceType { get; set; }

    /// <summary>
    /// Implementation status: 'not_implemented', 'partial', 'implemented', 'verified'.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string ImplementationStatus { get; set; } = "not_implemented";

    /// <summary>
    /// Verification status: 'not_verified', 'self_assessed', 'audited', 'certified'.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string VerificationStatus { get; set; } = "not_verified";

    /// <summary>
    /// Date when implementation was completed.
    /// </summary>
    public DateTime? ImplementedAt { get; set; }

    /// <summary>
    /// Date when last verified.
    /// </summary>
    public DateTime? VerifiedAt { get; set; }

    /// <summary>
    /// Who verified the implementation.
    /// </summary>
    public Guid? VerifiedBy { get; set; }

    /// <summary>
    /// Notes on implementation gaps or limitations.
    /// </summary>
    [MaxLength(1000)]
    public string? ImplementationNotes { get; set; }

    /// <summary>
    /// Creation timestamp.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last update timestamp.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Navigation: The legal requirement this mapping applies to.
    /// </summary>
    [ForeignKey("LegalRequirementId")]
    public virtual LegalRequirement? LegalRequirement { get; set; }

    /// <summary>
    /// Navigation: The organization this mapping applies to.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }
}