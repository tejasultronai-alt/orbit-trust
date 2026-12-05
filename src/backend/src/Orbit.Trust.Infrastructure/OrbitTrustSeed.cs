using Microsoft.EntityFrameworkCore;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Infrastructure;

/// <summary>
/// Seed data for ORbit Trust database.
/// </summary>
public static class OrbitTrustSeed
{
    /// <summary>
    /// Seeds the database with initial data if empty.
    /// </summary>
    public static async Task SeedAsync(OrbitTrustDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        // Seed products if none exist
        if (!context.ProductRegistry.Any())
        {
            var products = new[]
            {
                new ProductRegistry
                {
                    Id = Guid.NewGuid(),
                    Code = "ORBIT",
                    Name = "Orbit Core Service",
                    ProductType = "core",
                    ProductDomain = "infrastructure",
                    Description = "Core Orbit service product",
                    IsActive = true,
                    DataStorageLocation = "PostgreSQL/orbit_trust",
                    PrivacyNoticeVersion = "1.0",
                    OwnerId = Guid.Parse("C8A8E4F1-B234-4A7D-9C1D-5F8E2A6B9C0D"),
                    IntegrationStatus = "compliant",
                    LegalRole = "data_fiduciary",
                    DefaultRetentionPeriod = "dependent on processing purpose",
                    DpdpComplianceStatus = "not_assessed"
                },
                new ProductRegistry
                {
                    Id = Guid.NewGuid(),
                    Code = "INSTA",
                    Name = "ORBIT INSTA",
                    ProductType = "social",
                    ProductDomain = "social-media",
                    Description = "ORBIT INSTA website integration",
                    IsActive = true,
                    DataStorageLocation = "PostgreSQL/orbit_trust + D1",
                    PrivacyNoticeVersion = "1.0",
                    OwnerId = Guid.Parse("C8A8E4F1-B234-4A7D-9C1D-5F8E2A6B9C0D"),
                    IntegrationStatus = "compliant",
                    LegalRole = "data_fiduciary",
                    DefaultRetentionPeriod = "dependent on processing purpose",
                    DpdpComplianceStatus = "not_assessed"
                },
                new ProductRegistry
                {
                    Id = Guid.NewGuid(),
                    Code = "RELAY",
                    Name = "ORBIT RELAY",
                    ProductType = "messaging",
                    ProductDomain = "message-routing",
                    Description = "ORBIT RELAY message routing service",
                    IsActive = true,
                    DataStorageLocation = "PostgreSQL/orbit_trust",
                    PrivacyNoticeVersion = "1.0",
                    OwnerId = Guid.Parse("C8A8E4F1-B234-4A7D-9C1D-5F8E2A6B9C0D"),
                    IntegrationStatus = "compliant",
                    LegalRole = "data_fiduciary",
                    DefaultRetentionPeriod = "dependent on processing purpose",
                    DpdpComplianceStatus = "not_assessed"
                },
                new ProductRegistry
                {
                    Id = Guid.NewGuid(),
                    Code = "SMARTPRINT",
                    Name = "ORBIT SMARTPRINT",
                    ProductType = "printing",
                    ProductDomain = "printing-services",
                    Description = "ORBIT SMARTPRINT printing services",
                    IsActive = true,
                    DataStorageLocation = "PostgreSQL/orbit_trust",
                    PrivacyNoticeVersion = "1.0",
                    OwnerId = Guid.Parse("C8A8E4F1-B234-4A7D-9C1D-5F8E2A6B9C0D"),
                    IntegrationStatus = "compliant",
                    LegalRole = "data_fiduciary",
                    DefaultRetentionPeriod = "dependent on processing purpose",
                    DpdpComplianceStatus = "not_assessed"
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
                new Role { Id = Guid.NewGuid(), Name = "Admin", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Role { Id = Guid.NewGuid(), Name = "User", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Role { Id = Guid.NewGuid(), Name = "Client", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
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
                new Permission { Code = "consent.read", Name = "Read consent", Description = "Read consent records", ResourceType = "consent", Action = "read", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Permission { Code = "consent.write", Name = "Write consent", Description = "Create/update consent records", ResourceType = "consent", Action = "write", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Permission { Code = "privacy.request", Name = "Privacy request", Description = "Submit privacy requests", ResourceType = "rights-request", Action = "execute", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Permission { Code = "product.manage", Name = "Manage products", Description = "Manage products", ResourceType = "product", Action = "manage", IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };

            foreach (var permission in permissions)
            {
                context.Permission.Add(permission);
            }

            await context.SaveChangesAsync();
        }
    }
}