using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// Organization — an organization (individual developer, sole proprietor, partnership, company, etc.)
/// that owns products, manages tenants, and isolates compliance data.
/// Legal registration fields are optional to support individual developers.
/// </summary>
public class Organization
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Organization name (unique within the system).
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Organization display name.
    /// </summary>
    [MaxLength(200)]
    public string? DisplayName { get; set; }

    /// <summary>
    /// Organization type: individual, sole_proprietorship, partnership, company, nonprofit, government, other.
    /// Optional to support individual developers without formal registration.
    /// </summary>
    [MaxLength(50)]
    public string? LegalType { get; set; }

    /// <summary>
    /// Legal business name (if different from display name).
    /// Optional for individuals.
    /// </summary>
    [MaxLength(200)]
    public string? LegalName { get; set; }

    /// <summary>
    /// Business registration number (e.g., company registration, GSTIN, Udyam).
    /// Optional for individuals.
    /// </summary>
    [MaxLength(100)]
    public string? BusinessRegistrationNumber { get; set; }

    /// <summary>
    /// Tax identification number (e.g., PAN, EIN, VAT).
    /// Optional for individuals.
    /// </summary>
    [MaxLength(50)]
    public string? TaxId { get; set; }

    /// <summary>
    /// Primary contact email for the organization.
    /// </summary>
    [MaxLength(200)]
    [EmailAddress]
    public string? ContactEmail { get; set; }

    /// <summary>
    /// Primary contact phone.
    /// </summary>
    [MaxLength(50)]
    public string? ContactPhone { get; set; }

    /// <summary>
    /// Organization address (JSON or free text).
    /// Optional.
    /// </summary>
    [MaxLength(1000)]
    public string? Address { get; set; }

    /// <summary>
    /// Organization website.
    /// </summary>
    [MaxLength(500)]
    public string? Website { get; set; }

    /// <summary>
    /// Organization logo URL.
    /// </summary>
    [MaxLength(500)]
    public string? LogoUrl { get; set; }

    /// <summary>
    /// Organization status: active, suspended, pending_verification, deleted.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "active";

    /// <summary>
    /// Owner user ID (the user who created/owns this organization).
    /// </summary>
    [Required]
    public Guid OwnerId { get; set; }

    /// <summary>
    /// Timestamp when the organization was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Timestamp when the organization was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Timestamp when the organization was suspended (if applicable).
    /// </summary>
    public DateTime? SuspendedAt { get; set; }

    /// <summary>
    /// Reason for suspension.
    /// </summary>
    [MaxLength(500)]
    public string? SuspensionReason { get; set; }

    /// <summary>
    /// The tenant this organization belongs to (for multi-tenant deployments).
    /// </summary>
    [ForeignKey("TenantId")]
    public virtual Tenant? Tenant { get; set; }

    /// <summary>
    /// Identifier of the tenant this organization belongs to.
    /// </summary>
    public Guid? TenantId { get; set; }

    /// <summary>
    /// Organization-specific settings (JSON).
    /// </summary>
    [Column(TypeName = "jsonb")]
    public string? Settings { get; set; }

    /// <summary>
    /// Navigation: Products owned by this organization.
    /// </summary>
    public virtual ICollection<ProductRegistry> Products { get; set; } = new List<ProductRegistry>();

    /// <summary>
    /// Navigation: Service clients owned by this organization.
    /// </summary>
    public virtual ICollection<ServiceClient> ServiceClients { get; set; } = new List<ServiceClient>();

    /// <summary>
    /// Navigation: Organization memberships.
    /// </summary>
    public virtual ICollection<OrganizationMembership> Memberships { get; set; } = new List<OrganizationMembership>();

    /// <summary>
    /// Navigation: Organization invitations.
    /// </summary>
    public virtual ICollection<OrganizationInvitation> Invitations { get; set; } = new List<OrganizationInvitation>();

    /// <summary>
    /// Navigation: Organization compliance packs.
    /// </summary>
    public virtual ICollection<OrganizationCompliancePack> OrganizationPacks { get; set; } = new List<OrganizationCompliancePack>();
}