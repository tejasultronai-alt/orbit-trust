using Microsoft.EntityFrameworkCore;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Infrastructure;

/// <summary>
/// OrbitTrustDbContext — Entity Framework Core database context for Orbit Trust.
/// All mutable entities have tenantId and productCode scoping. Audit events are append-only.
/// </summary>
public class OrbitTrustDbContext : DbContext
{
    /// <summary>
    /// Default constructor (for EF Designer, etc.)
    /// </summary>
    public OrbitTrustDbContext()
    {
    }

    /// <summary>
    /// Constructor with options
    /// <param name="options">DbContext options</param>
    /// </summary>
    public OrbitTrustDbContext(DbContextOptions<OrbitTrustDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ProductRegistry> ProductRegistry { get; set; }

    public virtual DbSet<Tenant> Tenant { get; set; }

    public virtual DbSet<OperatorProfile> OperatorProfile { get; set; }

    public virtual DbSet<Organization> Organization { get; set; }

    public virtual DbSet<ServiceClient> ServiceClient { get; set; }

    public virtual DbSet<ConsentPurpose> ConsentPurpose { get; set; }

    public virtual DbSet<ConsentNotice> ConsentNotice { get; set; }

    public virtual DbSet<ConsentRecord> ConsentRecord { get; set; }

    public virtual DbSet<ConsentEvent> ConsentEvent { get; set; }

    public virtual DbSet<ConsentWithdrawal> ConsentWithdrawal { get; set; }

    public virtual DbSet<PrivacyRequest> PrivacyRequest { get; set; }

    public virtual DbSet<DataInventory> DataInventory { get; set; }

    public virtual DbSet<DataProcessor> DataProcessor { get; set; }

    public virtual DbSet<RetentionPolicy> RetentionPolicy { get; set; }

    public virtual DbSet<Role> Role { get; set; }

    public virtual DbSet<Permission> Permission { get; set; }

    public virtual DbSet<UserIdentity> UserIdentity { get; set; }

    public virtual DbSet<ApiClientCredential> ApiClientCredential { get; set; }

    public virtual DbSet<SecurityIncident> SecurityIncident { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all entity configurations from the assembly
        ApplyEntityConfigurations(modelBuilder);

        // Global query filters for soft deletion / active status
        modelBuilder.Entity<ProductRegistry>().HasQueryFilter(p => p.IsActive);
        modelBuilder.Entity<Tenant>().HasQueryFilter(t => t.IsActive);
        modelBuilder.Entity<Organization>().HasQueryFilter(o => o.IsActive);
        modelBuilder.Entity<ConsentRecord>().HasQueryFilter(c => c.IsActive);
        modelBuilder.Entity<PrivacyRequest>().HasQueryFilter(p => p.Status != "CANCELLED" && p.Status != "REJECTED");

        // Composite unique constraints
        modelBuilder.Entity<ConsentRecord>()
            .HasIndex(c => new { c.UserId, c.NoticeId, c.ProductCode, c.TenantId })
            .IsUnique()
            .HasFilter("IsActive = 1");

        modelBuilder.Entity<ConsentEvent>()
            .HasIndex(ce => new { ce.ConsentRecordId, ce.EventType, ce.RecordedAt });

        modelBuilder.Entity<PrivacyRequest>()
            .HasIndex(pr => new { pr.RequestId, pr.ProductCode, pr.TenantId })
            .IsUnique();

        modelBuilder.Entity<PrivacyRequest>()
            .HasIndex(pr => new { pr.UserId, pr.ProductCode, pr.TenantId, pr.RequestType });

        modelBuilder.Entity<DataInventory>()
            .HasIndex(di => new { di.ProductId, di.TenantId, di.DataCategory, di.ProcessingPurpose });

        modelBuilder.Entity<RetentionPolicy>()
            .HasIndex(rp => new { rp.ProductId, rp.TenantId, rp.DataCategory })
            .IsUnique();

        modelBuilder.Entity<ConsentNotice>()
            .HasIndex(cn => new { cn.ProductCode, cn.Version, cn.TenantId })
            .IsUnique();

        modelBuilder.Entity<ServiceClient>()
            .HasIndex(sc => new { sc.ClientId, sc.ProductCode });

        modelBuilder.Entity<ApiClientCredential>()
            .HasIndex(ac => new { ac.ClientId, ac.ProductCode });

        // Global unique index on request reference codes
        modelBuilder.Entity<PrivacyRequest>()
            .HasIndex(pr => pr.RequestId)
            .IsUnique();

        // Table configurations (PostgreSQL-specific)
        modelBuilder.Entity<ProductRegistry>().ToTable("product_registry");
        modelBuilder.Entity<Tenant>().ToTable("tenants");
        modelBuilder.Entity<Organization>().ToTable("organizations");
        modelBuilder.Entity<ServiceClient>().ToTable("service_clients");
        modelBuilder.Entity<ConsentPurpose>().ToTable("consent_purposes");
        modelBuilder.Entity<ConsentNotice>().ToTable("consent_notices");
        modelBuilder.Entity<ConsentRecord>().ToTable("consent_records");
        modelBuilder.Entity<ConsentEvent>().ToTable("consent_events");
        modelBuilder.Entity<ConsentWithdrawal>().ToTable("consent_withdrawals");
        modelBuilder.Entity<PrivacyRequest>().ToTable("privacy_requests");
        modelBuilder.Entity<DataInventory>().ToTable("data_inventory");
        modelBuilder.Entity<DataProcessor>().ToTable("data_processors");
        modelBuilder.Entity<RetentionPolicy>().ToTable("retention_policies");
        modelBuilder.Entity<Role>().ToTable("roles");
        modelBuilder.Entity<Permission>().ToTable("permissions");
        modelBuilder.Entity<UserIdentity>().ToTable("user_identities");
        modelBuilder.Entity<ApiClientCredential>().ToTable("api_client_credentials");
        modelBuilder.Entity<SecurityIncident>().ToTable("security_incidents");

        // OperatorProfile — individual proprietor business identity (singleton)
        modelBuilder.Entity<OperatorProfile>()
            .HasKey(op => op.Id);

        modelBuilder.Entity<OperatorProfile>()
            .Property(op => op.ProprietorLegalName)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<OperatorProfile>()
            .Property(op => op.TradeName)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<OperatorProfile>()
            .Property(op => op.BusinessType)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<OperatorProfile>()
            .Property(op => op.BusinessEmail)
            .IsRequired()
            .HasMaxLength(200)
            .HasColumnName("BusinessEmail");

        modelBuilder.Entity<OperatorProfile>()
            .Property(op => op.Country)
            .IsRequired()
            .HasMaxLength(2);

// Singleton operator profile - use the default operator ID directly
        // Guid: C8A8E4F1-B234-4A7D-9C1D-5F8E2A6B9C0D
        modelBuilder.Entity<OperatorProfile>()
            .HasQueryFilter(op => op.Id == new Guid("C8A8E4F1-B234-4A7D-9C1D-5F8E2A6B9C0D"));
    }

    /// <summary>
    /// Applies entity configurations from the assembly.
    /// </summary>
    private void ApplyEntityConfigurations(ModelBuilder modelBuilder)
    {
        // Apply configurations using the IEntityTypeConfiguration pattern
        // Each configuration class implements IEntityTypeConfiguration<T> and is registered separately
        // For now, configurations are applied inline in OnModelCreating above.
        // Future: extract to separate files in the Infrastructure project.
    }
}