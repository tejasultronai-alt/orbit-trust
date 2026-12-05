using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// LegalAmendment — tracks amendments to legal frameworks.
/// Each amendment creates a new version of affected requirements.
/// </summary>
public class LegalAmendment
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
    /// Amendment number/identifier (e.g., 'Amendment 1', 'G.S.R. 846(E)').
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string AmendmentNumber { get; set; } = string.Empty;

    /// <summary>
    /// Amendment title/description.
    /// </summary>
    [MaxLength(500)]
    public string? Title { get; set; }

    /// <summary>
    /// Official Gazette/Journal notification reference.
    /// </summary>
    [Required]
    [MaxLength(300)]
    public string GazetteReference { get; set; } = string.Empty;

    /// <summary>
    /// Source URL for the amendment notification.
    /// </summary>
    [MaxLength(500)]
    public string? SourceUrl { get; set; }

    /// <summary>
    /// Publication date of the amendment notification.
    /// </summary>
    public DateTime PublicationDate { get; set; }

    /// <summary>
    /// Effective date of the amendment.
    /// </summary>
    public DateTime EffectiveDate { get; set; }

    /// <summary>
    /// Summary of changes introduced by this amendment.
    /// </summary>
    [MaxLength(2000)]
    public string? ChangesSummary { get; set; }

    /// <summary>
    /// Whether this amendment has been processed (requirements versioned).
    /// </summary>
    public bool IsProcessed { get; set; } = false;

    /// <summary>
    /// Date when the amendment was processed.
    /// </summary>
    public DateTime? ProcessedAt { get; set; }

    /// <summary>
    /// Who processed this amendment.
    /// </summary>
    public Guid? ProcessedBy { get; set; }

    /// <summary>
    /// Creation timestamp.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last update timestamp.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Navigation: The legal framework this amendment belongs to.
    /// </summary>
    [ForeignKey("LegalFrameworkId")]
    public virtual LegalFrameworkRegistry? LegalFramework { get; set; }
}