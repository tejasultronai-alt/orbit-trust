using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// UserRole — many-to-many relationship join entity between UserIdentity and Role.
/// Scoped to an organization.
/// </summary>
public class UserRole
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
    public Guid UserId { get; set; }

    /// <summary>
    /// Foreign key to Role.
    /// </summary>
    public Guid RoleId { get; set; }

    /// <summary>
    /// Navigation property to Organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// The user principal.
    /// </summary>
    [ForeignKey("UserId")]
    public virtual UserIdentity User { get; set; } = null!;

    /// <summary>
    /// The assigned role.
    /// </summary>
    [ForeignKey("RoleId")]
    public virtual Role Role { get; set; } = null!;
}