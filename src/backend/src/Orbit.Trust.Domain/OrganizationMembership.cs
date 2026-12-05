using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// OrganizationMembership — links users to organizations with roles.
/// A user can belong to multiple organizations with different roles.
/// </summary>
public class OrganizationMembership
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
    /// Foreign key to UserIdentity.
    /// </summary>
    [Required]
    public Guid UserId { get; set; }

    /// <summary>
    /// Role within the organization: owner, admin, member, viewer, developer, auditor.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string Role { get; set; } = "member";

    /// <summary>
    /// JSON array of additional permissions specific to this membership.
    /// </summary>
    [MaxLength(1000)]
    public string? Permissions { get; set; }

    /// <summary>
    /// Status: active, pending, suspended, revoked.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "active";

    /// <summary>
    /// Who invited this user (if applicable).
    /// </summary>
    public Guid? InvitedBy { get; set; }

    /// <summary>
    /// Timestamp when the membership was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Timestamp when the membership was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Timestamp when the membership was activated.
    /// </summary>
    public DateTime? ActivatedAt { get; set; }

    /// <summary>
    /// Timestamp when the membership was revoked (if applicable).
    /// </summary>
    public DateTime? RevokedAt { get; set; }

    /// <summary>
    /// Navigation: The organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// Navigation: The user.
    /// </summary>
    [ForeignKey("UserId")]
    public virtual UserIdentity? User { get; set; }
}