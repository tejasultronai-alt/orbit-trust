using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// OrganizationInvitation — tracks invitations sent to users to join an organization.
/// </summary>
public class OrganizationInvitation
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
    /// Email address of the invitee.
    /// </summary>
    [Required]
    [MaxLength(200)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Role to assign upon acceptance.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string Role { get; set; } = "member";

    /// <summary>
    /// JSON array of additional permissions.
    /// </summary>
    [MaxLength(1000)]
    public string? Permissions { get; set; }

    /// <summary>
    /// Invitation token (secure random, hashed at rest).
    /// </summary>
    [Required]
    [MaxLength(256)]
    public string TokenHash { get; set; } = string.Empty;

    /// <summary>
    /// Invitation status: pending, accepted, expired, revoked.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "pending";

    /// <summary>
    /// Who sent the invitation.
    /// </summary>
    [Required]
    public Guid InvitedBy { get; set; }

    /// <summary>
    /// Timestamp when the invitation was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Timestamp when the invitation expires.
    /// </summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>
    /// Timestamp when the invitation was accepted.
    /// </summary>
    public DateTime? AcceptedAt { get; set; }

    /// <summary>
    /// Timestamp when the invitation was revoked.
    /// </summary>
    public DateTime? RevokedAt { get; set; }

    /// <summary>
    /// Navigation: The organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }
}