using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// SecurityIncident — security incident and data breach management entity.
/// Enhancements include breach impact assessment, affected user count, notification tracking,
/// and Rule 7 compliance workflow with Board notification.
/// Scoped to an organization.
/// </summary>
public class SecurityIncident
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
    /// Unique incident reference code.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string IncidentId { get; set; } = string.Empty;

    /// <summary>
    /// Incident type: breach, security_incident, unauthorized_access, data_leak, ransomware, phishing, etc.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string IncidentType { get; set; } = string.Empty;

    /// <summary>
    /// Brief title/summary of the incident.
    /// </summary>
    [MaxLength(200)]
    public string? Title { get; set; }

    /// <summary>
    /// Detailed description of the incident.
    /// </summary>
    [Column(TypeName = "text")]
    public string? Description { get; set; }

    /// <summary>
    /// UTC when the incident was discovered/detected.
    /// </summary>
    public DateTime DiscoveryTime { get; set; }

    /// <summary>
    /// UTC when the incident occurred (or earliest occurrence time).
    /// </summary>
    public DateTime? OccurrenceTime { get; set; }

    /// <summary>
    /// Whether personal data was affected.
    /// </summary>
    public bool PersonalDataInvolved { get; set; }

    /// <summary>
    /// Number of data principals affected (estimated or exact).
    /// </summary>
    public int? AffectedDataPrincipals { get; set; }

    /// <summary>
    /// Number of records breached (estimated or exact).
    /// </summary>
    public int? RecordsAffected { get; set; }

    /// <summary>
    /// Categories of personal data involved (e.g., 'name,email,mobile; or 'aadhaar,pan').
    /// </summary>
    [MaxLength(200)]
    public string? DataCategoriesInvolved { get; set; }

    /// <summary>
    /// Initial containment measures taken.
    /// </summary>
    [MaxLength(500)]
    public string? ContainmentMeasures { get; set; }

    /// <summary>
    /// Root cause analysis summary.
    /// </summary>
    [MaxLength(1000)]
    public string? RootCauseAnalysis { get; set; }

    /// <summary>
    /// Remediation actions taken or planned.
    /// </summary>
    [MaxLength(1000)]
    public string? RemediationActions { get; set; }

    /// <summary>
    /// Status: PENDING_INVESTIGATION, INVESTIGATING, CONTAINED, ERADICATED, RECOVERING, CLOSED.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "PENDING_INVESTIGATION";

    /// <summary>
    /// Whether Board (management) notification has been made.
    /// </summary>
    public bool BoardNotificationMade { get; set; }

    /// <summary>
    /// UTC when Board notification was made.
    /// </summary>
    public DateTime? BoardNotificationTime { get; set; }

    /// <summary>
    /// Whether regulatory authority notification has been made (under DPDP Rule 7).
    /// </summary>
    public bool RegulatoryNotificationMade { get; set; }

    /// <summary>
    /// UTC when regulatory authority notification was made.
    /// </summary>
    public DateTime? RegulatoryNotificationTime { get; set; }

    /// <summary>
    /// Reference number from the regulatory authority, if applicable.
    /// </summary>
    [MaxLength(100)]
    public string? RegulatoryReferenceNumber { get; set; }

    /// <summary>
    /// Notification status: NOT_REQUIRED, NOTIFIED_PENDING, NOTIFIED_REGULATORY, NOTIFIED_BOARD.
    /// </summary>
    [MaxLength(30)]
    public string NotificationStatus { get; set; } = "NOT_REQUIRED";

    /// <summary>
    /// UTC when the incident was resolved/closed.
    /// </summary>
    public DateTime? ResolvedAt { get; set; }

    /// <summary>
    /// UTC when the incident record was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// UTC when the incident record was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Foreign key to the product where the incident occurred.
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>
    /// Original product identifier retained when a legacy value cannot be resolved to a ProductRegistry record.
    /// </summary>
    [MaxLength(100)]
    public string? LegacyProductId { get; set; }

    /// <summary>
    /// Foreign key to the tenant the incident relates to.
    /// </summary>
    public Guid? TenantId { get; set; }

    /// <summary>
    /// Foreign key to the operator profile who created the incident record.
    /// </summary>
    public Guid? OperatorId { get; set; }

    /// <summary>
    /// Navigation property to Organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// The product where the incident occurred.
    /// </summary>
    [ForeignKey("ProductId")]
    public virtual ProductRegistry? Product { get; set; }

    /// <summary>
    /// The tenant the incident relates to.
    /// </summary>
    [ForeignKey("TenantId")]
    public virtual Tenant? Tenant { get; set; }

    /// <summary>
    /// The operator profile who created the incident record.
    /// </summary>
    [ForeignKey("OperatorId")]
    public virtual OperatorProfile? Operator { get; set; }
}