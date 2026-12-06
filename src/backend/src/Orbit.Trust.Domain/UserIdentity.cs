using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// UserIdentity — human user identity (linked to external identity provider).
/// Users can belong to multiple organizations via OrganizationMembership.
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
    /// Identity provider name (e.g., "enterprise-idp", "google", "microsoft", "github").
    /// </summary>
    [MaxLength(50)]
    public string? ProviderName { get; set; }

    /// <summary>
    /// Display name of the user.
    /// </summary>
    [MaxLength(200)]
    public string? DisplayName { get; set; }

    /// <summary>
    /// Is this user account active globally?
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
    /// Last login timestamp.
    /// </summary>
    public DateTime? LastLoginAt { get; set; }

    /// <summary>
    /// Navigation: Organization memberships.
    /// </summary>
    public virtual ICollection<OrganizationMembership> Memberships { get; set; } = new List<OrganizationMembership>();

    /// <summary>
    /// Navigation: Consent records where this user is the data principal.
    /// </summary>
    public virtual ICollection<ConsentRecord> ConsentRecords { get; set; } = new List<ConsentRecord>();

    /// <summary>
    /// Navigation: Privacy requests initiated by this user.
    /// </summary>
    public virtual ICollection<PrivacyRequest> PrivacyRequests { get; set; } = new List<PrivacyRequest>();

    /// <summary>
    /// Navigation: Grievance cases submitted by this user.
    /// </summary>
    public virtual ICollection<GrievanceCase>? GrievanceCases { get; set; }

    /// <summary>
    /// Navigation: Admin audit logs for this user.
    /// </summary>
    public virtual ICollection<AdminAuditLog> AdminAuditLogs { get; set; } = new List<AdminAuditLog>();

    /// <summary>
    /// Navigation: Evidence exports created/approved by this user.
    /// </summary>
    public virtual ICollection<EvidenceExport> EvidenceExportsCreated { get; set; } = new List<EvidenceExport>();

    /// <summary>
    /// Navigation: Evidence exports approved by this user.
    /// </summary>
    public virtual ICollection<EvidenceExport> EvidenceExportsApproved { get; set; } = new List<EvidenceExport>();

    /// <summary>
    /// Navigation: Compliance evidence created by this user.
    /// </summary>
    public virtual ICollection<ComplianceEvidence> ComplianceEvidenceCreated { get; set; } = new List<ComplianceEvidence>();
}