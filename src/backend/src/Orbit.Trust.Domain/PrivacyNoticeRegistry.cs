using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// PrivacyNoticeRegistry — versioned privacy notice management.
/// Each notice version is immutable once published. Supports multiple products and languages.
/// Scoped to an organization.
/// </summary>
public class PrivacyNoticeRegistry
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
    /// Foreign key to ProductRegistry.
    /// </summary>
    public Guid ProductId { get; set; }

    /// <summary>
    /// Foreign key to Tenant (optional).
    /// </summary>
    public Guid? TenantId { get; set; }

    /// <summary>
    /// Notice version (semantic versioning: major.minor.patch).
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string Version { get; set; } = string.Empty;

    /// <summary>
    /// Language code (ISO 639-1, e.g., "en", "hi", "ta").
    /// </summary>
    [Required]
    [MaxLength(10)]
    public string Language { get; set; } = "en";

    /// <summary>
    /// Title of the privacy notice.
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Full notice content (Markdown or HTML).
    /// </summary>
    [Required]
    [Column(TypeName = "text")]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Summary of changes from previous version.
    /// </summary>
    [MaxLength(1000)]
    public string? ChangeSummary { get; set; }

    /// <summary>
    /// Effective date of this version.
    /// </summary>
    public DateTime EffectiveDate { get; set; }

    /// <summary>
    /// Expiry date (when a new version takes effect).
    /// </summary>
    public DateTime? ExpiryDate { get; set; }

    /// <summary>
    /// Whether this is the current active version.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Whether this version has been published to users.
    /// </summary>
    public bool IsPublished { get; set; }

    /// <summary>
    /// Publication date.
    /// </summary>
    public DateTime? PublishedAt { get; set; }

    /// <summary>
    /// Data categories covered by this notice.
    /// </summary>
    [MaxLength(500)]
    public string? DataCategories { get; set; }

    /// <summary>
    /// Processing purposes covered by this notice.
    /// </summary>
    [MaxLength(500)]
    public string? ProcessingPurposes { get; set; }

    /// <summary>
    /// Legal bases referenced in this notice.
    /// </summary>
    [MaxLength(500)]
    public string? LegalBases { get; set; }

    /// <summary>
    /// Data Principal rights explained in this notice.
    /// </summary>
    [MaxLength(500)]
    public string? DataPrincipalRights { get; set; }

    /// <summary>
    /// Contact information for privacy inquiries.
    /// </summary>
    [MaxLength(500)]
    public string? ContactInformation { get; set; }

    /// <summary>
    /// Grievance redressal mechanism details.
    /// </summary>
    [MaxLength(500)]
    public string? GrievanceMechanism { get; set; }

    /// <summary>
    /// Data Protection Officer contact (if applicable).
    /// </summary>
    [MaxLength(500)]
    public string? DpoContact { get; set; }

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
    /// Navigation property to Product.
    /// </summary>
    [ForeignKey("ProductId")]
    public virtual ProductRegistry? Product { get; set; }

    /// <summary>
    /// Navigation property to Tenant.
    /// </summary>
    [ForeignKey("TenantId")]
    public virtual Tenant? Tenant { get; set; }
}