using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// GrievanceCase — grievance/case submitted by a user regarding data privacy rights.
/// Scoped to an organization.
/// </summary>
public class GrievanceCase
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
    /// Foreign key to UserIdentity who submitted the grievance.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Description of the grievance.
    /// </summary>
    [Required]
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Category of the grievance, e.g., 'consent_violation', 'data_misuse', 'access_denied'.
    /// </summary>
    [MaxLength(100)]
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Current status: 'open', 'investigating', 'resolved', 'closed'.
    /// </summary>
    [DefaultValue("open")]
    public string Status { get; set; } = "open";

    /// <summary>
    /// When the grievance was created (UTC).
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// When the grievance was resolved (UTC, nullable).
    /// </summary>
    public DateTime? ResolvedAt { get; set; }

    /// <summary>
    /// Navigation property to Organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// The user who submitted the grievance.
    /// </summary>
    [ForeignKey("UserId")]
    public virtual UserIdentity User { get; set; } = null!;
}