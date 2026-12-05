using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// ComplianceEvidenceRequirement — defines what evidence is needed to demonstrate
/// compliance with a legal requirement.
/// </summary>
public class ComplianceEvidenceRequirement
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
    /// Evidence type: 'document', 'log', 'configuration', 'export', 'audit_report', 'certificate'.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string EvidenceType { get; set; } = string.Empty;

    /// <summary>
    /// Description of the evidence needed.
    /// </summary>
    [Required]
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Expected format: 'pdf', 'json', 'csv', 'xml', 'log', 'screenshot'.
    /// </summary>
    [MaxLength(20)]
    public string? ExpectedFormat { get; set; }

    /// <summary>
    /// Whether this evidence is mandatory or optional.
    /// </summary>
    public bool IsMandatory { get; set; } = true;

    /// <summary>
    /// Frequency of evidence collection: 'once', 'daily', 'weekly', 'monthly', 'quarterly', 'annually', 'on_change'.
    /// </summary>
    [MaxLength(20)]
    public string? CollectionFrequency { get; set; }

    /// <summary>
    /// Retention period for this evidence.
    /// </summary>
    [MaxLength(50)]
    public string? RetentionPeriod { get; set; }

    /// <summary>
    /// API endpoint or method to generate this evidence.
    /// </summary>
    [MaxLength(200)]
    public string? GenerationEndpoint { get; set; }

    /// <summary>
    /// Whether evidence can be auto-generated or requires manual collection.
    /// </summary>
    public bool IsAutoGeneratable { get; set; } = false;

    /// <summary>
    /// Creation timestamp.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last update timestamp.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Navigation: The legal requirement this evidence requirement applies to.
    /// </summary>
    [ForeignKey("LegalRequirementId")]
    public virtual LegalRequirement? LegalRequirement { get; set; }
}