using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// ApiClientCredential — API client credential (rotated secrets) for service-to-service authentication.
/// Scoped to an organization.
/// </summary>
public class ApiClientCredential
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
    /// Client identifier, matches ServiceClient.ClientId.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string ClientId { get; set; } = string.Empty;

    /// <summary>
    /// Hashed client secret (PBKDF2/Argon2); never stored as plain text.
    /// </summary>
    [Required]
    [MaxLength(256)]
    public string SecretHash { get; set; } = string.Empty;

    /// <summary>
    /// Current rotation version or sequence number.
    /// </summary>
    [DefaultValue(1)]
    public int RotationVersion { get; set; }

    /// <summary>
    /// Is this credential currently active?
    /// </summary>
    [DefaultValue(true)]
    public bool IsActive { get; set; }

    /// <summary>
    /// Timestamp when the credential was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Timestamp when the credential was last rotated.
    /// </summary>
    public DateTime? RotatedAt { get; set; }

    /// <summary>
    /// Timestamp when the credential expires if not rotated.
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// Product code this credential belongs to, e.g., 'product-sales'.
    /// </summary>
    [MaxLength(50)]
    public string? ProductCode { get; set; }

    /// <summary>
    /// Foreign key to ProductRegistry.
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>
    /// Foreign key to Tenant.
    /// </summary>
    public Guid? TenantId { get; set; }

    /// <summary>
    /// Navigation property to Organization.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// The product this credential belongs to.
    /// </summary>
    [ForeignKey("ProductId")]
    public virtual ProductRegistry? Product { get; set; }

    /// <summary>
    /// The tenant this credential belongs to.
    /// </summary>
    [ForeignKey("TenantId")]
    public virtual Tenant? Tenant { get; set; }
}