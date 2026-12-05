using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// OrganizationCompliancePack — links an organization to a compliance pack
/// with organization-specific configuration.
/// </summary>
public class OrganizationCompliancePack
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Foreign key to Organization.
    /// </summary>
    [Required]
    public Guid OrganizationId { get; set; }

    /// <summary>
    /// Foreign key to CompliancePack.
    /// </summary>
    [Required]
    public Guid CompliancePackId { get; set; }

    /// <summary>
    /// Whether this pack is enabled for this organization.
    /// </summary>
    public bool IsEnabled { get; set; } = false;

    /// <summary>
    /// Organization-specific configuration (JSON).
    /// </summary>
    [Column(TypeName = "jsonb")]
    public string? Configuration { get; set; }

    /// <summary>
    /// Who enabled this pack for the organization.
    /// </summary>
    public Guid? EnabledBy { get; set; }

    /// <summary>
    /// When the pack was enabled.
    /// </summary>
    public DateTime? EnabledAt { get; set; }

    /// <summary>
    /// Who disabled this pack (if applicable).
    /// </summary>
    public Guid? DisabledBy { get; set; }

    /// <summary>
    /// When the pack was disabled.
    /// </summary>
    public DateTime? DisabledAt { get; set; }

    /// <summary>
    /// Reason for disabling (if applicable).
    /// </summary>
    [MaxLength(500)]
    public string? DisableReason { get; set; }

    /// <summary>
    /// Creation timestamp.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last update timestamp.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Navigation: The organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// Navigation: The compliance pack.
    /// </summary>
    [ForeignKey("CompliancePackId")]
    public virtual CompliancePack? CompliancePack { get; set; }
}