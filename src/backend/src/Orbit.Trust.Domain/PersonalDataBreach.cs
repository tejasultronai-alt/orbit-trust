using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// PersonalDataBreach — detailed breach record for DPDP Rule 7 compliance.
/// Links to SecurityIncident but provides breach-specific fields for regulatory notification.
/// Scoped to an organization.
/// </summary>
public class PersonalDataBreach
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
    /// Foreign key to SecurityIncident.
    /// </summary>
    [Required]
    public Guid SecurityIncidentId { get; set; }

    /// <summary>
    /// Unique breach reference number.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string BreachReference { get; set; } = string.Empty;

    /// <summary>
    /// Breach type: CONFIDENTIALITY, INTEGRITY, AVAILABILITY.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string BreachType { get; set; } = string.Empty;

    /// <summary>
    /// Number of Data Principals affected.
    /// </summary>
    public int AffectedDataPrincipals { get; set; }

    /// <summary>
    /// Categories of personal data breached.
    /// </summary>
    [MaxLength(500)]
    public string? DataCategoriesAffected { get; set; }

    /// <summary>
    /// Approximate number of records breached.
    /// </summary>
    public long? RecordsAffected { get; set; }

    /// <summary>
    /// Likely consequences for Data Principals.
    /// </summary>
    [MaxLength(1000)]
    public string? LikelyConsequences { get; set; }

    /// <summary>
    /// Measures taken to address the breach.
    /// </summary>
    [MaxLength(1000)]
    public string? MeasuresTaken { get; set; }

    /// <summary>
    /// Measures to mitigate adverse effects.
    /// </summary>
    [MaxLength(1000)]
    public string? MitigationMeasures { get; set; }

    /// <summary>
    /// Whether Data Protection Board notification is required (Rule 7).
    /// </summary>
    public bool BoardNotificationRequired { get; set; }

    /// <summary>
    /// Whether Board notification has been made.
    /// </summary>
    public bool BoardNotified { get; set; }

    /// <summary>
    /// Board notification timestamp.
    /// </summary>
    public DateTime? BoardNotifiedAt { get; set; }

    /// <summary>
    /// Board notification reference number.
    /// </summary>
    [MaxLength(100)]
    public string? BoardNotificationRef { get; set; }

    /// <summary>
    /// Whether affected Data Principals have been notified.
    /// </summary>
    public bool DataPrincipalsNotified { get; set; }

    /// <summary>
    /// Data Principal notification timestamp.
    /// </summary>
    public DateTime? DataPrincipalsNotifiedAt { get; set; }

    /// <summary>
    /// Notification method used.
    /// </summary>
    [MaxLength(50)]
    public string? NotificationMethod { get; set; }

    /// <summary>
    /// Whether law enforcement has been notified.
    /// </summary>
    public bool LawEnforcementNotified { get; set; }

    /// <summary>
    /// Law enforcement notification timestamp.
    /// </summary>
    public DateTime? LawEnforcementNotifiedAt { get; set; }

    /// <summary>
    /// Law enforcement reference.
    /// </summary>
    [MaxLength(100)]
    public string? LawEnforcementRef { get; set; }

    /// <summary>
    /// Root cause analysis.
    /// </summary>
    [MaxLength(2000)]
    public string? RootCause { get; set; }

    /// <summary>
    /// Remediation plan.
    /// </summary>
    [MaxLength(2000)]
    public string? RemediationPlan { get; set; }

    /// <summary>
    /// Remediation completion timestamp.
    /// </summary>
    public DateTime? RemediationCompletedAt { get; set; }

    /// <summary>
    /// Lessons learned.
    /// </summary>
    [MaxLength(2000)]
    public string? LessonsLearned { get; set; }

    /// <summary>
    /// Status: IDENTIFIED, CONTAINED, INVESTIGATING, NOTIFIED, REMEDIATED, CLOSED.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "IDENTIFIED";

    /// <summary>
    /// Creation timestamp.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last update timestamp.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Navigation property to Organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// Navigation property to SecurityIncident.
    /// </summary>
    [ForeignKey("SecurityIncidentId")]
    public virtual SecurityIncident? SecurityIncident { get; set; }
}