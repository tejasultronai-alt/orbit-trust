using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// ConsentRecord — individual consent receipt.
/// Scoped to an organization.
/// </summary>
public class ConsentRecord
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
    /// User identity of the data principal who gave consent.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// The notice version this consent was given under.
    /// </summary>
    [Required]
    [ForeignKey("NoticeId")]
    public Guid NoticeId { get; set; }

    /// <summary>
    /// Product code this consent applies to.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string ProductCode { get; set; } = string.Empty;

    /// <summary>
    /// Foreign key to ProductRegistry.
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>
    /// Foreign key to Tenant identifier.
    /// </summary>
    public Guid? TenantId { get; set; }

    /// <summary>
    /// The specific processing purpose.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Purpose { get; set; } = string.Empty;

    /// <summary>
    /// Lawful basis for the consent.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string Basis { get; set; } = string.Empty;

    /// <summary>
    /// The notice version at time of consent.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string NoticeVersion { get; set; } = string.Empty;

    /// <summary>
    /// When consent was given, expressed as UTC.
    /// </summary>
    [Required]
    public DateTime GivenAt { get; set; }

    /// <summary>
    /// Hash of source IP address; raw IP never stored in logs or DB.
    /// </summary>
    [MaxLength(64)]
    public string IpAddressHash { get; set; } = string.Empty;

    /// <summary>
    /// Hash of user agent string; raw agent never stored in logs or DB.
    /// </summary>
    [MaxLength(64)]
    public string UserAgentHash { get; set; } = string.Empty;

    /// <summary>
    /// Append-only log of consent state changes.
    /// </summary>
    [MaxLength(500)]
    public string AuditTrail { get; set; } = string.Empty;

    /// <summary>
    /// When consent was withdrawn; null means the consent is still active.
    /// </summary>
    [DefaultValue(false)]
    public DateTime? WithdrawnAt { get; set; }

    /// <summary>
    /// Withdrawal action: stopped, retained_legitimate, or not_applicable.
    /// </summary>
    [MaxLength(20)]
    public string? WithdrawalAction { get; set; }

    /// <summary>
    /// Indicates whether the consent is currently active (not withdrawn).
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Updates the active status based on withdrawal status.
    /// </summary>
    public void UpdateActiveStatus()
    {
        IsActive = WithdrawnAt == null;
    }

    /// <summary>
    /// Timestamp when the consent record was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Timestamp when the consent record was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Navigation property to Organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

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
    /// The notice version this consent was given under.
    /// </summary>
    [ForeignKey("NoticeId")]
    public virtual ConsentNotice Notice { get; set; } = null!;
}