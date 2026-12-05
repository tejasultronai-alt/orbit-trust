using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// ConsentEvent — consent give/withdrawal event log (append-only).
/// Scoped to an organization.
/// </summary>
public class ConsentEvent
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
    /// The consent record this event relates to.
    /// </summary>
    [Required]
    [ForeignKey("ConsentRecordId")]
    public Guid ConsentRecordId { get; set; }

    /// <summary>
    /// Event type: 'given' | 'withdrawn'.
    /// </summary>
    [Required]
    [MaxLength(10)]
    public string EventType { get; set; } = string.Empty;

    /// <summary>
    /// Source of the consent event, e.g., 'website-contact-form', 'api-client'.
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Source { get; set; } = string.Empty;

    /// <summary>
    /// When the event was recorded (UTC).
    /// </summary>
    [Required]
    public DateTime RecordedAt { get; set; }

    /// <summary>
    /// Hash of IP address (raw IP never stored in logs).
    /// </summary>
    [MaxLength(64)]
    public string? IpAddressHash { get; set; }

    /// <summary>
    /// Hash of user agent (raw agent never stored in logs).
    /// </summary>
    [MaxLength(64)]
    public string? UserAgentHash { get; set; }

    /// <summary>
    /// Legacy D1 ID for migration reference.
    /// </summary>
    [MaxLength(100)]
    public string? LegacyD1Id { get; set; }

    /// <summary>
    /// Timestamp when the consent event was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Navigation property to Organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// The consent record this event relates to.
    /// </summary>
    [ForeignKey("ConsentRecordId")]
    public virtual ConsentRecord ConsentRecord { get; set; } = null!;
}