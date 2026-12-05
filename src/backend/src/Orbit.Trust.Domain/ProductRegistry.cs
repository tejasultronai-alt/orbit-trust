using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// ProductRegistry — global, cross-tenant product/service identifier.
/// Each ORBIT product is registered once with a unique code and domain metadata.
/// </summary>
public class ProductRegistry
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Product code, e.g., 'orbit-insta', 'orbit-relay', 'munimg', 'orbit-smarprint'.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Product display name.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Product description / domain focus.
    /// </summary>
    [MaxLength(200)]
    public string? Description { get; set; }

    /// <summary>
    /// Product type classification.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// Product domain (e.g., 'social', 'messaging', 'finance', 'printing').
    /// </summary>
    [MaxLength(50)]
    public string? ProductDomain { get; set; }

    /// <summary>
    /// Indicates whether the product is active and visible in the registry.
    /// </summary>
    [DefaultValue(true)]
    public bool IsActive { get; set; }

    /// <summary>
    /// Timestamp when the product was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Timestamp when the product was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Owner operator ID — links to the individual proprietor's OperatorProfile.
    /// </summary>
    public Guid OwnerId { get; set; }

    /// <summary>
    /// Data storage location description (e.g., 'PostgreSQL schema', 'D1 database', 'Cloud storage').
    /// </summary>
    [MaxLength(200)]
    public string? DataStorageLocation { get; set; }

    /// <summary>
    /// Current privacy notice version active for this product.
    /// </summary>
    [MaxLength(20)]
    public string? PrivacyNoticeVersion { get; set; }

    /// <summary>
    /// Integration status with ORBIT TRUST compliance engine.
    /// </summary>
    [MaxLength(20)]
    public string IntegrationStatus { get; set; } = "pending";

    /// <summary>
    /// Legal role for this product's processing activities: 'data_fiduciary', 'data_processor', 'shared_fiduciary'.
    /// </summary>
    [MaxLength(30)]
    public string LegalRole { get; set; } = "data_fiduciary";

    /// <summary>
    /// Default retention period for the product's personal data.
    /// </summary>
    [MaxLength(50)]
    public string DefaultRetentionPeriod { get; set; } = "dependent on processing purpose";

    /// <summary>
    /// Whether product-specific DPDP compliance is configured.
    /// </summary>
    [MaxLength(10)]
    public string DpdpComplianceStatus { get; set; } = "not_assessed";
}