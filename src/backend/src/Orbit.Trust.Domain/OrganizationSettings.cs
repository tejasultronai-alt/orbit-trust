using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// OrganizationSettings — typed configuration settings for an organization.
/// Stored as individual rows for queryability and auditability.
/// </summary>
public class OrganizationSettings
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
    /// Setting key (e.g., "consent.retention_days", "privacy_notice.auto_publish").
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// Setting value (JSON string for complex types).
    /// </summary>
    [Required]
    [Column(TypeName = "jsonb")]
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// Setting type: string, number, boolean, json, array.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string Type { get; set; } = "string";

    /// <summary>
    /// Human-readable description.
    /// </summary>
    [MaxLength(500)]
    public string? Description { get; set; }

    /// <summary>
    /// Whether this setting is editable by organization admins (vs system-only).
    /// </summary>
    public bool IsEditable { get; set; } = true;

    /// <summary>
    /// Whether this setting requires organization owner approval to change.
    /// </summary>
    public bool RequiresOwnerApproval { get; set; } = false;

    /// <summary>
    /// Timestamp when the setting was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Timestamp when the setting was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Who last updated this setting.
    /// </summary>
    public Guid? UpdatedBy { get; set; }

    /// <summary>
    /// Navigation: The organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }
}