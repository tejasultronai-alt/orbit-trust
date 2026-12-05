using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// EvidenceExport — tracks compliance evidence exports with SHA-256 manifests.
/// Supports time-limited storage, creator/approver tracking, and audit trail.
/// Scoped to an organization.
/// </summary>
public class EvidenceExport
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
    /// Unique export reference.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string ExportId { get; set; } = string.Empty;

    /// <summary>
    /// Foreign key to GovernmentRequest (if export is for government request).
    /// </summary>
    public Guid? GovernmentRequestId { get; set; }

    /// <summary>
    /// Foreign key to ComplianceEvidence (if export is for compliance evidence).
    /// </summary>
    public Guid? ComplianceEvidenceId { get; set; }

    /// <summary>
    /// Export type: GOVERNMENT_REQUEST, COMPLIANCE_AUDIT, DATA_PRINCIPAL_REQUEST, INTERNAL_REVIEW.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string ExportType { get; set; } = string.Empty;

    /// <summary>
    /// Format of exported data: JSON, CSV, PDF, XML.
    /// </summary>
    [Required]
    [MaxLength(10)]
    public string Format { get; set; } = "JSON";

    /// <summary>
    /// Scope of export (description of what data is included).
    /// </summary>
    [MaxLength(1000)]
    public string? Scope { get; set; }

    /// <summary>
    /// SHA-256 manifest of all exported files (JSON array of file:hash pairs).
    /// </summary>
    [Required]
    [Column(TypeName = "text")]
    public string Manifest { get; set; } = string.Empty;

    /// <summary>
    /// Total size of export in bytes.
    /// </summary>
    public long SizeBytes { get; set; }

    /// <summary>
    /// Number of records exported.
    /// </summary>
    public int RecordCount { get; set; }

    /// <summary>
    /// Storage location (encrypted blob storage path, filesystem path, etc.).
    /// </summary>
    [MaxLength(500)]
    public string? StorageLocation { get; set; }

    /// <summary>
    /// Encryption algorithm used (e.g., AES-256-GCM).
    /// </summary>
    [MaxLength(50)]
    public string? EncryptionAlgorithm { get; set; }

    /// <summary>
    /// Encryption key reference (key vault key ID, not the key itself).
    /// </summary>
    [MaxLength(200)]
    public string? EncryptionKeyRef { get; set; }

    /// <summary>
    /// Export creator (operator ID).
    /// </summary>
    public Guid CreatedBy { get; set; }

    /// <summary>
    /// Export approver (operator ID) — required for sensitive exports.
    /// </summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>
    /// Approval timestamp.
    /// </summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>
    /// Approval status: PENDING, APPROVED, REJECTED, EXPIRED.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string ApprovalStatus { get; set; } = "PENDING";

    /// <summary>
    /// Export creation timestamp.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Export expiry timestamp (for time-limited storage).
    /// </summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>
    /// Download count.
    /// </summary>
    public int DownloadCount { get; set; }

    /// <summary>
    /// Last download timestamp.
    /// </summary>
    public DateTime? LastDownloadedAt { get; set; }

    /// <summary>
    /// Whether export has been purged after expiry.
    /// </summary>
    public bool IsPurged { get; set; }

    /// <summary>
    /// Purge timestamp.
    /// </summary>
    public DateTime? PurgedAt { get; set; }

    /// <summary>
    /// Correlation ID for tracing.
    /// </summary>
    [MaxLength(100)]
    public string? CorrelationId { get; set; }

    /// <summary>
    /// Navigation property to Organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// Navigation property to GovernmentRequest.
    /// </summary>
    [ForeignKey("GovernmentRequestId")]
    public virtual GovernmentRequest? GovernmentRequest { get; set; }

    /// <summary>
    /// Navigation property to ComplianceEvidence.
    /// </summary>
    [ForeignKey("ComplianceEvidenceId")]
    public virtual ComplianceEvidence? ComplianceEvidence { get; set; }
}