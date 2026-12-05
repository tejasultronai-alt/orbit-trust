using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// ConsentNotice — privacy notice version registry per product and tenant.
/// Scoped to an organization.
/// </summary>
public class ConsentNotice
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
    /// Notice version, e.g., 'v1.0', 'v1.1'.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Version { get; set; } = string.Empty;

    /// <summary>
    /// Product code this notice applies to.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string ProductCode { get; set; } = string.Empty;

    /// <summary>
    /// Foreign key to ProductRegistry.
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>
    /// Foreign key to Tenant.
    /// </summary>
    public Guid? TenantId { get; set; }

    /// <summary>
    /// When this notice version becomes effective.
    /// </summary>
    [MaxLength(500)]
    public DateTime? EffectiveFrom { get; set; }

    /// <summary>
    /// When this notice version retires (null = current).
    /// </summary>
    [MaxLength(500)]
    public DateTime? EffectiveUntil { get; set; }

    /// <summary>
    /// JSON array of processing purposes.
    /// </summary>
    [MaxLength(500)]
    public string? ProcessingPurposes { get; set; }

    /// <summary>
    /// JSON array of lawful bases.
    /// </summary>
    [MaxLength(500)]
    public string? LawfulBases { get; set; }

    /// <summary>
    /// JSON array of data categories.
    /// </summary>
    [MaxLength(500)]
    public string? DataCategories { get; set; }

    /// <summary>
    /// JSON array of consumer rights.
    /// </summary>
    [MaxLength(500)]
    public string? ConsumerRights { get; set; }

    /// <summary>
    /// Is this the currently active version?
    /// </summary>
    [DefaultValue(true)]
    public bool IsCurrent { get; set; }

    /// <summary>
    /// URL where the full notice text can be retrieved.
    /// </summary>
    [MaxLength(2000)]
    public string? DownloadUrl { get; set; }

    /// <summary>
    /// Admin/user who registered the notice.
    /// </summary>
    [MaxLength(100)]
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// Timestamp when the notice was registered.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Timestamp when the notice was last updated.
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
    /// Consent purposes associated with this notice.
    /// </summary>
    public virtual ICollection<ConsentPurpose> AssociatedPurposes { get; set; } = new List<ConsentPurpose>();

    /// <summary>
    /// Consent records created under this notice version.
    /// </summary>
    public virtual ICollection<ConsentRecord> ConsentRecords { get; set; } = new List<ConsentRecord>();
}
