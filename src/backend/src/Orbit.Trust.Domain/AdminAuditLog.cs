using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// AdminAuditLog — owner and administrative action tracking entity.
/// Supports MFA events, least-privilege access monitoring, export approval records,
/// and sensitive identity/government request information restriction.
/// Government request files are not exposed through public URLs.
/// Encrypted evidence storage is enforced.
/// Scoped to an organization.
/// </summary>
public class AdminAuditLog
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
    /// UTC when the administrative action was performed.
    /// </summary>
    public DateTime ActionTime { get; set; }

    /// <summary>
    /// Type of administrative action: MFA_ENROLL, MFA_VERIFY, PASSWORD_RESET,
    /// EXPORT_APPROVE, EXPORT_REJECT, USER_CREATE, USER_UPDATE, ROLE_UPDATE,
    /// SETTING_CHANGE, SYSTEM_CONFIG, EVIDENCE_ACCESS, EVIDENCE_DOWNLOAD,
    /// GOVERNMENT_REQUEST_APPROVE, GOVERNMENT_REQUEST_REJECT.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string ActionType { get; set; } = string.Empty;

    /// <summary>
    /// Description of the action performed.
    /// </summary>
    [MaxLength(500)]
    public string? ActionDescription { get; set; }

    /// <summary>
    /// The operator profile who performed the action.
    /// </summary>
    public Guid? OperatorId { get; set; }

    /// <summary>
    /// The product the action relates to (if applicable).
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>
    /// The tenant the action relates to (if applicable).
    /// </summary>
    public Guid? TenantId { get; set; }

    /// <summary>
    /// The customer the action relates to (if applicable).
    /// </summary>
    public Guid? CustomerId { get; set; }

    /// <summary>
    /// Success or failure of the action.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "SUCCESS";

    /// <summary>
    /// Correlation ID for tracing across systems.
    /// </summary>
    [MaxLength(100)]
    public string? CorrelationId { get; set; }

    /// <summary>
    /// IP address (hashed) of the operator who performed the action.
    /// Raw IP never stored — SHA-256 hash only.
    /// </summary>
    [MaxLength(64)]
    public string HashedIp { get; set; } = string.Empty;

    /// <summary>
    /// User agent string of the operator.
    /// </summary>
    [MaxLength(500)]
    public string? UserAgent { get; set; }

    /// <summary>
    /// Additional metadata about the action in JSON format.
    /// </summary>
    [Column(TypeName = "json")]
    public string? Metadata { get; set; }

    /// <summary>
    /// Navigation property to Organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// The operator profile who performed the action.
    /// </summary>
    [ForeignKey("OperatorId")]
    public virtual OperatorProfile? Operator { get; set; }

    /// <summary>
    /// The product the action relates to.
    /// </summary>
    [ForeignKey("ProductId")]
    public virtual ProductRegistry? Product { get; set; }

    /// <summary>
    /// The tenant the action relates to.
    /// </summary>
    [ForeignKey("TenantId")]
    public virtual Tenant? Tenant { get; set; }

    /// <summary>
    /// The customer the action relates to.
    /// </summary>
    [ForeignKey("CustomerId")]
    public virtual BusinessCustomer? Customer { get; set; }
}
