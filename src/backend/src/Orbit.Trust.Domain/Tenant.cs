using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// Tenant — tenant/organizational unit boundary.
/// </summary>
public class Tenant
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Tenant name / identifier.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Tenant description or notes.
    /// </summary>
    [MaxLength(500)]
    public string? Description { get; set; }

    /// <summary>
    /// Is this tenant active?
    /// </summary>
    [DefaultValue(true)]
    public bool IsActive { get; set; }

    /// <summary>
    /// Timestamp when the tenant was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Timestamp when the tenant was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Organizations within this tenant.
    /// </summary>
    public virtual ICollection<Organization> Organizations { get; set; } = new List<Organization>();

    /// <summary>
    /// Consent records for this tenant.
    /// </summary>
    public virtual ICollection<ConsentRecord> ConsentRecords { get; set; } = new List<ConsentRecord>();

    /// <summary>
    /// Privacy requests for this tenant.
    /// </summary>
    public virtual ICollection<PrivacyRequest> PrivacyRequests { get; set; } = new List<PrivacyRequest>();

    /// <summary>
    /// Data inventory entries for this tenant.
    /// </summary>
    public virtual ICollection<DataInventory> DataInventory { get; set; } = new List<DataInventory>();

    /// <summary>
    /// Processors registered for this tenant.
    /// </summary>
    public virtual ICollection<DataProcessor> DataProcessors { get; set; } = new List<DataProcessor>();

    /// <summary>
    /// Retention policies for this tenant.
    /// </summary>
    public virtual ICollection<RetentionPolicy> RetentionPolicies { get; set; } = new List<RetentionPolicy>();
}