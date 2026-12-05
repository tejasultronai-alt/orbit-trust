using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// ConsentLedger — append-only ledger of all consent events.
/// Immutable record of every consent grant, withdrawal, modification.
/// Provides cryptographic evidence chain for compliance verification.
/// </summary>
public class ConsentLedger
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Unique ledger entry reference.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string EntryId { get; set; } = string.Empty;

    /// <summary>
    /// Foreign key to ProductRegistry.
    /// </summary>
    public Guid ProductId { get; set; }

    /// <summary>
    /// Foreign key to Tenant.
    /// </summary>
    public Guid? TenantId { get; set; }

    /// <summary>
    /// Foreign key to Organization.
    /// </summary>
    public Guid OrganizationId { get; set; }

    /// <summary>
    /// Data Principal identifier (pseudonymized or actual based on configuration).
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string DataPrincipalId { get; set; } = string.Empty;

    /// <summary>
    /// Foreign key to ConsentNotice (the notice version at time of consent).
    /// </summary>
    public Guid? NoticeId { get; set; }

    /// <summary>
    /// Foreign key to ProcessingActivity.
    /// </summary>
    public Guid? ProcessingActivityId { get; set; }

    /// <summary>
    /// Event type: GRANTED, WITHDRAWN, MODIFIED, EXPIRED, RENEWED.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string EventType { get; set; } = string.Empty;

    /// <summary>
    /// Consent status after this event: ACTIVE, WITHDRAWN, EXPIRED.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string ConsentStatus { get; set; } = string.Empty;

    /// <summary>
    /// Granular consent choices (JSON: purpose -> true/false).
    /// </summary>
    [Column(TypeName = "json")]
    public string? ConsentChoices { get; set; }

    /// <summary>
    /// Legal basis for this consent.
    /// </summary>
    [MaxLength(50)]
    public string? LegalBasis { get; set; }

    /// <summary>
    /// Method of consent collection: explicit, implicit, written, oral, electronic.
    /// </summary>
    [MaxLength(30)]
    public string? CollectionMethod { get; set; }

    /// <summary>
    /// Source of consent: web_form, mobile_app, api, paper, verbal, third_party.
    /// </summary>
    [MaxLength(30)]
    public string? Source { get; set; }

    /// <summary>
    /// IP address (SHA-256 hashed) at time of consent.
    /// </summary>
    [MaxLength(64)]
    public string? HashedIp { get; set; }

    /// <summary>
    /// User agent at time of consent.
    /// </summary>
    [MaxLength(500)]
    public string? UserAgent { get; set; }

    /// <summary>
    /// Geographic location (country/region) at time of consent.
    /// </summary>
    [MaxLength(100)]
    public string? Location { get; set; }

    /// <summary>
    /// Evidence reference (document ID, file hash, etc.).
    /// </summary>
    [MaxLength(200)]
    public string? EvidenceReference { get; set; }

    /// <summary>
    /// SHA-256 hash of the consent record for integrity verification.
    /// </summary>
    [MaxLength(64)]
    public string? RecordHash { get; set; }

    /// <summary>
    /// Previous entry hash for chain integrity (blockchain-style).
    /// </summary>
    [MaxLength(64)]
    public string? PreviousEntryHash { get; set; }

    /// <summary>
    /// Correlation ID for tracing across systems.
    /// </summary>
    [MaxLength(100)]
    public string? CorrelationId { get; set; }

    /// <summary>
    /// Timestamp of the consent event (UTC).
    /// </summary>
    public DateTime EventTimestamp { get; set; }

    /// <summary>
    /// When this ledger entry was recorded (UTC).
    /// </summary>
    public DateTime RecordedAt { get; set; }

    /// <summary>
    /// Navigation property to Product.
    /// </summary>
    [ForeignKey("ProductId")]
    public virtual ProductRegistry? Product { get; set; }

    /// <summary>
    /// Navigation property to Tenant.
    /// </summary>
    [ForeignKey("TenantId")]
    public virtual Tenant? Tenant { get; set; }

    /// <summary>
    /// Navigation property to Organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// Navigation property to ConsentNotice.
    /// </summary>
    [ForeignKey("NoticeId")]
    public virtual ConsentNotice? Notice { get; set; }

    /// <summary>
    /// Navigation property to ProcessingActivity.
    /// </summary>
    [ForeignKey("ProcessingActivityId")]
    public virtual ProcessingActivity? ProcessingActivity { get; set; }
}