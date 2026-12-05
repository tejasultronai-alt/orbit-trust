using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// LegalFrameworkRegistry — registry of legal frameworks (Acts, Regulations, Directives)
/// within a jurisdiction.
/// </summary>
public class LegalFrameworkRegistry
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Foreign key to JurisdictionRegistry.
    /// </summary>
    [Required]
    public Guid JurisdictionId { get; set; }

    /// <summary>
    /// Framework code/short name (e.g., 'DPDP', 'GDPR', 'CCPA', 'UK-GDPR').
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Full framework name (e.g., 'Digital Personal Data Protection Act, 2023').
    /// </summary>
    [Required]
    [MaxLength(300)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Framework type: 'act', 'regulation', 'directive', 'rule', 'notification', 'guideline'.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string Type { get; set; } = "act";

    /// <summary>
    /// Official citation/reference (e.g., 'Act 26 of 2023', 'Regulation (EU) 2016/679').
    /// </summary>
    [MaxLength(200)]
    public string? Citation { get; set; }

    /// <summary>
    /// Enactment/Adoption date.
    /// </summary>
    public DateTime? EnactmentDate { get; set; }

    /// <summary>
    /// Official Gazette/Journal publication date.
    /// </summary>
    public DateTime? PublicationDate { get; set; }

    /// <summary>
    /// Official source URL for the framework text.
    /// </summary>
    [MaxLength(500)]
    public string? SourceUrl { get; set; }

    /// <summary>
    /// Description/summary of the framework.
    /// </summary>
    [MaxLength(2000)]
    public string? Description { get; set; }

    /// <summary>
    /// Whether this framework is currently in force.
    /// </summary>
    public bool IsInForce { get; set; } = true;

    /// <summary>
    /// Creation timestamp.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last update timestamp.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Navigation: The jurisdiction this framework belongs to.
    /// </summary>
    [ForeignKey("JurisdictionId")]
    public virtual JurisdictionRegistry? Jurisdiction { get; set; }

    /// <summary>
    /// Navigation: Legal requirements under this framework.
    /// </summary>
    public virtual ICollection<LegalRequirement> LegalRequirements { get; set; } = new List<LegalRequirement>();

    /// <summary>
    /// Navigation: Amendments to this framework.
    /// </summary>
    public virtual ICollection<LegalAmendment> Amendments { get; set; } = new List<LegalAmendment>();
}