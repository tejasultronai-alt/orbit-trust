using Microsoft.EntityFrameworkCore;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Infrastructure;

/// <summary>
/// Seed data for ORBIT TRUST database.
/// </summary>
public static class OrbitTrustSeed
{
    /// <summary>
    /// Seeds the database with initial data if empty.
    /// </summary>
    public static async Task SeedAsync(OrbitTrustDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        // Seed default organization if none exists
        Guid defaultOrgId;
        if (!context.Organization.Any())
        {
            var defaultOrg = new Organization
            {
                Id = Guid.NewGuid(),
                Name = "default-org",
                DisplayName = "Default Organization",
                LegalType = "individual",
                Status = "active",
                OwnerId = Guid.Parse("C8A8E4F1-B234-4A7D-9C1D-5F8E2A6B9C0D"),
                ContactEmail = "admin@orbit-trust.local",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Settings = "{}"
            };
            context.Organization.Add(defaultOrg);
            await context.SaveChangesAsync();
            defaultOrgId = defaultOrg.Id;
        }
        else
        {
            defaultOrgId = context.Organization.First(o => o.Name == "default-org").Id;
        }

        // Seed default tenant if none exists
        Guid defaultTenantId;
        if (!context.Tenant.Any())
        {
            var defaultTenant = new Tenant
            {
                Id = Guid.NewGuid(),
                Name = "default",
                Description = "Default tenant",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.Tenant.Add(defaultTenant);
            await context.SaveChangesAsync();
            defaultTenantId = defaultTenant.Id;
        }
        else
        {
            defaultTenantId = context.Tenant.First(t => t.Name == "default").Id;
        }

        // Link organization to tenant if not already linked
        var org = await context.Organization.FindAsync(defaultOrgId);
        if (org.TenantId != defaultTenantId)
        {
            org.TenantId = defaultTenantId;
            org.UpdatedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
        }

        // Seed products if none exist
        if (!context.ProductRegistry.Any())
        {
            var products = new[]
            {
                new ProductRegistry
                {
                    Id = Guid.NewGuid(),
                    OrganizationId = defaultOrgId,
                    Code = "ORBIT",
                    Name = "Orbit Core Service",
                    ProductType = "core",
                    ProductDomain = "infrastructure",
                    Description = "Core Orbit service product",
                    IsActive = true,
                    DataStorageLocation = "PostgreSQL/orbit_trust",
                    PrivacyNoticeVersion = "1.0",
                    IntegrationStatus = "compliant",
                    LegalRole = "data_fiduciary",
                    DefaultRetentionPeriod = "dependent on processing purpose",
                    DpdpComplianceStatus = "not_assessed",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new ProductRegistry
                {
                    Id = Guid.NewGuid(),
                    OrganizationId = defaultOrgId,
                    Code = "INSTA",
                    Name = "ORBIT INSTA",
                    ProductType = "social",
                    ProductDomain = "social-media",
                    Description = "ORBIT INSTA website integration",
                    IsActive = true,
                    DataStorageLocation = "PostgreSQL/orbit_trust + D1",
                    PrivacyNoticeVersion = "1.0",
                    IntegrationStatus = "compliant",
                    LegalRole = "data_fiduciary",
                    DefaultRetentionPeriod = "dependent on processing purpose",
                    DpdpComplianceStatus = "not_assessed",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new ProductRegistry
                {
                    Id = Guid.NewGuid(),
                    OrganizationId = defaultOrgId,
                    Code = "RELAY",
                    Name = "ORBIT RELAY",
                    ProductType = "messaging",
                    ProductDomain = "message-routing",
                    Description = "ORBIT RELAY message routing service",
                    IsActive = true,
                    DataStorageLocation = "PostgreSQL/orbit_trust",
                    PrivacyNoticeVersion = "1.0",
                    IntegrationStatus = "compliant",
                    LegalRole = "data_fiduciary",
                    DefaultRetentionPeriod = "dependent on processing purpose",
                    DpdpComplianceStatus = "not_assessed",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new ProductRegistry
                {
                    Id = Guid.NewGuid(),
                    OrganizationId = defaultOrgId,
                    Code = "SMARTPRINT",
                    Name = "ORBIT SMARTPRINT",
                    ProductType = "printing",
                    ProductDomain = "printing-services",
                    Description = "ORBIT SMARTPRINT printing services",
                    IsActive = true,
                    DataStorageLocation = "PostgreSQL/orbit_trust",
                    PrivacyNoticeVersion = "1.0",
                    IntegrationStatus = "compliant",
                    LegalRole = "data_fiduciary",
                    DefaultRetentionPeriod = "dependent on processing purpose",
                    DpdpComplianceStatus = "not_assessed",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            foreach (var product in products)
            {
                context.ProductRegistry.Add(product);
            }

            await context.SaveChangesAsync();
        }

        // Seed roles if none exist
        if (!context.Role.Any())
        {
            var roles = new[]
            {
                new Role { Id = Guid.NewGuid(), OrganizationId = defaultOrgId, Name = "Admin", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Role { Id = Guid.NewGuid(), OrganizationId = defaultOrgId, Name = "User", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Role { Id = Guid.NewGuid(), OrganizationId = defaultOrgId, Name = "Client", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };

            foreach (var role in roles)
            {
                context.Role.Add(role);
            }

            await context.SaveChangesAsync();
        }

        // Seed permissions if none exist
        if (!context.Permission.Any())
        {
            var permissions = new[]
            {
                new Permission { Id = Guid.NewGuid(), OrganizationId = defaultOrgId, Code = "consent.read", Name = "Read consent", Description = "Read consent records", ResourceType = "consent", Action = "read", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Permission { Id = Guid.NewGuid(), OrganizationId = defaultOrgId, Code = "consent.write", Name = "Write consent", Description = "Create/update consent records", ResourceType = "consent", Action = "write", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Permission { Id = Guid.NewGuid(), OrganizationId = defaultOrgId, Code = "privacy.request", Name = "Privacy request", Description = "Submit privacy requests", ResourceType = "rights-request", Action = "execute", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Permission { Id = Guid.NewGuid(), OrganizationId = defaultOrgId, Code = "product.manage", Name = "Manage products", Description = "Manage products", ResourceType = "product", Action = "manage", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };

            foreach (var permission in permissions)
            {
                context.Permission.Add(permission);
            }

            await context.SaveChangesAsync();
        }

        // Seed operator profile if not exists
        if (!context.OperatorProfile.Any())
        {
            var operatorProfile = new OperatorProfile
            {
                Id = Guid.Parse("C8A8E4F1-B234-4A7D-9C1D-5F8E2A6B9C0D"),
                ProprietorLegalName = "Default Proprietor",
                TradeName = "ORBIT",
                BusinessType = "individual",
                BusinessEmail = "admin@orbit-trust.local",
                Country = "IN",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.OperatorProfile.Add(operatorProfile);
            await context.SaveChangesAsync();
        }

        // Seed India jurisdiction if not exists
        Guid indiaJurisdictionId;
        if (!context.JurisdictionRegistry.Any(j => j.Code == "IN"))
        {
            var india = new JurisdictionRegistry
            {
                Id = Guid.NewGuid(),
                Code = "IN",
                Name = "India",
                Type = "country",
                Alpha3Code = "IND",
                NumericCode = "356",
                OfficialLanguages = "en,hi",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.JurisdictionRegistry.Add(india);
            await context.SaveChangesAsync();
            indiaJurisdictionId = india.Id;
        }
        else
        {
            indiaJurisdictionId = context.JurisdictionRegistry.First(j => j.Code == "IN").Id;
        }

        // Seed DPDP Act 2023 legal framework if not exists
        Guid dpdpFrameworkId;
        if (!context.LegalFrameworkRegistry.Any(lf => lf.Code == "DPDP"))
        {
            var dpdp = new LegalFrameworkRegistry
            {
                Id = Guid.NewGuid(),
                JurisdictionId = indiaJurisdictionId,
                Code = "DPDP",
                Name = "Digital Personal Data Protection Act, 2023",
                Type = "act",
                Citation = "Act 26 of 2023",
                EnactmentDate = new DateTime(2023, 8, 11),
                PublicationDate = new DateTime(2023, 8, 11),
                SourceUrl = "https://www.meity.gov.in/static/uploads/2024/02/Digital-Personal-Data-Protection-Act-2023.pdf",
                Description = "The Digital Personal Data Protection Act, 2023 (DPDP Act) provides for the processing of digital personal data in a manner that recognizes both the right of individuals to protect their personal data and the need to process such personal data for lawful purposes.",
                IsInForce = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.LegalFrameworkRegistry.Add(dpdp);
            await context.SaveChangesAsync();
            dpdpFrameworkId = dpdp.Id;
        }
        else
        {
            dpdpFrameworkId = context.LegalFrameworkRegistry.First(lf => lf.Code == "DPDP").Id;
        }

        // Seed DPDP Rules 2025 legal framework if not exists
        Guid dpdpRulesFrameworkId;
        if (!context.LegalFrameworkRegistry.Any(lf => lf.Code == "DPDP-RULES"))
        {
            var dpdpRules = new LegalFrameworkRegistry
            {
                Id = Guid.NewGuid(),
                JurisdictionId = indiaJurisdictionId,
                Code = "DPDP-RULES",
                Name = "Digital Personal Data Protection Rules, 2025",
                Type = "rule",
                Citation = "G.S.R. 846(E)",
                EnactmentDate = new DateTime(2025, 11, 13),
                PublicationDate = new DateTime(2025, 11, 13),
                SourceUrl = "https://www.meity.gov.in/static/uploads/2025/11/53450e6e5dc0bfa85ebd78686cadad39.pdf",
                Description = "The Digital Personal Data Protection Rules, 2025 provide detailed procedural requirements for implementation of the DPDP Act, 2023.",
                IsInForce = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.LegalFrameworkRegistry.Add(dpdpRules);
            await context.SaveChangesAsync();
            dpdpRulesFrameworkId = dpdpRules.Id;
        }
        else
        {
            dpdpRulesFrameworkId = context.LegalFrameworkRegistry.First(lf => lf.Code == "DPDP-RULES").Id;
        }

        // Seed legal source documents for DPDP Act
        if (!context.LegalSourceDocument.Any(d => d.Reference == "Act 26 of 2023"))
        {
            var dpdpActDoc = new LegalSourceDocument
            {
                Id = Guid.NewGuid(),
                JurisdictionId = indiaJurisdictionId,
                LegalFrameworkId = dpdpFrameworkId,
                DocumentType = "act",
                Reference = "Act 26 of 2023",
                Title = "Digital Personal Data Protection Act, 2023",
                PublicationDate = new DateTime(2023, 8, 11),
                EffectiveDate = new DateTime(2025, 11, 13),
                GazetteUrl = "https://www.meity.gov.in/static/uploads/2024/02/Digital-Personal-Data-Protection-Act-2023.pdf",
                SourceUrl = "https://www.meity.gov.in/static/uploads/2024/02/Digital-Personal-Data-Protection-Act-2023.pdf",
                Language = "en",
                Summary = "The Digital Personal Data Protection Act, 2023 provides for the processing of digital personal data in a manner that recognizes both the right of individuals to protect their personal data and the need to process such personal data for lawful purposes.",
                IsVerified = true,
                VerifiedAt = DateTime.UtcNow,
                VerifiedBy = Guid.Parse("C8A8E4F1-B234-4A7D-9C1D-5F8E2A6B9C0D"),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.LegalSourceDocument.Add(dpdpActDoc);
        }

        // Seed legal source document for DPDP Rules 2025
        if (!context.LegalSourceDocument.Any(d => d.Reference == "G.S.R. 846(E)"))
        {
            var dpdpRulesDoc = new LegalSourceDocument
            {
                Id = Guid.NewGuid(),
                JurisdictionId = indiaJurisdictionId,
                LegalFrameworkId = dpdpRulesFrameworkId,
                DocumentType = "rule",
                Reference = "G.S.R. 846(E)",
                Title = "Digital Personal Data Protection Rules, 2025",
                PublicationDate = new DateTime(2025, 11, 13),
                EffectiveDate = new DateTime(2025, 11, 13),
                GazetteUrl = "https://www.meity.gov.in/static/uploads/2025/11/53450e6e5dc0bfa85ebd78686cadad39.pdf",
                SourceUrl = "https://www.meity.gov.in/static/uploads/2025/11/53450e6e5dc0bfa85ebd78686cadad39.pdf",
                Language = "en",
                Summary = "The Digital Personal Data Protection Rules, 2025 provide detailed procedural requirements for implementation of the DPDP Act, 2023 including consent management, data principal rights, breach notification, and compliance requirements.",
                IsVerified = true,
                VerifiedAt = DateTime.UtcNow,
                VerifiedBy = Guid.Parse("C8A8E4F1-B234-4A7D-9C1D-5F8E2A6B9C0D"),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.LegalSourceDocument.Add(dpdpRulesDoc);
        }

        // Seed legal source document for DPDP Rules 2025 commencement notification
        if (!context.LegalSourceDocument.Any(d => d.Reference == "G.S.R. 843(E)"))
        {
            var dpdpCommencementDoc = new LegalSourceDocument
            {
                Id = Guid.NewGuid(),
                JurisdictionId = indiaJurisdictionId,
                LegalFrameworkId = dpdpRulesFrameworkId,
                DocumentType = "notification",
                Reference = "G.S.R. 843(E)",
                Title = "Commencement Notification for DPDP Rules 2025",
                PublicationDate = new DateTime(2025, 11, 13),
                EffectiveDate = new DateTime(2025, 11, 13),
                GazetteUrl = "https://www.meity.gov.in/static/uploads/2025/11/c56ceae6c383460ca69577428d36828b.pdf",
                SourceUrl = "https://www.meity.gov.in/static/uploads/2025/11/c56ceae6c383460ca69577428d36828b.pdf",
                Language = "en",
                Summary = "Notification specifying the commencement of various provisions of the DPDP Rules, 2025. Rules 1, 2, and 17-21 commenced on 13 November 2025. Section 6(9), Section 27(1)(d), and Rule 4 commence on 13 November 2026. Remaining provisions (Rules 3, 5-16, 22, 23) commence on 13 May 2027.",
                IsVerified = true,
                VerifiedAt = DateTime.UtcNow,
                VerifiedBy = Guid.Parse("C8A8E4F1-B234-4A7D-9C1D-5F8E2A6B9C0D"),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.LegalSourceDocument.Add(dpdpCommencementDoc);
        }

        await context.SaveChangesAsync();

        // Seed legal effective dates for DPDP provisions
        if (!context.LegalEffectiveDate.Any(ed => ed.LegalFrameworkId == dpdpFrameworkId && ed.ProvisionReference == "Rules 1, 2, 17-21"))
        {
            var effectiveDates = new[]
            {
                new LegalEffectiveDate
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpFrameworkId,
                    ProvisionReference = "Rules 1, 2, 17-21",
                    Description = "Preliminary provisions, definitions, and Rules 17-21 (miscellaneous)",
                    CommencementNotification = "G.S.R. 843(E)",
                    GazetteReference = "G.S.R. 843(E) dated 13-11-2025",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2025/11/c56ceae6c383460ca69577428d36828b.pdf",
                    EffectiveDate = new DateTime(2025, 11, 13),
                    IsEffective = true,
                    ApplicabilityCondition = "all_data_fiduciaries",
                    Notes = "Rules 1, 2, 17-21 commenced on 13 November 2025 per G.S.R. 843(E)",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new LegalEffectiveDate
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpFrameworkId,
                    ProvisionReference = "Section 6(9), Section 27(1)(d), Rule 4",
                    Description = "Consent Manager registration, Data Protection Board, and consent notice requirements",
                    CommencementNotification = "G.S.R. 843(E)",
                    GazetteReference = "G.S.R. 843(E) dated 13-11-2025",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2025/11/c56ceae6c383460ca69577428d36828b.pdf",
                    EffectiveDate = new DateTime(2026, 11, 13),
                    IsEffective = false,
                    ApplicabilityCondition = "consent_managers,data_fiduciaries",
                    Notes = "Section 6(9), Section 27(1)(d), and Rule 4 commence on 13 November 2026 per G.S.R. 843(E)",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new LegalEffectiveDate
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpFrameworkId,
                    ProvisionReference = "Rules 3, 5-16, 22, 23",
                    Description = "Remaining procedural rules including consent, data principal rights, breach notification, retention, etc.",
                    CommencementNotification = "G.S.R. 843(E)",
                    GazetteReference = "G.S.R. 843(E) dated 13-11-2025",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2025/11/c56ceae6c383460ca69577428d36828b.pdf",
                    EffectiveDate = new DateTime(2027, 5, 13),
                    IsEffective = false,
                    ApplicabilityCondition = "all_data_fiduciaries",
                    Notes = "Rules 3, 5-16, 22, 23 commence on 13 May 2027 per G.S.R. 843(E)",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            foreach (var ed in effectiveDates)
            {
                context.LegalEffectiveDate.Add(ed);
            }
            await context.SaveChangesAsync();
        }

        // Seed India DPDP Compliance Pack
        if (!context.CompliancePack.Any(cp => cp.Code == "india-dpdp"))
        {
            var indiaDpdpPack = new CompliancePack
            {
                Id = Guid.NewGuid(),
                Code = "india-dpdp",
                Name = "India DPDP Compliance Pack",
                JurisdictionId = indiaJurisdictionId,
                Description = "India Digital Personal Data Protection Act, 2023 and Rules, 2025 compliance pack. Covers consent management, data principal rights, breach notification, retention, government requests, and cross-border transfers per DPDP Act 2023 and Rules 2025.",
                Version = "1.0.0",
                IsEnabled = false,
                IsCorePack = false,
                MinimumOrbitTrustVersion = "1.0.0",
                Maintainer = "ORBIT TRUST Team",
                SourceUrl = "https://github.com/orbit-trust/orbit-trust",
                License = "Apache-2.0",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.CompliancePack.Add(indiaDpdpPack);
            await context.SaveChangesAsync();
        }

        // Enable India DPDP pack for default organization
        var dpdpPack = context.CompliancePack.FirstOrDefault(cp => cp.Code == "india-dpdp");
        if (dpdpPack != null)
        {
            var orgPack = context.OrganizationCompliancePack.FirstOrDefault(ocp => ocp.OrganizationId == defaultOrgId && ocp.CompliancePackId == dpdpPack.Id);
            if (orgPack == null)
            {
                var orgPackNew = new OrganizationCompliancePack
                {
                    Id = Guid.NewGuid(),
                    OrganizationId = defaultOrgId,
                    CompliancePackId = dpdpPack.Id,
                    IsEnabled = true,
                    Configuration = "{}",
                    EnabledBy = Guid.Parse("C8A8E4F1-B234-4A7D-9C1D-5F8E2A6B9C0D"),
                    EnabledAt = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                context.OrganizationCompliancePack.Add(orgPackNew);
                await context.SaveChangesAsync();
            }
        }

        // Seed India DPDP Legal Requirements (key provisions)
        if (!context.LegalRequirement.Any(lr => lr.LegalFrameworkId == dpdpFrameworkId && lr.RequirementCode == "DPDP-S7-1"))
        {
            var dpdpRequirements = new[]
            {
                // Section 7 - Lawful processing
                new LegalRequirement
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpFrameworkId,
                    RequirementCode = "DPDP-S7-1",
                    ActNumber = "Act 26 of 2023",
                    RuleSection = "Section 7(1)",
                    GazetteReference = "Act 26 of 2023 dated 11-08-2023",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2024/02/Digital-Personal-Data-Protection-Act-2023.pdf",
                    PublicationDate = new DateTime(2023, 8, 11),
                    EffectiveDate = new DateTime(2025, 11, 13),
                    ApplicabilityCondition = "all_data_fiduciaries",
                    ResponsibleRole = "data_fiduciary",
                    SoftwareImplementation = "Must implement consent management system with granular consent per purpose",
                    EvidenceRequirement = "Consent records with timestamp, purpose, notice version, and withdrawal capability",
                    ReviewStatus = "pending_review",
                    IsHistorical = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new LegalRequirement
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpFrameworkId,
                    RequirementCode = "DPDP-S7-2",
                    ActNumber = "Act 26 of 2023",
                    RuleSection = "Section 7(2)",
                    GazetteReference = "Act 26 of 2023 dated 11-08-2023",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2024/02/Digital-Personal-Data-Protection-Act-2023.pdf",
                    PublicationDate = new DateTime(2023, 8, 11),
                    EffectiveDate = new DateTime(2025, 11, 13),
                    ApplicabilityCondition = "all_data_fiduciaries",
                    ResponsibleRole = "data_fiduciary",
                    SoftwareImplementation = "Must provide notice at or before data collection with purpose, categories, rights, and contact details",
                    EvidenceRequirement = "Privacy notice version linked to consent records",
                    ReviewStatus = "pending_review",
                    IsHistorical = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                // Section 8 - Consent
                new LegalRequirement
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpFrameworkId,
                    RequirementCode = "DPDP-S8-1",
                    ActNumber = "Act 26 of 2023",
                    RuleSection = "Section 8(1)",
                    GazetteReference = "Act 26 of 2023 dated 11-08-2023",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2024/02/Digital-Personal-Data-Protection-Act-2023.pdf",
                    PublicationDate = new DateTime(2023, 8, 11),
                    EffectiveDate = new DateTime(2025, 11, 13),
                    ApplicabilityCondition = "all_data_fiduciaries",
                    ResponsibleRole = "data_fiduciary",
                    SoftwareImplementation = "Must obtain free, specific, informed, unconditional, and unambiguous consent with clear affirmative action",
                    EvidenceRequirement = "Consent ledger with granular choices, timestamp, IP hash, user agent, and withdrawal capability",
                    ReviewStatus = "pending_review",
                    IsHistorical = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new LegalRequirement
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpFrameworkId,
                    RequirementCode = "DPDP-S8-2",
                    ActNumber = "Act 26 of 2023",
                    RuleSection = "Section 8(2)",
                    GazetteReference = "Act 26 of 2023 dated 11-08-2023",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2024/02/Digital-Personal-Data-Protection-Act-2023.pdf",
                    PublicationDate = new DateTime(2023, 8, 11),
                    EffectiveDate = new DateTime(2025, 11, 13),
                    ApplicabilityCondition = "all_data_fiduciaries",
                    ResponsibleRole = "data_fiduciary",
                    SoftwareImplementation = "Must allow consent withdrawal as easily as it was given, with immediate effect",
                    EvidenceRequirement = "Withdrawal records with timestamp, correlation ID, and cessation of processing",
                    ReviewStatus = "pending_review",
                    IsHistorical = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                // Section 9 - Children's data
                new LegalRequirement
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpFrameworkId,
                    RequirementCode = "DPDP-S9-1",
                    ActNumber = "Act 26 of 2023",
                    RuleSection = "Section 9(1)",
                    GazetteReference = "Act 26 of 2023 dated 11-08-2023",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2024/02/Digital-Personal-Data-Protection-Act-2023.pdf",
                    PublicationDate = new DateTime(2023, 8, 11),
                    EffectiveDate = new DateTime(2025, 11, 13),
                    ApplicabilityCondition = "data_fiduciaries_processing_childrens_data",
                    ResponsibleRole = "data_fiduciary",
                    SoftwareImplementation = "Must obtain verifiable parental consent before processing children's personal data (under 18 years)",
                    EvidenceRequirement = "Parental consent records with verification method and age threshold",
                    ReviewStatus = "pending_review",
                    IsHistorical = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                // Section 10 - Data Principal rights
                new LegalRequirement
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpFrameworkId,
                    RequirementCode = "DPDP-S10-1",
                    ActNumber = "Act 26 of 2023",
                    RuleSection = "Section 10(1)",
                    GazetteReference = "Act 26 of 2023 dated 11-08-2023",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2024/02/Digital-Personal-Data-Protection-Act-2023.pdf",
                    PublicationDate = new DateTime(2023, 8, 11),
                    EffectiveDate = new DateTime(2025, 11, 13),
                    ApplicabilityCondition = "all_data_fiduciaries",
                    ResponsibleRole = "data_fiduciary",
                    SoftwareImplementation = "Must provide mechanism for Data Principal to access, correct, complete, and erase personal data",
                    EvidenceRequirement = "Data Principal request workflow with identity verification, scope validation, and resolution tracking",
                    ReviewStatus = "pending_review",
                    IsHistorical = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new LegalRequirement
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpFrameworkId,
                    RequirementCode = "DPDP-S10-2",
                    ActNumber = "Act 26 of 2023",
                    RuleSection = "Section 10(2)",
                    GazetteReference = "Act 26 of 2023 dated 11-08-2023",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2024/02/Digital-Personal-Data-Protection-Act-2023.pdf",
                    PublicationDate = new DateTime(2023, 8, 11),
                    EffectiveDate = new DateTime(2025, 11, 13),
                    ApplicabilityCondition = "all_data_fiduciaries",
                    ResponsibleRole = "data_fiduciary",
                    SoftwareImplementation = "Must provide mechanism for Data Principal to nominate another individual",
                    EvidenceRequirement = "Nomination records with nominee details and effective date",
                    ReviewStatus = "pending_review",
                    IsHistorical = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                // Section 12 - Data Fiduciary obligations
                new LegalRequirement
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpFrameworkId,
                    RequirementCode = "DPDP-S12-1",
                    ActNumber = "Act 26 of 2023",
                    RuleSection = "Section 12(1)",
                    GazetteReference = "Act 26 of 2023 dated 11-08-2023",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2024/02/Digital-Personal-Data-Protection-Act-2023.pdf",
                    PublicationDate = new DateTime(2023, 8, 11),
                    EffectiveDate = new DateTime(2025, 11, 13),
                    ApplicabilityCondition = "all_data_fiduciaries",
                    ResponsibleRole = "data_fiduciary",
                    SoftwareImplementation = "Must implement appropriate technical and organizational security measures",
                    EvidenceRequirement = "Security incident register with breach notification workflow and evidence export",
                    ReviewStatus = "pending_review",
                    IsHistorical = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new LegalRequirement
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpFrameworkId,
                    RequirementCode = "DPDP-S12-2",
                    ActNumber = "Act 26 of 2023",
                    RuleSection = "Section 12(2)",
                    GazetteReference = "Act 26 of 2023 dated 11-08-2023",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2024/02/Digital-Personal-Data-Protection-Act-2023.pdf",
                    PublicationDate = new DateTime(2023, 8, 11),
                    EffectiveDate = new DateTime(2025, 11, 13),
                    ApplicabilityCondition = "all_data_fiduciaries",
                    ResponsibleRole = "data_fiduciary",
                    SoftwareImplementation = "Must notify Data Protection Board and affected Data Principals of personal data breach within prescribed timeline",
                    EvidenceRequirement = "Breach notification records with Board reference, Data Principal notification proof, and timeline",
                    ReviewStatus = "pending_review",
                    IsHistorical = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                // Section 13 - Data Processor
                new LegalRequirement
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpFrameworkId,
                    RequirementCode = "DPDP-S13-1",
                    ActNumber = "Act 26 of 2023",
                    RuleSection = "Section 13(1)",
                    GazetteReference = "Act 26 of 2023 dated 11-08-2023",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2024/02/Digital-Personal-Data-Protection-Act-2023.pdf",
                    PublicationDate = new DateTime(2023, 8, 11),
                    EffectiveDate = new DateTime(2025, 11, 13),
                    ApplicabilityCondition = "data_fiduciaries_using_processors",
                    ResponsibleRole = "data_fiduciary",
                    SoftwareImplementation = "Must have written contract with Data Processors specifying processing instructions, security obligations, and subprocessor management",
                    EvidenceRequirement = "Data Processing Agreement register with processor details, instructions, and subprocessor register",
                    ReviewStatus = "pending_review",
                    IsHistorical = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                // Section 14 - Cross-border transfers
                new LegalRequirement
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpFrameworkId,
                    RequirementCode = "DPDP-S14-1",
                    ActNumber = "Act 26 of 2023",
                    RuleSection = "Section 14(1)",
                    GazetteReference = "Act 26 of 2023 dated 11-08-2023",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2024/02/Digital-Personal-Data-Protection-Act-2023.pdf",
                    PublicationDate = new DateTime(2023, 8, 11),
                    EffectiveDate = new DateTime(2025, 11, 13),
                    ApplicabilityCondition = "data_fiduciaries_transferring_cross_border",
                    ResponsibleRole = "data_fiduciary",
                    SoftwareImplementation = "Must ensure adequate protection or approved transfer mechanism for cross-border data transfers",
                    EvidenceRequirement = "Transfer records with adequacy decision, SCCs, or BCRs reference",
                    ReviewStatus = "pending_review",
                    IsHistorical = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                // Section 16 - Data Protection Board
                new LegalRequirement
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpFrameworkId,
                    RequirementCode = "DPDP-S16-1",
                    ActNumber = "Act 26 of 2023",
                    RuleSection = "Section 16(1)",
                    GazetteReference = "Act 26 of 2023 dated 11-08-2023",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2024/02/Digital-Personal-Data-Protection-Act-2023.pdf",
                    PublicationDate = new DateTime(2023, 8, 11),
                    EffectiveDate = new DateTime(2025, 11, 13),
                    ApplicabilityCondition = "all_data_fiduciaries",
                    ResponsibleRole = "data_fiduciary",
                    SoftwareImplementation = "Must cooperate with Data Protection Board and comply with directions",
                    EvidenceRequirement = "Government request register with legal verification, approval workflow, and evidence export",
                    ReviewStatus = "pending_review",
                    IsHistorical = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                // Section 17 - Penalties
                new LegalRequirement
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpFrameworkId,
                    RequirementCode = "DPDP-S17-1",
                    ActNumber = "Act 26 of 2023",
                    RuleSection = "Section 17(1)",
                    GazetteReference = "Act 26 of 2023 dated 11-08-2023",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2024/02/Digital-Personal-Data-Protection-Act-2023.pdf",
                    PublicationDate = new DateTime(2023, 8, 11),
                    EffectiveDate = new DateTime(2025, 11, 13),
                    ApplicabilityCondition = "all_data_fiduciaries",
                    ResponsibleRole = "data_fiduciary",
                    SoftwareImplementation = "Must maintain compliance evidence to demonstrate due diligence",
                    EvidenceRequirement = "Compliance evidence dashboard with neutral statuses and audit trail",
                    ReviewStatus = "pending_review",
                    IsHistorical = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                // DPDP Rules 2025 - Rule 4: Consent notice
                new LegalRequirement
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpRulesFrameworkId,
                    RequirementCode = "DPDP-R4-1",
                    ActNumber = "Act 26 of 2023",
                    RuleSection = "Rule 4",
                    GazetteReference = "G.S.R. 846(E) dated 13-11-2025",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2025/11/53450e6e5dc0bfa85ebd78686cadad39.pdf",
                    PublicationDate = new DateTime(2025, 11, 13),
                    EffectiveDate = new DateTime(2026, 11, 13),
                    ApplicabilityCondition = "all_data_fiduciaries",
                    ResponsibleRole = "data_fiduciary",
                    SoftwareImplementation = "Must provide itemized consent notice with purpose, categories, rights, grievance contact, and withdrawal method",
                    EvidenceRequirement = "Versioned privacy notice registry with itemized content and publication history",
                    ReviewStatus = "pending_review",
                    IsHistorical = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                // DPDP Rules 2025 - Rule 5: Consent withdrawal
                new LegalRequirement
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpRulesFrameworkId,
                    RequirementCode = "DPDP-R5-1",
                    ActNumber = "Act 26 of 2023",
                    RuleSection = "Rule 5",
                    GazetteReference = "G.S.R. 846(E) dated 13-11-2025",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2025/11/53450e6e5dc0bfa85ebd78686cadad39.pdf",
                    PublicationDate = new DateTime(2025, 11, 13),
                    EffectiveDate = new DateTime(2027, 5, 13),
                    ApplicabilityCondition = "all_data_fiduciaries",
                    ResponsibleRole = "data_fiduciary",
                    SoftwareImplementation = "Must provide consent withdrawal mechanism as easy as giving consent, with immediate effect",
                    EvidenceRequirement = "Withdrawal records with timestamp and cessation of processing proof",
                    ReviewStatus = "pending_review",
                    IsHistorical = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                // DPDP Rules 2025 - Rule 6: Data Principal rights
                new LegalRequirement
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpRulesFrameworkId,
                    RequirementCode = "DPDP-R6-1",
                    ActNumber = "Act 26 of 2023",
                    RuleSection = "Rule 6",
                    GazetteReference = "G.S.R. 846(E) dated 13-11-2025",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2025/11/53450e6e5dc0bfa85ebd78686cadad39.pdf",
                    PublicationDate = new DateTime(2025, 11, 13),
                    EffectiveDate = new DateTime(2027, 5, 13),
                    ApplicabilityCondition = "all_data_fiduciaries",
                    ResponsibleRole = "data_fiduciary",
                    SoftwareImplementation = "Must provide Data Principal rights mechanism within prescribed timeline with identity verification",
                    EvidenceRequirement = "Data Principal request register with identity verification, resolution, and timeline tracking",
                    ReviewStatus = "pending_review",
                    IsHistorical = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                // DPDP Rules 2025 - Rule 7: Personal data breach
                new LegalRequirement
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpRulesFrameworkId,
                    RequirementCode = "DPDP-R7-1",
                    ActNumber = "Act 26 of 2023",
                    RuleSection = "Rule 7",
                    GazetteReference = "G.S.R. 846(E) dated 13-11-2025",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2025/11/53450e6e5dc0bfa85ebd78686cadad39.pdf",
                    PublicationDate = new DateTime(2025, 11, 13),
                    EffectiveDate = new DateTime(2027, 5, 13),
                    ApplicabilityCondition = "all_data_fiduciaries",
                    ResponsibleRole = "data_fiduciary",
                    SoftwareImplementation = "Must notify Data Protection Board within 72 hours and affected Data Principals without delay",
                    EvidenceRequirement = "Breach notification records with Board reference, Data Principal notification proof, and 72-hour timeline",
                    ReviewStatus = "pending_review",
                    IsHistorical = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                // DPDP Rules 2025 - Rule 8: Retention
                new LegalRequirement
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpRulesFrameworkId,
                    RequirementCode = "DPDP-R8-1",
                    ActNumber = "Act 26 of 2023",
                    RuleSection = "Rule 8",
                    GazetteReference = "G.S.R. 846(E) dated 13-11-2025",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2025/11/53450e6e5dc0bfa85ebd78686cadad39.pdf",
                    PublicationDate = new DateTime(2025, 11, 13),
                    EffectiveDate = new DateTime(2027, 5, 13),
                    ApplicabilityCondition = "all_data_fiduciaries",
                    ResponsibleRole = "data_fiduciary",
                    SoftwareImplementation = "Must erase personal data when purpose is fulfilled unless retention required by law",
                    EvidenceRequirement = "Retention policies with purpose-based periods, legal hold, and erasure audit trail",
                    ReviewStatus = "pending_review",
                    IsHistorical = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                // DPDP Rules 2025 - Rule 10: Government information requests
                new LegalRequirement
                {
                    Id = Guid.NewGuid(),
                    LegalFrameworkId = dpdpRulesFrameworkId,
                    RequirementCode = "DPDP-R10-1",
                    ActNumber = "Act 26 of 2023",
                    RuleSection = "Rule 10",
                    GazetteReference = "G.S.R. 846(E) dated 13-11-2025",
                    SourceUrl = "https://www.meity.gov.in/static/uploads/2025/11/53450e6e5dc0bfa85ebd78686cadad39.pdf",
                    PublicationDate = new DateTime(2025, 11, 13),
                    EffectiveDate = new DateTime(2027, 5, 13),
                    ApplicabilityCondition = "all_data_fiduciaries",
                    ResponsibleRole = "data_fiduciary",
                    SoftwareImplementation = "Must respond to government information requests with legal verification before disclosure",
                    EvidenceRequirement = "Government request register with legal verification, approval workflow, SHA-256 manifest, and disclosure history",
                    ReviewStatus = "pending_review",
                    IsHistorical = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            foreach (var req in dpdpRequirements)
            {
                context.LegalRequirement.Add(req);
            }
            await context.SaveChangesAsync();
        }
    }
}