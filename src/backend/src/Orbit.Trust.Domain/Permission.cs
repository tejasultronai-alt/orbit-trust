using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// Permission — permission definition for RBAC.
/// </summary>
public class Permission
{
    /// <summary>
    /// Unique permission code, e.g., 'consent.read', 'consent.write', 'rights-request.read', 'super-admin'.
    /// </summary>
    [Key]
    [Required]
    [MaxLength(100)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Human-readable permission description.
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// JSON description of when this permission is granted and its scope.
    /// </summary>
    [MaxLength(500)]
    public string? Description { get; set; }

    /// <summary>
    /// Resource type: 'consent', 'rights-request', 'data-inventory', 'processor', 'retention', 'audit', 'organization', 'product'.
    /// </summary>
    [MaxLength(20)]
    public string ResourceType { get; set; } = string.Empty;

    /// <summary>
    /// Action: 'read', 'write', 'delete', 'authorize', 'execute'.
    /// </summary>
    [MaxLength(20)]
    public string Action { get; set; } = string.Empty;

    /// <summary>
    /// Is this permission active?
    /// </summary>
    [DefaultValue(true)]
    public bool IsActive { get; set; }

    /// <summary>
    /// Timestamp when the permission was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Timestamp when the permission was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Roles that include this permission.
    /// </summary>
    public virtual ICollection<Role> IncludingRoles { get; set; } = new List<Role>();
}