using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// UserIdentity — human user identity (linked to MunimG identity-access service).
/// </summary>
public class UserIdentity
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Username or user principal name.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// Email address (hashed at rest; raw email not stored in logs).
    /// </summary>
    [MaxLength(100)]
    public string? Email { get; set; }

    /// <summary>
    /// Hashed external identity provider subject identifier.
    /// </summary>
    [MaxLength(500)]
    public string? ProviderSubjectId { get; set; }

    /// <summary>
    /// JSON array of role names assigned to this user.
    /// </summary>
    [MaxLength(500)]
    public string? AssignedRoles { get; set; } // e.g., ["Operator", "TenantAdmin"]

    /// <summary>
    /// JSON array of permission codes directly granted to this user.
    /// </summary>
    [MaxLength(500)]
    public string? DirectPermissions { get; set; }

    /// <summary>
    /// Display name of the user.
    /// </summary>
    [MaxLength(200)]
    public string? DisplayName { get; set; }

    /// <summary>
    /// Department or organizational unit.
    /// </summary>
    [MaxLength(100)]
    public string? Department { get; set; }

    /// <summary>
    /// Is this user account active?
    /// </summary>
    [DefaultValue(true)]
    public bool IsActive { get; set; }

    /// <summary>
    /// Timestamp when the user record was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Timestamp when the user record was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Consent records where this user is the data principal.
    /// </summary>
    public virtual ICollection<ConsentRecord> ConsentRecords { get; set; } = new List<ConsentRecord>();

    /// <summary>
    /// Privacy requests initiated by this user.
    /// </summary>
    public virtual ICollection<PrivacyRequest> PrivacyRequests { get; set; } = new List<PrivacyRequest>();

    /// <summary>
    /// Grievance cases submitted by this user (nullable, anonymous possible).
    /// </summary>
    public virtual ICollection<GrievanceCase>? GrievanceCases { get; set; }
}