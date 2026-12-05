using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// ConsentWithdrawal — consent withdrawal record.
/// Scoped to an organization.
/// </summary>
public class ConsentWithdrawal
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
    /// The consent record this withdrawal relates to.
    /// </summary>
    [Required]
    [ForeignKey("ConsentRecordId")]
    public Guid ConsentRecordId { get; set; }

    /// <summary>
    /// When consent was withdrawn (UTC).
    /// </summary>
    [Required]
    public DateTime WithdrawnAt { get; set; }

    /// <summary>
    /// Action on consent-based data: stopped, retained_legitimate, or not_applicable.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string ActionOnData { get; set; } = string.Empty;

    /// <summary>
    /// Retention basis: statutory_hold, legitimate_purpose, or none.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string RetentionBasis { get; set; } = string.Empty;

    /// <summary>
    /// Whether the user was notified of the retention.
    /// </summary>
    [DefaultValue(false)]
    public bool NotificationSent { get; set; }

    /// <summary>
    /// JSON audit evidence of the withdrawal action.
    /// </summary>
    [MaxLength(500)]
    public string AuditEvidence { get; set; } = string.Empty;

    /// <summary>
    /// Timestamp when the withdrawal record was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Navigation property to Organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// The consent record this withdrawal relates to.
    /// </summary>
    [ForeignKey("ConsentRecordId")]
    public virtual ConsentRecord ConsentRecord { get; set; } = null!;
}