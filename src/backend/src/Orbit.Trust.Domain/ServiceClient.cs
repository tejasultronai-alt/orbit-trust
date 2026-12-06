using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// ServiceClient — OAuth 2.0 client credentials for product integrations.
/// Scoped to an organization and optionally a product.
/// </summary>
public class ServiceClient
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
    /// Client identifier, e.g., 'service-client/v1'.
    /// Unique within the organization.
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
    /// Foreign key to ProductRegistry (optional - client can be org-level).
    /// </summary>
    public Guid? ProductId { get; set; }

    /// <summary>
    /// Navigation: The organization that owns this client.
    /// </summary>
    [ForeignKey("OrganizationId")]
    public virtual Organization? Organization { get; set; }

    /// <summary>
    /// Navigation: The product this client belongs to (optional).
    /// </summary>
    [ForeignKey("ProductId")]
    public virtual ProductRegistry? Product { get; set; }
}