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
    }
}