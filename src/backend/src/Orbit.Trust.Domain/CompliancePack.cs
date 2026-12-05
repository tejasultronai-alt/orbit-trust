using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// CompliancePack — a jurisdiction-specific compliance package that can be
/// enabled/disabled for an organization or deployment.
/// </summary>
public class CompliancePack
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Unique pack identifier (e.g., 'india-dpdp', 'eu-gdpr', 'us-ccpa').
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Human-readable name (e.g., 'India DPDP Compliance Pack', 'EU GDPR Compliance Pack').
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Foreign key to JurisdictionRegistry.
    /// </summary>
    [Required]
    public Guid JurisdictionId { get; set; }

    /// <summary>
    /// Description of the compliance pack.
    /// </summary>
    [MaxLength(1000)]
    public string? Description { get; set; }

    /// <summary>
    /// Pack version (semantic versioning).
    /// </summary>
    [MaxLength(20)]
    public string Version { get; set; } = "1.0.0";

    /// <summary>
    /// Whether this pack is enabled for the organization/deployment.
    /// </summary>
    public bool IsEnabled { get; set; } = false;

    /// <summary>
    /// Whether this pack is a core/system pack (cannot be disabled).
    /// </summary>
    public bool IsCorePack { get; set; } = false;

    /// <summary>
    /// Minimum ORBIT TRUST version required.
    /// </summary>
    [MaxLength(20)]
    public string? MinimumOrbitTrustVersion { get; set; }

    /// <summary>
    /// Pack author/maintainer.
    /// </summary>
    [MaxLength(200)]
    public string? Maintainer { get; set; }

    /// <summary>
    /// Pack source URL (e.g., GitHub repository).
    /// </summary>
    [MaxLength(500)]
    public string? SourceUrl { get; set; }

    /// <summary>
    /// License for the compliance pack.
    /// </summary>
    [MaxLength(100)]
    public string? License { get; set; }

    /// <summary>
    /// Creation timestamp.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last update timestamp.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Navigation: The jurisdiction this pack applies to.
    /// </summary>
    [ForeignKey("JurisdictionId")]
    public virtual JurisdictionRegistry? Jurisdiction { get; set; }

    /// <summary>
    /// Navigation: Organization-specific pack configurations.
    /// </summary>
    public virtual ICollection<OrganizationCompliancePack> OrganizationPacks { get; set; } = new List<OrganizationCompliancePack>();
}