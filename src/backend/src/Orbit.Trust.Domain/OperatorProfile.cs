using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Orbit.Trust.Domain;

/// <summary>
/// OperatorProfile — individual proprietor business identity for ORBIT TRUST.
/// </summary>
public class OperatorProfile
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    /// Legal name of the proprietor (as per official identification).
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string ProprietorLegalName { get; set; } = string.Empty;

    /// <summary>
    /// Approved trade name / operating name for the business.
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string TradeName { get; set; } = string.Empty;

    /// <summary>
    /// Business type classification.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string BusinessType { get; set; } = string.Empty;

    /// <summary>
    /// Registered business address.
    /// </summary>
    [MaxLength(500)]
    public string? BusinessAddress { get; set; }

    /// <summary>
    /// Primary business email contact.
    /// </summary>
    [Required]
    [MaxLength(200)]
    [EmailAddress]
    public string BusinessEmail { get; set; } = string.Empty;

    /// <summary>
    /// Privacy/contact email for data principal grievances.
    /// </summary>
    [MaxLength(200)]
    [EmailAddress]
    public string? PrivacyContactEmail { get; set; }

    /// <summary>
    /// Grievance contact name/email for data principal representations.
    /// </summary>
    [MaxLength(200)]
    public string? GrievanceContact { get; set; }

    /// <summary>
    /// Phone number for business contact.
    /// </summary>
    [MaxLength(50)]
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Country of business registration (ISO 3166-1 alpha-2).
    /// </summary>
    [Required]
    [MaxLength(2)]
    public string Country { get; set; } = "IN";

    /// <summary>
    /// Time zone of business operations.
    /// </summary>
    [MaxLength(50)]
    public string TimeZone { get; set; } = "Asia/Kolkata";

    /// <summary>
    /// Business registration details (e.g., sole proprietorship declaration).
    /// </summary>
    [MaxLength(500)]
    public string? BusinessRegistrationDetails { get; set; }

    /// <summary>
    /// GST (Goods and Services Tax) registration number (optional).
    /// </summary>
    [MaxLength(15)]
    public string? GSTDetails { get; set; }

    /// <summary>
    /// Udyam (MSME) registration number (optional).
    /// </summary>
    [MaxLength(50)]
    public string? UdyamDetails { get; set; }

    /// <summary>
    /// Timestamp when the operator profile was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Timestamp when the operator profile was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Ensures the operator profile is a singleton per installation.
    /// </summary>
    public static Guid DefaultId { get; } = Guid.Parse("C8A8E4F1-B234-4A7D-9C1D-5F8E2A6B9C0D");
}