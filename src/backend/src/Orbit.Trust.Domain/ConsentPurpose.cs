using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// ConsentPurpose — specific processing purpose (e.g., 'invoice-processing').
/// Scoped to an organization.
/// </summary>
public class ConsentPurpose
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
    /// Purpose name, e.g., 'invoice-processing'.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Human-readable description of the purpose.
    /// </summary>
    [MaxLength(500)]
    public string? Description { get; set; }

    /// <summary>
    /// Is this purpose active?
    /// </summary>
    [DefaultValue(true)]
    public bool IsActive { get; set; }

    /// <summary>
    /// Lawful basis, e.g., 'consent', 'legitimate-interest', 'legal-obligation'.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string LawfulBasis { get; set; } = string.Empty;

    /// <summary>
    /// Is this purpose based on consent?
    /// </summary>
    [DefaultValue(true)]
    public bool IsConsent { get; set; }

    /// <summary>
    /// Timestamp when the purpose was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Timestamp when the purpose was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Navigation property to Organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// Consent records under this purpose.
    /// </summary>
    public virtual ICollection<ConsentRecord> ConsentRecords { get; set; } = new List<ConsentRecord>();
}