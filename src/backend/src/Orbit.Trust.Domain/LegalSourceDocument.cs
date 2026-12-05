using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// LegalSourceDocument — stores official legal documents (Acts, Rules, Notifications, Guidelines)
/// for reference and verification.
/// </summary>
public class LegalSourceDocument
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Foreign key to JurisdictionRegistry.
    /// </summary>
    [Required]
    public Guid JurisdictionId { get; set; }

    /// <summary>
    /// Foreign key to LegalFrameworkRegistry (optional).
    /// </summary>
    public Guid? LegalFrameworkId { get; set; }

    /// <summary>
    /// Document type: 'act', 'rule', 'notification', 'guideline', 'circular', 'corrigendum', 'amendment'.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string DocumentType { get; set; } = string.Empty;

    /// <summary>
    /// Document reference/number (e.g., 'G.S.R. 846(E)', 'G.S.R. 843(E)', 'Act 26 of 2023').
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Reference { get; set; } = string.Empty;

    /// <summary>
    /// Document title.
    /// </summary>
    [Required]
    [MaxLength(500)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Publication date.
    /// </summary>
    public DateTime PublicationDate { get; set; }

    /// <summary>
    /// Effective date (when the document takes legal effect).
    /// </summary>
    public DateTime? EffectiveDate { get; set; }

    /// <summary>
    /// Official Gazette/Journal URL.
    /// </summary>
    [MaxLength(500)]
    public string? GazetteUrl { get; set; }

    /// <summary>
    /// Official source URL (MeitY, Official Gazette, etc.).
    /// </summary>
    [MaxLength(500)]
    public string? SourceUrl { get; set; }

    /// <summary>
    /// Local file path or blob storage reference for the document.
    /// </summary>
    [MaxLength(500)]
    public string? FilePath { get; set; }

    /// <summary>
    /// SHA-256 hash of the document for integrity verification.
    /// </summary>
    [MaxLength(64)]
    public string? Sha256Hash { get; set; }

    /// <summary>
    /// Document language (ISO 639-1).
    /// </summary>
    [MaxLength(10)]
    public string Language { get; set; } = "en";

    /// <summary>
    /// Summary/abstract of the document.
    /// </summary>
    [MaxLength(2000)]
    public string? Summary { get; set; }

    /// <summary>
    /// Whether this document has been verified against the official source.
    /// </summary>
    public bool IsVerified { get; set; } = false;

    /// <summary>
    /// Date of verification.
    /// </summary>
    public DateTime? VerifiedAt { get; set; }

    /// <summary>
    /// Who verified the document.
    /// </summary>
    public Guid? VerifiedBy { get; set; }

    /// <summary>
    /// Creation timestamp.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last update timestamp.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Navigation: The jurisdiction this document belongs to.
    /// </summary>
    [ForeignKey("JurisdictionId")]
    public virtual JurisdictionRegistry? Jurisdiction { get; set; }

    /// <summary>
    /// Navigation: The legal framework this document belongs to (optional).
    /// </summary>
    [ForeignKey("LegalFrameworkId")]
    public virtual LegalFrameworkRegistry? LegalFramework { get; set; }
}