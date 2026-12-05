using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// DataPrincipalRequest — central request management module for Data Principal rights.
/// Supported requests: Access, Correction, Completion, Erasure, Grievance,
/// Consent withdrawal, Nomination (where applicable).
/// </summary>
public class DataPrincipalRequest
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Unique request reference code.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string RequestId { get; set; } = string.Empty;

    /// <summary>
    /// The Data Principal (user) identifier.
    /// </summary>
    [MaxLength(100)]
    public string? DataPrincipalId { get; set; }

    /// <summary>
    /// The organization associated with the request.
    /// </summary>
    [Required]
    public Guid OrganizationId { get; set; }

    /// <summary>
    /// The product associated with the request.
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>
    /// The tenant associated with the request.
    /// </summary>
    public Guid? TenantId { get; set; }

    /// <summary>
    /// Request type: Access, Correction, Completion, Erasure, Grievance, ConsentWithdrawal, Nomination.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string RequestType { get; set; } = string.Empty;

    /// <summary>
    /// Specific purpose or scope of the request.
    /// </summary>
    [MaxLength(200)]
    public string? Purpose { get; set; }

    /// <summary>
    /// Status of the request: PENDING, IN_PROGRESS, RESOLVED, REJECTED, CLOSED.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "PENDING";

    /// <summary>
    /// Identity verification method used.
    /// </summary>
    [MaxLength(50)]
    public string? VerificationMethod { get; set; }

    /// <summary>
    /// UTC when the request was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// UTC when the request was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// UTC when the request was resolved/closed.
    /// </summary>
    public DateTime? ResolvedAt { get; set; }

    /// <summary>
    /// Reason for rejection, if applicable.
    /// </summary>
    [MaxLength(500)]
    public string? RejectionReason { get; set; }

    /// <summary>
    /// Summary of the resolution or action taken.
    /// </summary>
    [MaxLength(1000)]
    public string? ResolutionSummary { get; set; }

    /// <summary>
    /// Foreign key to the product that received the request.
    /// </summary>
    [ForeignKey("ProductId")]
    public virtual ProductRegistry? Product { get; set; }

    /// <summary>
    /// Foreign key to the tenant the request relates to.
    /// </summary>
    [ForeignKey("TenantId")]
    public virtual Tenant? Tenant { get; set; }

    /// <summary>
    /// Foreign key to the organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }
}