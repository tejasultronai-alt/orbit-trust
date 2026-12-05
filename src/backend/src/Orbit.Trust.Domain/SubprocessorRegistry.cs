using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// SubprocessorRegistry — registry of subprocessors engaged by data processors.
/// Required for DPA transparency and Data Principal rights.
/// Scoped to the organization that owns the DPA.
/// </summary>
public class SubprocessorRegistry
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Foreign key to Organization (the organization that owns this subprocessor relationship).
    /// </summary>
    [Required]
    public Guid OrganizationId { get; set; }

    /// <summary>
    /// Foreign key to DataProcessingAgreement.
    /// </summary>
    [Required]
    public Guid DataProcessingAgreementId { get; set; }

    /// <summary>
    /// Foreign key to Organization (the subprocessor organization).
    /// </summary>
    [Required]
    public Guid SubprocessorOrganizationId { get; set; }

    /// <summary>
    /// Subprocessor name.
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Subprocessor legal entity name.
    /// </summary>
    [MaxLength(200)]
    public string? LegalName { get; set; }

    /// <summary>
    /// Subprocessor contact email.
    /// </summary>
    [MaxLength(200)]
    [EmailAddress]
    public string? ContactEmail { get; set; }

    /// <summary>
    /// Subprocessor website.
    /// </summary>
    [MaxLength(500)]
    public string? Website { get; set; }

    /// <summary>
    /// Description of processing activities performed by subprocessor.
    /// </summary>
    [MaxLength(1000)]
    public string? ProcessingDescription { get; set; }

    /// <summary>
    /// Data categories processed by subprocessor.
    /// </summary>
    [MaxLength(500)]
    public string? DataCategories { get; set; }

    /// <summary>
    /// Location of processing (country/region).
    /// </summary>
    [MaxLength(100)]
    public string? ProcessingLocation { get; set; }

    /// <summary>
    /// Whether cross-border transfer to subprocessor occurs.
    /// </summary>
    public bool CrossBorderTransfer { get; set; }

    /// <summary>
    /// Transfer mechanism if cross-border.
    /// </summary>
    [MaxLength(100)]
    public string? TransferMechanism { get; set; }

    /// <summary>
    /// Subprocessor's security certifications (ISO 27001, SOC 2, etc.).
    /// </summary>
    [MaxLength(500)]
    public string? Certifications { get; set; }

    /// <summary>
    /// Date subprocessor was engaged.
    /// </summary>
    public DateTime EngagedDate { get; set; }

    /// <summary>
    /// Date subprocessor agreement expires.
    /// </summary>
    public DateTime? ExpiryDate { get; set; }

    /// <summary>
    /// Status: ACTIVE, PENDING, TERMINATED, UNDER_REVIEW.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "ACTIVE";

    /// <summary>
    /// Whether Data Principal notification was sent (required for new subprocessors).
    /// </summary>
    public bool DataPrincipalNotified { get; set; }

    /// <summary>
    /// Date of Data Principal notification.
    /// </summary>
    public DateTime? NotificationDate { get; set; }

    /// <summary>
    /// Whether subprocessor has signed DPA.
    /// </summary>
    public bool DpaSigned { get; set; }

    /// <summary>
    /// DPA signed date.
    /// </summary>
    public DateTime? DpaSignedDate { get; set; }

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
    /// Navigation property to DataProcessingAgreement.
    /// </summary>
    [ForeignKey("DataProcessingAgreementId")]
    public virtual DataProcessingAgreement? DataProcessingAgreement { get; set; }

    /// <summary>
    /// Navigation property to subprocessor Organization.
    /// </summary>
    [ForeignKey("SubprocessorOrganizationId")]
    public virtual Organization? SubprocessorOrganization { get; set; }
}