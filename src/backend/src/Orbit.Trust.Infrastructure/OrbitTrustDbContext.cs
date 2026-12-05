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

    #region DbSets — Core

    public virtual DbSet<ProductRegistry> ProductRegistry { get; set; }

    public virtual DbSet<Tenant> Tenant { get; set; }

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

    #endregion

    #region DbSets — Phase 9 DPDP Compliance

    public virtual DbSet<OperatorProfile> OperatorProfile { get; set; }

    public virtual DbSet<ProcessingActivity> ProcessingActivity { get; set; }

    public virtual DbSet<PrivacyNoticeRegistry> PrivacyNoticeRegistry { get; set; }

    public virtual DbSet<ConsentLedger> ConsentLedger { get; set; }

    public virtual DbSet<DataPrincipalRequest> DataPrincipalRequest { get; set; }

    public virtual DbSet<BusinessCustomer> BusinessCustomer { get; set; }

    public virtual DbSet<DataProcessingAgreement> DataProcessingAgreement { get; set; }

    public virtual DbSet<SubprocessorRegistry> SubprocessorRegistry { get; set; }

    public virtual DbSet<PersonalDataBreach> PersonalDataBreach { get; set; }

    public virtual DbSet<GovernmentRequest> GovernmentRequest { get; set; }

    public virtual DbSet<EvidenceExport> EvidenceExport { get; set; }

    public virtual DbSet<LegalRequirement> LegalRequirement { get; set; }

    public virtual DbSet<ComplianceEvidence> ComplianceEvidence { get; set; }

    public virtual DbSet<AdminAuditLog> AdminAuditLog { get; set; }

    #endregion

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
        modelBuilder.Entity<ProcessingActivity>().HasQueryFilter(pa => pa.Status == "active");
        modelBuilder.Entity<PrivacyNoticeRegistry>().HasQueryFilter(pn => pn.IsActive);
        modelBuilder.Entity<BusinessCustomer>().HasQueryFilter(bc => bc.IsActive);
        modelBuilder.Entity<DataProcessingAgreement>().HasQueryFilter(dpa => dpa.Status == "ACTIVE");
        modelBuilder.Entity<SubprocessorRegistry>().HasQueryFilter(sr => sr.Status == "ACTIVE");
        modelBuilder.Entity<ComplianceEvidence>().HasQueryFilter(ce => true); // No soft delete

        // Composite unique constraints — Core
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

        // Composite unique constraints — Phase 9
        modelBuilder.Entity<ProcessingActivity>()
            .HasIndex(pa => new { pa.ProductId, pa.Name, pa.OrganizationId })
            .IsUnique();

        modelBuilder.Entity<PrivacyNoticeRegistry>()
            .HasIndex(pn => new { pn.ProductId, pn.Version, pn.Language, pn.TenantId })
            .IsUnique();

        modelBuilder.Entity<ConsentLedger>()
            .HasIndex(cl => new { cl.ProductId, cl.DataPrincipalId, cl.ProcessingActivityId, cl.EventTimestamp });

        modelBuilder.Entity<ConsentLedger>()
            .HasIndex(cl => cl.EntryId)
            .IsUnique();

        modelBuilder.Entity<DataPrincipalRequest>()
            .HasIndex(dpr => dpr.RequestId)
            .IsUnique();

        modelBuilder.Entity<DataPrincipalRequest>()
            .HasIndex(dpr => new { dpr.DataPrincipalId, dpr.ProductId, dpr.RequestType });

        modelBuilder.Entity<BusinessCustomer>()
            .HasIndex(bc => new { bc.LegalName, bc.Country })
            .IsUnique();

        modelBuilder.Entity<DataProcessingAgreement>()
            .HasIndex(dpa => dpa.AgreementId)
            .IsUnique();

        modelBuilder.Entity<DataProcessingAgreement>()
            .HasIndex(dpa => new { dpa.CustomerId, dpa.ProductId });

        modelBuilder.Entity<SubprocessorRegistry>()
            .HasIndex(sr => new { sr.DataProcessingAgreementId, sr.SubprocessorOrganizationId })
            .IsUnique();

        modelBuilder.Entity<PersonalDataBreach>()
            .HasIndex(pdb => pdb.BreachReference)
            .IsUnique();

        modelBuilder.Entity<PersonalDataBreach>()
            .HasIndex(pdb => pdb.SecurityIncidentId);

        modelBuilder.Entity<GovernmentRequest>()
            .HasIndex(gr => gr.RequestId)
            .IsUnique();

        modelBuilder.Entity<GovernmentRequest>()
            .HasIndex(gr => new { gr.ProductId, gr.Status });

        modelBuilder.Entity<EvidenceExport>()
            .HasIndex(ee => ee.ExportId)
            .IsUnique();

        modelBuilder.Entity<EvidenceExport>()
            .HasIndex(ee => new { ee.GovernmentRequestId, ee.ComplianceEvidenceId });

        modelBuilder.Entity<LegalRequirement>()
            .HasIndex(lr => new { lr.ActNumber, lr.RuleSection, lr.EffectiveDate, lr.ProductId });

        modelBuilder.Entity<ComplianceEvidence>()
            .HasIndex(ce => ce.EvidenceId)
            .IsUnique();

        modelBuilder.Entity<ComplianceEvidence>()
            .HasIndex(ce => new { ce.ProductId, ce.TenantId, ce.Status });

        modelBuilder.Entity<AdminAuditLog>()
            .HasIndex(aal => aal.ActionTime);

        modelBuilder.Entity<AdminAuditLog>()
            .HasIndex(aal => new { aal.OperatorId, aal.ActionType });

        // Table configurations (PostgreSQL-specific) — Core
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

        // Table configurations — Phase 9
        modelBuilder.Entity<OperatorProfile>().ToTable("operator_profiles");
        modelBuilder.Entity<ProcessingActivity>().ToTable("processing_activities");
        modelBuilder.Entity<PrivacyNoticeRegistry>().ToTable("privacy_notice_registry");
        modelBuilder.Entity<ConsentLedger>().ToTable("consent_ledger");
        modelBuilder.Entity<DataPrincipalRequest>().ToTable("data_principal_requests");
        modelBuilder.Entity<BusinessCustomer>().ToTable("business_customers");
        modelBuilder.Entity<DataProcessingAgreement>().ToTable("data_processing_agreements");
        modelBuilder.Entity<SubprocessorRegistry>().ToTable("subprocessor_registry");
        modelBuilder.Entity<PersonalDataBreach>().ToTable("personal_data_breaches");
        modelBuilder.Entity<GovernmentRequest>().ToTable("government_requests");
        modelBuilder.Entity<EvidenceExport>().ToTable("evidence_exports");
        modelBuilder.Entity<LegalRequirement>().ToTable("legal_requirements");
        modelBuilder.Entity<ComplianceEvidence>().ToTable("compliance_evidence");
        modelBuilder.Entity<AdminAuditLog>().ToTable("admin_audit_logs");

        // Entity Configurations — Core
        ConfigureOperatorProfile(modelBuilder);
        ConfigureProcessingActivity(modelBuilder);
        ConfigurePrivacyNoticeRegistry(modelBuilder);
        ConfigureConsentLedger(modelBuilder);
        ConfigureDataPrincipalRequest(modelBuilder);
        ConfigureBusinessCustomer(modelBuilder);
        ConfigureDataProcessingAgreement(modelBuilder);
        ConfigureSubprocessorRegistry(modelBuilder);
        ConfigurePersonalDataBreach(modelBuilder);
        ConfigureGovernmentRequest(modelBuilder);
        ConfigureEvidenceExport(modelBuilder);
        ConfigureLegalRequirement(modelBuilder);
        ConfigureComplianceEvidence(modelBuilder);
        ConfigureAdminAuditLog(modelBuilder);
    }

    #region Entity Configurations — Phase 9

    private static void ConfigureOperatorProfile(ModelBuilder modelBuilder)
    {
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

    private static void ConfigureProcessingActivity(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProcessingActivity>()
            .HasKey(pa => pa.Id);

        modelBuilder.Entity<ProcessingActivity>()
            .Property(pa => pa.Name)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<ProcessingActivity>()
            .Property(pa => pa.LegalRole)
            .IsRequired()
            .HasMaxLength(30);

        modelBuilder.Entity<ProcessingActivity>()
            .Property(pa => pa.LegalBasis)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<ProcessingActivity>()
            .Property(pa => pa.Purpose)
            .IsRequired()
            .HasMaxLength(500);

        modelBuilder.Entity<ProcessingActivity>()
            .Property(pa => pa.Status)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue("active");

        modelBuilder.Entity<ProcessingActivity>()
            .HasOne(pa => pa.Product)
            .WithMany()
            .HasForeignKey(pa => pa.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProcessingActivity>()
            .HasOne(pa => pa.Tenant)
            .WithMany()
            .HasForeignKey(pa => pa.TenantId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<ProcessingActivity>()
            .HasOne(pa => pa.Organization)
            .WithMany()
            .HasForeignKey(pa => pa.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigurePrivacyNoticeRegistry(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PrivacyNoticeRegistry>()
            .HasKey(pn => pn.Id);

        modelBuilder.Entity<PrivacyNoticeRegistry>()
            .Property(pn => pn.Version)
            .IsRequired()
            .HasMaxLength(20);

        modelBuilder.Entity<PrivacyNoticeRegistry>()
            .Property(pn => pn.Language)
            .IsRequired()
            .HasMaxLength(10);

        modelBuilder.Entity<PrivacyNoticeRegistry>()
            .Property(pn => pn.Title)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<PrivacyNoticeRegistry>()
            .Property(pn => pn.Content)
            .IsRequired();

        modelBuilder.Entity<PrivacyNoticeRegistry>()
            .Property(pn => pn.IsActive)
            .HasDefaultValue(true);

        modelBuilder.Entity<PrivacyNoticeRegistry>()
            .HasOne(pn => pn.Product)
            .WithMany()
            .HasForeignKey(pn => pn.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PrivacyNoticeRegistry>()
            .HasOne(pn => pn.Tenant)
            .WithMany()
            .HasForeignKey(pn => pn.TenantId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureConsentLedger(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ConsentLedger>()
            .HasKey(cl => cl.Id);

        modelBuilder.Entity<ConsentLedger>()
            .Property(cl => cl.EntryId)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<ConsentLedger>()
            .Property(cl => cl.DataPrincipalId)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<ConsentLedger>()
            .Property(cl => cl.EventType)
            .IsRequired()
            .HasMaxLength(20);

        modelBuilder.Entity<ConsentLedger>()
            .Property(cl => cl.ConsentStatus)
            .IsRequired()
            .HasMaxLength(20);

        modelBuilder.Entity<ConsentLedger>()
            .HasOne(cl => cl.Product)
            .WithMany()
            .HasForeignKey(cl => cl.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ConsentLedger>()
            .HasOne(cl => cl.Tenant)
            .WithMany()
            .HasForeignKey(cl => cl.TenantId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<ConsentLedger>()
            .HasOne(cl => cl.Organization)
            .WithMany()
            .HasForeignKey(cl => cl.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ConsentLedger>()
            .HasOne(cl => cl.Notice)
            .WithMany()
            .HasForeignKey(cl => cl.NoticeId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<ConsentLedger>()
            .HasOne(cl => cl.ProcessingActivity)
            .WithMany()
            .HasForeignKey(cl => cl.ProcessingActivityId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureDataPrincipalRequest(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DataPrincipalRequest>()
            .HasKey(dpr => dpr.Id);

        modelBuilder.Entity<DataPrincipalRequest>()
            .Property(dpr => dpr.RequestId)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<DataPrincipalRequest>()
            .Property(dpr => dpr.RequestType)
            .IsRequired()
            .HasMaxLength(30);

        modelBuilder.Entity<DataPrincipalRequest>()
            .Property(dpr => dpr.Status)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue("PENDING");

        modelBuilder.Entity<DataPrincipalRequest>()
            .HasOne(dpr => dpr.Product)
            .WithMany()
            .HasForeignKey(dpr => dpr.ProductId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<DataPrincipalRequest>()
            .HasOne(dpr => dpr.Tenant)
            .WithMany()
            .HasForeignKey(dpr => dpr.TenantId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureBusinessCustomer(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BusinessCustomer>()
            .HasKey(bc => bc.Id);

        modelBuilder.Entity<BusinessCustomer>()
            .Property(bc => bc.LegalName)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<BusinessCustomer>()
            .Property(bc => bc.Country)
            .IsRequired()
            .HasMaxLength(2);

        modelBuilder.Entity<BusinessCustomer>()
            .Property(bc => bc.IsActive)
            .HasDefaultValue(true);
    }

    private static void ConfigureDataProcessingAgreement(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DataProcessingAgreement>()
            .HasKey(dpa => dpa.Id);

        modelBuilder.Entity<DataProcessingAgreement>()
            .Property(dpa => dpa.AgreementId)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<DataProcessingAgreement>()
            .Property(dpa => dpa.OrbitRole)
            .IsRequired()
            .HasMaxLength(30);

        modelBuilder.Entity<DataProcessingAgreement>()
            .Property(dpa => dpa.CustomerRole)
            .IsRequired()
            .HasMaxLength(30);

        modelBuilder.Entity<DataProcessingAgreement>()
            .Property(dpa => dpa.Status)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue("ACTIVE");

        modelBuilder.Entity<DataProcessingAgreement>()
            .HasOne(dpa => dpa.Customer)
            .WithMany()
            .HasForeignKey(dpa => dpa.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<DataProcessingAgreement>()
            .HasOne(dpa => dpa.Product)
            .WithMany()
            .HasForeignKey(dpa => dpa.ProductId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<DataProcessingAgreement>()
            .HasOne(dpa => dpa.Tenant)
            .WithMany()
            .HasForeignKey(dpa => dpa.TenantId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureSubprocessorRegistry(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SubprocessorRegistry>()
            .HasKey(sr => sr.Id);

        modelBuilder.Entity<SubprocessorRegistry>()
            .Property(sr => sr.Name)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<SubprocessorRegistry>()
            .Property(sr => sr.Status)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue("ACTIVE");

        modelBuilder.Entity<SubprocessorRegistry>()
            .HasOne(sr => sr.DataProcessingAgreement)
            .WithMany()
            .HasForeignKey(sr => sr.DataProcessingAgreementId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SubprocessorRegistry>()
            .HasOne(sr => sr.SubprocessorOrganization)
            .WithMany()
            .HasForeignKey(sr => sr.SubprocessorOrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigurePersonalDataBreach(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PersonalDataBreach>()
            .HasKey(pdb => pdb.Id);

        modelBuilder.Entity<PersonalDataBreach>()
            .Property(pdb => pdb.BreachReference)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<PersonalDataBreach>()
            .Property(pdb => pdb.BreachType)
            .IsRequired()
            .HasMaxLength(30);

        modelBuilder.Entity<PersonalDataBreach>()
            .Property(pdb => pdb.Status)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue("IDENTIFIED");

        modelBuilder.Entity<PersonalDataBreach>()
            .HasOne(pdb => pdb.SecurityIncident)
            .WithMany()
            .HasForeignKey(pdb => pdb.SecurityIncidentId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureGovernmentRequest(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GovernmentRequest>()
            .HasKey(gr => gr.Id);

        modelBuilder.Entity<GovernmentRequest>()
            .Property(gr => gr.RequestId)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<GovernmentRequest>()
            .Property(gr => gr.ApplicableProvision)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<GovernmentRequest>()
            .Property(gr => gr.Status)
            .IsRequired()
            .HasMaxLength(30)
            .HasDefaultValue("PENDING_REVIEW");

        modelBuilder.Entity<GovernmentRequest>()
            .Property(gr => gr.DisclosureMethod)
            .IsRequired()
            .HasMaxLength(30)
            .HasDefaultValue("none");

        modelBuilder.Entity<GovernmentRequest>()
            .HasOne(gr => gr.Product)
            .WithMany()
            .HasForeignKey(gr => gr.ProductId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<GovernmentRequest>()
            .HasOne(gr => gr.Tenant)
            .WithMany()
            .HasForeignKey(gr => gr.TenantId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<GovernmentRequest>()
            .HasOne(gr => gr.Operator)
            .WithMany()
            .HasForeignKey(gr => gr.OperatorId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureEvidenceExport(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EvidenceExport>()
            .HasKey(ee => ee.Id);

        modelBuilder.Entity<EvidenceExport>()
            .Property(ee => ee.ExportId)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<EvidenceExport>()
            .Property(ee => ee.ExportType)
            .IsRequired()
            .HasMaxLength(30);

        modelBuilder.Entity<EvidenceExport>()
            .Property(ee => ee.Format)
            .IsRequired()
            .HasMaxLength(10);

        modelBuilder.Entity<EvidenceExport>()
            .Property(ee => ee.Manifest)
            .IsRequired();

        modelBuilder.Entity<EvidenceExport>()
            .Property(ee => ee.ApprovalStatus)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue("PENDING");

        modelBuilder.Entity<EvidenceExport>()
            .HasOne(ee => ee.GovernmentRequest)
            .WithMany()
            .HasForeignKey(ee => ee.GovernmentRequestId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<EvidenceExport>()
            .HasOne(ee => ee.ComplianceEvidence)
            .WithMany()
            .HasForeignKey(ee => ee.ComplianceEvidenceId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureLegalRequirement(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LegalRequirement>()
            .HasKey(lr => lr.Id);

        modelBuilder.Entity<LegalRequirement>()
            .Property(lr => lr.ActNumber)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<LegalRequirement>()
            .Property(lr => lr.RuleSection)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<LegalRequirement>()
            .Property(lr => lr.GazetteReference)
            .IsRequired()
            .HasMaxLength(300);

        modelBuilder.Entity<LegalRequirement>()
            .Property(lr => lr.SourceUrl)
            .IsRequired()
            .HasMaxLength(500);

        modelBuilder.Entity<LegalRequirement>()
            .Property(lr => lr.ResponsibleRole)
            .HasMaxLength(30);

        modelBuilder.Entity<LegalRequirement>()
            .Property(lr => lr.ReviewStatus)
            .HasMaxLength(30)
            .HasDefaultValue("pending_review");

        modelBuilder.Entity<LegalRequirement>()
            .HasOne(lr => lr.Product)
            .WithMany()
            .HasForeignKey(lr => lr.ProductId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<LegalRequirement>()
            .HasOne(lr => lr.Tenant)
            .WithMany()
            .HasForeignKey(lr => lr.TenantId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureComplianceEvidence(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ComplianceEvidence>()
            .HasKey(ce => ce.Id);

        modelBuilder.Entity<ComplianceEvidence>()
            .Property(ce => ce.EvidenceId)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<ComplianceEvidence>()
            .Property(ce => ce.EvidenceType)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<ComplianceEvidence>()
            .Property(ce => ce.Status)
            .IsRequired()
            .HasMaxLength(30)
            .HasDefaultValue("PENDING_REVIEW");

        modelBuilder.Entity<ComplianceEvidence>()
            .HasOne(ce => ce.Product)
            .WithMany()
            .HasForeignKey(ce => ce.ProductId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<ComplianceEvidence>()
            .HasOne(ce => ce.Tenant)
            .WithMany()
            .HasForeignKey(ce => ce.TenantId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<ComplianceEvidence>()
            .HasOne(ce => ce.Customer)
            .WithMany()
            .HasForeignKey(ce => ce.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<ComplianceEvidence>()
            .HasOne(ce => ce.Operator)
            .WithMany()
            .HasForeignKey(ce => ce.OperatorId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureAdminAuditLog(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AdminAuditLog>()
            .HasKey(aal => aal.Id);

        modelBuilder.Entity<AdminAuditLog>()
            .Property(aal => aal.ActionType)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<AdminAuditLog>()
            .Property(aal => aal.Status)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue("SUCCESS");

        modelBuilder.Entity<AdminAuditLog>()
            .Property(aal => aal.HashedIp)
            .IsRequired()
            .HasMaxLength(64);

        modelBuilder.Entity<AdminAuditLog>()
            .HasOne(aal => aal.Operator)
            .WithMany()
            .HasForeignKey(aal => aal.OperatorId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<AdminAuditLog>()
            .HasOne(aal => aal.Product)
            .WithMany()
            .HasForeignKey(aal => aal.ProductId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<AdminAuditLog>()
            .HasOne(aal => aal.Tenant)
            .WithMany()
            .HasForeignKey(aal => aal.TenantId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<AdminAuditLog>()
            .HasOne(aal => aal.Customer)
            .WithMany()
            .HasForeignKey(aal => aal.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    #endregion

    /// <summary>
    /// Applies entity configurations from the assembly.
    /// </summary>
    private void ApplyEntityConfigurations(ModelBuilder modelBuilder)
    {
        // Configurations are applied inline in OnModelCreating above.
        // Future: extract to separate IEntityTypeConfiguration classes.
    }
}