using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// DataProcessingAgreement — DPA registry for ORBIT TRUST.
/// Documents data processing relationships where the organization acts as Data Fiduciary/Processor
/// and customer organizations where the organization processes personal data under customer instructions.
/// Scoped to an organization.
/// </summary>
public class DataProcessingAgreement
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
    /// Unique agreement reference code.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string AgreementId { get; set; } = string.Empty;

    /// <summary>
    /// Foreign key to BusinessCustomer.
    /// </summary>
    public Guid? CustomerId { get; set; }

    /// <summary>
    /// Foreign key to ProductRegistry (the product(s) covered by this DPA).
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>
    /// Role of the organization in this processing: 'data_fiduciary' or 'data_processor'.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string OrbitRole { get; set; } = "data_fiduciary";

    /// <summary>
    /// Role of the customer: 'data_fiduciary' or 'data_principal'.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string CustomerRole { get; set; } = "data_fiduciary";

    /// <summary>
    /// Processing instructions from customer to the organization.
    /// </summary>
    [Column(TypeName = "text")]
    public string? ProcessingInstructions { get; set; }

    /// <summary>
    /// Data categories covered by the agreement.
    /// </summary>
    [MaxLength(500)]
    public string? DataCategories { get; set; }

    /// <summary>
    /// Purpose of processing as described in the agreement.
    /// </summary>
    [MaxLength(200)]
    public string? ProcessingPurpose { get; set; }

    /// <summary>
    /// Date the agreement became effective.
    /// </summary>
    public DateTime EffectiveDate { get; set; }

    /// <summary>
    /// Date the agreement expires or expired.
    /// </summary>
    public DateTime? ExpiryDate { get; set; }

    /// <summary>
    /// Status: ACTIVE, EXPIRED, TERMINATED, PENDING_REVIEW.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "ACTIVE";

    /// <summary>
    /// Subprocessors engaged under this agreement.
    /// </summary>
    [MaxLength(500)]
    public string? Subprocessors { get; set; }

    /// <summary>
    /// Data return or deletion terms at agreement end.
    /// </summary>
    [MaxLength(500)]
    public string? DataReturnDeletionTerms { get; set; }

    /// <summary>
    /// Security obligations per the agreement.
    /// </summary>
    [MaxLength(500)]
    public string? SecurityObligations { get; set; }

    /// <summary>
    /// Date the agreement was last reviewed.
    /// </summary>
    public DateTime? LastReviewedDate { get; set; }

    /// <summary>
    /// Creation timestamp.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last update timestamp.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Foreign key to Tenant.
    /// </summary>
    public Guid? TenantId { get; set; }

    /// <summary>
    /// Navigation: The organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// Foreign key to the product that this DPA applies to.
    /// </summary>
    [ForeignKey("ProductId")]
    public virtual ProductRegistry? Product { get; set; }

    /// <summary>
    /// Foreign key to the BusinessCustomer.
    /// </summary>
    [ForeignKey("CustomerId")]
    public virtual BusinessCustomer? Customer { get; set; }

    /// <summary>
    /// Foreign key to the Tenant.
    /// </summary>
    [ForeignKey("TenantId")]
    public virtual Tenant? Tenant { get; set; }
}