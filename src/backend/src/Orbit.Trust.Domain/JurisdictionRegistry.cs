using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// JurisdictionRegistry — registry of legal jurisdictions (countries, states, regions)
/// that have applicable privacy/data protection laws.
/// </summary>
public class JurisdictionRegistry
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// ISO 3166-1 alpha-2 country code (e.g., 'IN', 'US', 'EU', 'GB').
    /// </summary>
    [Required]
    [MaxLength(10)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Full jurisdiction name (e.g., 'India', 'European Union', 'California').
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Jurisdiction type: 'country', 'state', 'region', 'supranational'.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string Type { get; set; } = "country";

    /// <summary>
    /// Parent jurisdiction ID (for states/regions within a country).
    /// </summary>
    public Guid? ParentJurisdictionId { get; set; }

    /// <summary>
    /// ISO 3166-1 alpha-3 code.
    /// </summary>
    [MaxLength(3)]
    public string? Alpha3Code { get; set; }

    /// <summary>
    /// Numeric code (UN M49).
    /// </summary>
    [MaxLength(3)]
    public string? NumericCode { get; set; }

    /// <summary>
    /// Official languages (comma-separated ISO 639-1 codes).
    /// </summary>
    [MaxLength(100)]
    public string? OfficialLanguages { get; set; }

    /// <summary>
    /// Whether this jurisdiction is active for compliance tracking.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Creation timestamp.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last update timestamp.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Navigation: Parent jurisdiction.
    /// </summary>
    [ForeignKey("ParentJurisdictionId")]
    public virtual JurisdictionRegistry? ParentJurisdiction { get; set; }

    /// <summary>
    /// Navigation: Child jurisdictions.
    /// </summary>
    public virtual ICollection<JurisdictionRegistry> ChildJurisdictions { get; set; } = new List<JurisdictionRegistry>();

    /// <summary>
    /// Navigation: Legal frameworks in this jurisdiction.
    /// </summary>
    public virtual ICollection<LegalFrameworkRegistry> LegalFrameworks { get; set; } = new List<LegalFrameworkRegistry>();
}