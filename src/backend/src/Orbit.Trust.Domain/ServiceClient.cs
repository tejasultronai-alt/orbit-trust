using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// ServiceClient — OAuth 2.0 client credentials for product integrations.
/// </summary>
public class ServiceClient
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Client identifier, e.g., 'munimg-sales/v1'.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string ClientId { get; set; } = string.Empty;

    /// <summary>
    /// Hashed client secret (PBKDF2/Argon2).
    /// </summary>
    [Required]
    [MaxLength(256)]
    public string SecretHash { get; set; } = string.Empty;

    /// <summary>
    /// Comma-separated list of redirect URIs (for authorization code flow).
    /// </summary>
    [MaxLength(500)]
    public string? RedirectUris { get; set; }

    /// <summary>
    /// Client outbound scope(s).
    /// </summary>
    [MaxLength(100)]
    public string? OutboundScope { get; set; }

    /// <summary>
    /// Is this client active?
    /// </summary>
    [DefaultValue(true)]
    public bool IsActive { get; set; }

    /// <summary>
    /// Timestamp when the client was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Timestamp when the client was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Product code this client belongs to.
    /// </summary>
    [MaxLength(50)]
    public string? ProductCode { get; set; }

    /// <summary>
    /// Foreign key to ProductRegistry.
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>
    /// The product this service client belongs to.
    /// </summary>
    [ForeignKey("ProductId")]
    public virtual ProductRegistry? Product { get; set; }
}