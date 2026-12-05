using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// LegalEffectiveDate — tracks effective dates for legal requirements and provisions.
/// Supports multiple commencement dates for different provisions of the same Act.
/// </summary>
public class LegalEffectiveDate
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
    /// Foreign key to LegalRequirement (optional — can be framework-level).
    /// </summary>
    public Guid? LegalRequirementId { get; set; }

    /// <summary>
    /// Provision reference (e.g., 'Section 6(9)', 'Rule 4', 'Rules 3,5-16,22,23').
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string ProvisionReference { get; set; } = string.Empty;

    /// <summary>
    /// Description of what becomes effective.
    /// </summary>
    [MaxLength(500)]
    public string? Description { get; set; }

    /// <summary>
    /// Commencement notification reference (e.g., 'G.S.R. 843(E)').
    /// </summary>
    [MaxLength(100)]
    public string? CommencementNotification { get; set; }

    /// <summary>
    /// Official Gazette reference for the commencement notification.
    /// </summary>
    [MaxLength(300)]
    public string? GazetteReference { get; set; }

    /// <summary>
    /// Source URL for the commencement notification.
    /// </summary>
    [MaxLength(500)]
    public string? SourceUrl { get; set; }

    /// <summary>
    /// Effective date (when the provision takes legal effect).
    /// </summary>
    [Required]
    public DateTime EffectiveDate { get; set; }

    /// <summary>
    /// Whether this effective date has passed.
    /// </summary>
    public bool IsEffective { get; set; } = false;

    /// <summary>
    /// Applicability condition (e.g., 'all_data_fiduciaries', 'significant_data_fiduciaries').
    /// </summary>
    [MaxLength(200)]
    public string? ApplicabilityCondition { get; set; }

    /// <summary>
    /// Notes on the effective date.
    /// </summary>
    [MaxLength(1000)]
    public string? Notes { get; set; }

    /// <summary>
    /// Creation timestamp.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last update timestamp.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Navigation: The legal framework this effective date belongs to.
    /// </summary>
    [ForeignKey("LegalFrameworkId")]
    public virtual LegalFrameworkRegistry? LegalFramework { get; set; }

    /// <summary>
    /// Navigation: The legal requirement this effective date applies to (optional).
    /// </summary>
    [ForeignKey("LegalRequirementId")]
    public virtual LegalRequirement? LegalRequirement { get; set; }
}