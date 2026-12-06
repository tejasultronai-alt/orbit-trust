using Microsoft.EntityFrameworkCore;
using Orbit.Trust.Domain;

namespace Orbit.Trust.Infrastructure;

/// <summary>
/// OrbitTrustDbContext — Entity Framework Core database context for Orbit Trust.
/// All mutable entities have organizationId and tenantId scoping. Audit events are append-only.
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

    public virtual DbSet<OrganizationMembership> OrganizationMembership { get; set; }

    public virtual DbSet<OrganizationInvitation> OrganizationInvitation { get; set; }

    public virtual DbSet<OrganizationSettings> OrganizationSettings { get; set; }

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

    public virtual DbSet<UserRole> UserRole { get; set; }

    public virtual DbSet<ApiClientCredential> ApiClientCredential { get; set; }

    public virtual DbSet<SecurityIncident> SecurityIncident { get; set; }

    public virtual DbSet<GrievanceCase> GrievanceCase { get; set; }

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

    #region DbSets — Phase 10 Compliance Pack Architecture

    public virtual DbSet<JurisdictionRegistry> JurisdictionRegistry { get; set; }

    public virtual DbSet<LegalFrameworkRegistry> LegalFrameworkRegistry { get; set; }

    public virtual DbSet<LegalAmendment> LegalAmendment { get; set; }

    public virtual DbSet<LegalSourceDocument> LegalSourceDocument { get; set; }

    public virtual DbSet<LegalEffectiveDate> LegalEffectiveDate { get; set; }

    public virtual DbSet<ComplianceMapping> ComplianceMapping { get; set; }

    public virtual DbSet<ApplicabilityAssessment> ApplicabilityAssessment { get; set; }

    public virtual DbSet<ComplianceEvidenceRequirement> ComplianceEvidenceRequirement { get; set; }

    public virtual DbSet<ComplianceReviewHistory> ComplianceReviewHistory { get; set; }

    public virtual DbSet<CompliancePack> CompliancePack { get; set; }

    public virtual DbSet<OrganizationCompliancePack> OrganizationCompliancePack { get; set; }

    #endregion

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.UseOpenIddict<Guid>();

        // Apply all entity configurations from the assembly
        ApplyEntityConfigurations(modelBuilder);

        // Global query filters for soft deletion / active status
        modelBuilder.Entity<ProductRegistry>().HasQueryFilter(p => p.IsActive);
        modelBuilder.Entity<Tenant>().HasQueryFilter(t => t.IsActive);
        modelBuilder.Entity<Organization>().HasQueryFilter(o => o.Status == "active");
        modelBuilder.Entity<ConsentRecord>().HasQueryFilter(c => c.IsActive);
        modelBuilder.Entity<PrivacyRequest>().HasQueryFilter(p => p.Status != "CANCELLED" && p.Status != "REJECTED");
        modelBuilder.Entity<ProcessingActivity>().HasQueryFilter(pa => pa.Status == "active");
        modelBuilder.Entity<PrivacyNoticeRegistry>().HasQueryFilter(pn => pn.IsActive);
        modelBuilder.Entity<BusinessCustomer>().HasQueryFilter(bc => bc.IsActive);
        modelBuilder.Entity<DataProcessingAgreement>().HasQueryFilter(dpa => dpa.Status == "ACTIVE");
        modelBuilder.Entity<SubprocessorRegistry>().HasQueryFilter(sr => sr.Status == "ACTIVE");
        modelBuilder.Entity<ComplianceEvidence>().HasQueryFilter(ce => true); // No soft delete
        modelBuilder.Entity<DataProcessor>().HasQueryFilter(dp => dp.IsActive);
        modelBuilder.Entity<ConsentNotice>().HasQueryFilter(cn => cn.IsCurrent);
        modelBuilder.Entity<Role>().HasQueryFilter(r => r.IsActive);
        modelBuilder.Entity<Permission>().HasQueryFilter(p => p.IsActive);

        // Composite unique constraints — Core
        modelBuilder.Entity<ConsentRecord>()
            .HasIndex(c => new { c.UserId, c.NoticeId, c.ProductCode, c.TenantId, c.OrganizationId })
            .IsUnique()
            .HasFilter("\"IsActive\" = TRUE");

        modelBuilder.Entity<ConsentEvent>()
            .HasIndex(ce => new { ce.ConsentRecordId, ce.EventType, ce.RecordedAt });

        modelBuilder.Entity<PrivacyRequest>()
            .HasIndex(pr => new { pr.RequestId, pr.ProductCode, pr.TenantId, pr.OrganizationId })
            .IsUnique();

        modelBuilder.Entity<PrivacyRequest>()
            .HasIndex(pr => new { pr.UserId, pr.ProductCode, pr.TenantId, pr.OrganizationId, pr.RequestType });

        modelBuilder.Entity<DataInventory>()
            .HasIndex(di => new { di.ProductId, di.TenantId, di.DataCategory, di.ProcessingPurpose, di.OrganizationId });

        modelBuilder.Entity<RetentionPolicy>()
            .HasIndex(rp => new { rp.ProductId, rp.TenantId, rp.DataCategory, rp.OrganizationId })
            .IsUnique();

        modelBuilder.Entity<ConsentNotice>()
            .HasIndex(cn => new { cn.ProductCode, cn.Version, cn.TenantId, cn.OrganizationId })
            .IsUnique();

        modelBuilder.Entity<ServiceClient>()
            .HasIndex(sc => new { sc.ClientId, sc.OrganizationId })
            .IsUnique();

        modelBuilder.Entity<ApiClientCredential>()
            .HasIndex(ac => new { ac.ClientId, ac.OrganizationId })
            .IsUnique();

        // Global unique index on request reference codes
        modelBuilder.Entity<PrivacyRequest>()
            .HasIndex(pr => pr.RequestId)
            .IsUnique();

        // Composite unique constraints — Phase 9
        modelBuilder.Entity<ProcessingActivity>()
            .HasIndex(pa => new { pa.ProductId, pa.Name, pa.OrganizationId })
            .IsUnique();

        modelBuilder.Entity<PrivacyNoticeRegistry>()
            .HasIndex(pn => new { pn.ProductId, pn.Version, pn.Language, pn.TenantId, pn.OrganizationId })
            .IsUnique();

        modelBuilder.Entity<ConsentLedger>()
            .HasIndex(cl => new { cl.ProductId, cl.DataPrincipalId, cl.ProcessingActivityId, cl.EventTimestamp, cl.OrganizationId });

        modelBuilder.Entity<ConsentLedger>()
            .HasIndex(cl => cl.EntryId)
            .IsUnique();

        modelBuilder.Entity<DataPrincipalRequest>()
            .HasIndex(dpr => dpr.RequestId)
            .IsUnique();

        modelBuilder.Entity<DataPrincipalRequest>()
            .HasIndex(dpr => new { dpr.DataPrincipalId, dpr.ProductId, dpr.RequestType, dpr.OrganizationId });

        modelBuilder.Entity<BusinessCustomer>()
            .HasIndex(bc => new { bc.LegalName, bc.Country, bc.OrganizationId })
            .IsUnique();

        modelBuilder.Entity<DataProcessingAgreement>()
            .HasIndex(dpa => dpa.AgreementId)
            .IsUnique();

        modelBuilder.Entity<DataProcessingAgreement>()
            .HasIndex(dpa => new { dpa.CustomerId, dpa.ProductId, dpa.OrganizationId });

        modelBuilder.Entity<SubprocessorRegistry>()
            .HasIndex(sr => new { sr.DataProcessingAgreementId, sr.SubprocessorOrganizationId, sr.OrganizationId })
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
            .HasIndex(gr => new { gr.ProductId, gr.Status, gr.OrganizationId });

        modelBuilder.Entity<EvidenceExport>()
            .HasIndex(ee => ee.ExportId)
            .IsUnique();

        modelBuilder.Entity<EvidenceExport>()
            .HasIndex(ee => new { ee.GovernmentRequestId, ee.ComplianceEvidenceId, ee.OrganizationId });

        modelBuilder.Entity<LegalRequirement>()
            .HasIndex(lr => new { lr.ActNumber, lr.RuleSection, lr.EffectiveDate, lr.ProductId, lr.OrganizationId });

        modelBuilder.Entity<ComplianceEvidence>()
            .HasIndex(ce => ce.EvidenceId)
            .IsUnique();

        modelBuilder.Entity<ComplianceEvidence>()
            .HasIndex(ce => new { ce.ProductId, ce.TenantId, ce.Status, ce.OrganizationId });

        modelBuilder.Entity<AdminAuditLog>()
            .HasIndex(aal => aal.ActionTime);

        modelBuilder.Entity<AdminAuditLog>()
            .HasIndex(aal => new { aal.OperatorId, aal.ActionType, aal.OrganizationId });

        // Organization-specific constraints
        modelBuilder.Entity<Organization>()
            .HasIndex(o => o.Name)
            .IsUnique();

        modelBuilder.Entity<OrganizationMembership>()
            .HasIndex(om => new { om.OrganizationId, om.UserId })
            .IsUnique();

        modelBuilder.Entity<OrganizationInvitation>()
            .HasIndex(oi => oi.TokenHash)
            .IsUnique();

        modelBuilder.Entity<OrganizationInvitation>()
            .HasIndex(oi => new { oi.OrganizationId, oi.Email, oi.Status });

        modelBuilder.Entity<OrganizationSettings>()
            .HasIndex(os => new { os.OrganizationId, os.Key })
            .IsUnique();

        modelBuilder.Entity<UserRole>()
            .HasIndex(ur => new { ur.UserId, ur.RoleId, ur.OrganizationId })
            .IsUnique();

        // Table configurations (PostgreSQL-specific) — Core
        modelBuilder.Entity<ProductRegistry>().ToTable("product_registry");
        modelBuilder.Entity<Tenant>().ToTable("tenants");
        modelBuilder.Entity<Organization>().ToTable("organizations");
        modelBuilder.Entity<OrganizationMembership>().ToTable("organization_memberships");
        modelBuilder.Entity<OrganizationInvitation>().ToTable("organization_invitations");
        modelBuilder.Entity<OrganizationSettings>().ToTable("organization_settings");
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
        modelBuilder.Entity<UserRole>().ToTable("user_roles");
        modelBuilder.Entity<ApiClientCredential>().ToTable("api_client_credentials");
        modelBuilder.Entity<SecurityIncident>().ToTable("security_incidents");
        modelBuilder.Entity<GrievanceCase>().ToTable("grievance_cases");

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

        // Table configurations — Phase 10 Compliance Pack Architecture
        modelBuilder.Entity<JurisdictionRegistry>().ToTable("jurisdiction_registry");
        modelBuilder.Entity<LegalFrameworkRegistry>().ToTable("legal_framework_registry");
        modelBuilder.Entity<LegalAmendment>().ToTable("legal_amendments");
        modelBuilder.Entity<LegalSourceDocument>().ToTable("legal_source_documents");
        modelBuilder.Entity<LegalEffectiveDate>().ToTable("legal_effective_dates");
        modelBuilder.Entity<ComplianceMapping>().ToTable("compliance_mappings");
        modelBuilder.Entity<ApplicabilityAssessment>().ToTable("applicability_assessments");
        modelBuilder.Entity<ComplianceEvidenceRequirement>().ToTable("compliance_evidence_requirements");
        modelBuilder.Entity<ComplianceReviewHistory>().ToTable("compliance_review_history");
        modelBuilder.Entity<LegalSourceDocument>().ToTable("legal_source_documents");
        modelBuilder.Entity<LegalEffectiveDate>().ToTable("legal_effective_dates");
        modelBuilder.Entity<CompliancePack>().ToTable("compliance_packs");
        modelBuilder.Entity<OrganizationCompliancePack>().ToTable("organization_compliance_packs");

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
        ConfigureOrganization(modelBuilder);
        ConfigureOrganizationMembership(modelBuilder);
        ConfigureOrganizationInvitation(modelBuilder);
        ConfigureOrganizationSettings(modelBuilder);
        ConfigureServiceClient(modelBuilder);
        ConfigureConsentPurpose(modelBuilder);
        ConfigureConsentNotice(modelBuilder);
        ConfigureConsentRecord(modelBuilder);
        ConfigureConsentEvent(modelBuilder);
        ConfigureConsentWithdrawal(modelBuilder);
        ConfigurePrivacyRequest(modelBuilder);
        ConfigureDataInventory(modelBuilder);
        ConfigureDataProcessor(modelBuilder);
        ConfigureRetentionPolicy(modelBuilder);
        ConfigureRole(modelBuilder);
        ConfigurePermission(modelBuilder);
        ConfigureUserIdentity(modelBuilder);
        ConfigureUserRole(modelBuilder);
        ConfigureApiClientCredential(modelBuilder);
        ConfigureSecurityIncident(modelBuilder);
        ConfigureGrievanceCase(modelBuilder);

        // Entity Configurations — Phase 10 Compliance Pack Architecture
        ConfigureJurisdictionRegistry(modelBuilder);
        ConfigureLegalFrameworkRegistry(modelBuilder);
        ConfigureLegalAmendment(modelBuilder);
        ConfigureLegalSourceDocument(modelBuilder);
        ConfigureLegalEffectiveDate(modelBuilder);
        ConfigureComplianceMapping(modelBuilder);
        ConfigureApplicabilityAssessment(modelBuilder);
        ConfigureComplianceEvidenceRequirement(modelBuilder);
        ConfigureComplianceReviewHistory(modelBuilder);
        ConfigureCompliancePack(modelBuilder);
        ConfigureOrganizationCompliancePack(modelBuilder);
    }

    #region Entity Configurations — Core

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

        modelBuilder.Entity<PrivacyNoticeRegistry>()
            .HasOne(pn => pn.Organization)
            .WithMany()
            .HasForeignKey(pn => pn.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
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

        modelBuilder.Entity<DataPrincipalRequest>()
            .HasOne(dpr => dpr.Organization)
            .WithMany()
            .HasForeignKey(dpr => dpr.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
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

        modelBuilder.Entity<BusinessCustomer>()
            .HasOne(bc => bc.Organization)
            .WithMany()
            .HasForeignKey(bc => bc.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BusinessCustomer>()
            .HasOne(bc => bc.Product)
            .WithMany()
            .HasForeignKey(bc => bc.ProductId)
            .OnDelete(DeleteBehavior.SetNull);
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

        modelBuilder.Entity<DataProcessingAgreement>()
            .HasOne(dpa => dpa.Organization)
            .WithMany()
            .HasForeignKey(dpa => dpa.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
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

        modelBuilder.Entity<SubprocessorRegistry>()
            .HasOne(sr => sr.Organization)
            .WithMany()
            .HasForeignKey(sr => sr.OrganizationId)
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

        modelBuilder.Entity<PersonalDataBreach>()
            .HasOne(pdb => pdb.Organization)
            .WithMany()
            .HasForeignKey(pdb => pdb.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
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

        modelBuilder.Entity<GovernmentRequest>()
            .HasOne(gr => gr.Organization)
            .WithMany()
            .HasForeignKey(gr => gr.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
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

        modelBuilder.Entity<EvidenceExport>()
            .HasOne(ee => ee.Organization)
            .WithMany()
            .HasForeignKey(ee => ee.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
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

        modelBuilder.Entity<LegalRequirement>()
            .HasOne(lr => lr.Organization)
            .WithMany()
            .HasForeignKey(lr => lr.OrganizationId)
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

        modelBuilder.Entity<ComplianceEvidence>()
            .HasOne(ce => ce.Organization)
            .WithMany()
            .HasForeignKey(ce => ce.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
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

        modelBuilder.Entity<AdminAuditLog>()
            .HasOne(aal => aal.Organization)
            .WithMany()
            .HasForeignKey(aal => aal.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureOrganization(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Organization>()
            .HasKey(o => o.Id);

        modelBuilder.Entity<Organization>()
            .Property(o => o.Name)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<Organization>()
            .Property(o => o.DisplayName)
            .HasMaxLength(200);

        modelBuilder.Entity<Organization>()
            .Property(o => o.LegalType)
            .HasMaxLength(50);

        modelBuilder.Entity<Organization>()
            .Property(o => o.LegalName)
            .HasMaxLength(200);

        modelBuilder.Entity<Organization>()
            .Property(o => o.BusinessRegistrationNumber)
            .HasMaxLength(100);

        modelBuilder.Entity<Organization>()
            .Property(o => o.TaxId)
            .HasMaxLength(50);

        modelBuilder.Entity<Organization>()
            .Property(o => o.ContactEmail)
            .HasMaxLength(200);

        modelBuilder.Entity<Organization>()
            .Property(o => o.ContactPhone)
            .HasMaxLength(50);

        modelBuilder.Entity<Organization>()
            .Property(o => o.Address)
            .HasMaxLength(1000);

        modelBuilder.Entity<Organization>()
            .Property(o => o.Website)
            .HasMaxLength(500);

        modelBuilder.Entity<Organization>()
            .Property(o => o.LogoUrl)
            .HasMaxLength(500);

        modelBuilder.Entity<Organization>()
            .Property(o => o.Status)
            .IsRequired()
            .HasMaxLength(30)
            .HasDefaultValue("active");

        modelBuilder.Entity<Organization>()
            .Property(o => o.OwnerId)
            .IsRequired();

        modelBuilder.Entity<Organization>()
            .HasOne(o => o.Tenant)
            .WithMany()
            .HasForeignKey(o => o.TenantId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureOrganizationMembership(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrganizationMembership>()
            .HasKey(om => om.Id);

        modelBuilder.Entity<OrganizationMembership>()
            .Property(om => om.Role)
            .IsRequired()
            .HasMaxLength(30);

        modelBuilder.Entity<OrganizationMembership>()
            .Property(om => om.Status)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue("active");

        modelBuilder.Entity<OrganizationMembership>()
            .HasOne(om => om.Organization)
            .WithMany()
            .HasForeignKey(om => om.OrganizationId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrganizationMembership>()
            .HasOne(om => om.User)
            .WithMany()
            .HasForeignKey(om => om.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureOrganizationInvitation(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrganizationInvitation>()
            .HasKey(oi => oi.Id);

        modelBuilder.Entity<OrganizationInvitation>()
            .Property(oi => oi.Email)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<OrganizationInvitation>()
            .Property(oi => oi.Role)
            .IsRequired()
            .HasMaxLength(30);

        modelBuilder.Entity<OrganizationInvitation>()
            .Property(oi => oi.TokenHash)
            .IsRequired()
            .HasMaxLength(256);

        modelBuilder.Entity<OrganizationInvitation>()
            .Property(oi => oi.Status)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue("pending");

        modelBuilder.Entity<OrganizationInvitation>()
            .HasOne(oi => oi.Organization)
            .WithMany()
            .HasForeignKey(oi => oi.OrganizationId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureOrganizationSettings(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrganizationSettings>()
            .HasKey(os => os.Id);

        modelBuilder.Entity<OrganizationSettings>()
            .Property(os => os.Key)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<OrganizationSettings>()
            .Property(os => os.Value)
            .IsRequired();

        modelBuilder.Entity<OrganizationSettings>()
            .Property(os => os.Type)
            .IsRequired()
            .HasMaxLength(20);

        modelBuilder.Entity<OrganizationSettings>()
            .HasOne(os => os.Organization)
            .WithMany()
            .HasForeignKey(os => os.OrganizationId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureServiceClient(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ServiceClient>()
            .HasKey(sc => sc.Id);

        modelBuilder.Entity<ServiceClient>()
            .Property(sc => sc.ClientId)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<ServiceClient>()
            .Property(sc => sc.SecretHash)
            .IsRequired()
            .HasMaxLength(256);

        modelBuilder.Entity<ServiceClient>()
            .Property(sc => sc.IsActive)
            .HasDefaultValue(true);

        modelBuilder.Entity<ServiceClient>()
            .HasOne(sc => sc.Organization)
            .WithMany()
            .HasForeignKey(sc => sc.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ServiceClient>()
            .HasOne(sc => sc.Product)
            .WithMany()
            .HasForeignKey(sc => sc.ProductId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureConsentPurpose(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ConsentPurpose>()
            .HasKey(cp => cp.Id);

        modelBuilder.Entity<ConsentPurpose>()
            .Property(cp => cp.Name)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<ConsentPurpose>()
            .Property(cp => cp.LawfulBasis)
            .IsRequired()
            .HasMaxLength(20);

        modelBuilder.Entity<ConsentPurpose>()
            .Property(cp => cp.IsActive)
            .HasDefaultValue(true);

        modelBuilder.Entity<ConsentPurpose>()
            .HasOne(cp => cp.Organization)
            .WithMany()
            .HasForeignKey(cp => cp.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureConsentNotice(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ConsentNotice>()
            .HasKey(cn => cn.Id);

        modelBuilder.Entity<ConsentNotice>()
            .Property(cn => cn.Version)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<ConsentNotice>()
            .Property(cn => cn.ProductCode)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<ConsentNotice>()
            .Property(cn => cn.IsCurrent)
            .HasDefaultValue(true);

        modelBuilder.Entity<ConsentNotice>()
            .HasOne(cn => cn.Organization)
            .WithMany()
            .HasForeignKey(cn => cn.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ConsentNotice>()
            .HasOne(cn => cn.Product)
            .WithMany()
            .HasForeignKey(cn => cn.ProductId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<ConsentNotice>()
            .HasOne(cn => cn.Tenant)
            .WithMany()
            .HasForeignKey(cn => cn.TenantId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureConsentRecord(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ConsentRecord>()
            .HasKey(cr => cr.Id);

        modelBuilder.Entity<ConsentRecord>()
            .Property(cr => cr.UserId)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<ConsentRecord>()
            .Property(cr => cr.ProductCode)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<ConsentRecord>()
            .Property(cr => cr.Purpose)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<ConsentRecord>()
            .Property(cr => cr.Basis)
            .IsRequired()
            .HasMaxLength(20);

        modelBuilder.Entity<ConsentRecord>()
            .Property(cr => cr.NoticeVersion)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<ConsentRecord>()
            .Property(cr => cr.GivenAt)
            .IsRequired();

        modelBuilder.Entity<ConsentRecord>()
            .Property(cr => cr.IsActive)
            .HasDefaultValue(true);

        modelBuilder.Entity<ConsentRecord>()
            .HasOne(cr => cr.Organization)
            .WithMany()
            .HasForeignKey(cr => cr.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ConsentRecord>()
            .HasOne(cr => cr.Product)
            .WithMany()
            .HasForeignKey(cr => cr.ProductId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<ConsentRecord>()
            .HasOne(cr => cr.Tenant)
            .WithMany()
            .HasForeignKey(cr => cr.TenantId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<ConsentRecord>()
            .HasOne(cr => cr.Notice)
            .WithMany()
            .HasForeignKey(cr => cr.NoticeId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureConsentEvent(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ConsentEvent>()
            .HasKey(ce => ce.Id);

        modelBuilder.Entity<ConsentEvent>()
            .Property(ce => ce.EventType)
            .IsRequired()
            .HasMaxLength(10);

        modelBuilder.Entity<ConsentEvent>()
            .Property(ce => ce.Source)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<ConsentEvent>()
            .Property(ce => ce.RecordedAt)
            .IsRequired();

        modelBuilder.Entity<ConsentEvent>()
            .HasOne(ce => ce.Organization)
            .WithMany()
            .HasForeignKey(ce => ce.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ConsentEvent>()
            .HasOne(ce => ce.ConsentRecord)
            .WithMany()
            .HasForeignKey(ce => ce.ConsentRecordId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureConsentWithdrawal(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ConsentWithdrawal>()
            .HasKey(cw => cw.Id);

        modelBuilder.Entity<ConsentWithdrawal>()
            .Property(cw => cw.ActionOnData)
            .IsRequired()
            .HasMaxLength(20);

        modelBuilder.Entity<ConsentWithdrawal>()
            .Property(cw => cw.RetentionBasis)
            .IsRequired()
            .HasMaxLength(20);

        modelBuilder.Entity<ConsentWithdrawal>()
            .HasOne(cw => cw.Organization)
            .WithMany()
            .HasForeignKey(cw => cw.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ConsentWithdrawal>()
            .HasOne(cw => cw.ConsentRecord)
            .WithMany()
            .HasForeignKey(cw => cw.ConsentRecordId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigurePrivacyRequest(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PrivacyRequest>()
            .HasKey(pr => pr.Id);

        modelBuilder.Entity<PrivacyRequest>()
            .Property(pr => pr.RequestId)
            .IsRequired()
            .HasMaxLength(30);

        modelBuilder.Entity<PrivacyRequest>()
            .Property(pr => pr.ProductCode)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<PrivacyRequest>()
            .Property(pr => pr.UserId)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<PrivacyRequest>()
            .Property(pr => pr.RequestType)
            .IsRequired()
            .HasMaxLength(20);

        modelBuilder.Entity<PrivacyRequest>()
            .Property(pr => pr.Status)
            .HasMaxLength(20)
            .HasDefaultValue("REQUESTED");

        modelBuilder.Entity<PrivacyRequest>()
            .HasOne(pr => pr.Organization)
            .WithMany()
            .HasForeignKey(pr => pr.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PrivacyRequest>()
            .HasOne(pr => pr.Product)
            .WithMany()
            .HasForeignKey(pr => pr.ProductId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<PrivacyRequest>()
            .HasOne(pr => pr.Tenant)
            .WithMany()
            .HasForeignKey(pr => pr.TenantId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureDataInventory(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DataInventory>()
            .HasKey(di => di.Id);

        modelBuilder.Entity<DataInventory>()
            .Property(di => di.DataCategory)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<DataInventory>()
            .Property(di => di.Processor)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<DataInventory>()
            .HasOne(di => di.Organization)
            .WithMany()
            .HasForeignKey(di => di.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DataInventory>()
            .HasOne(di => di.Product)
            .WithMany()
            .HasForeignKey(di => di.ProductId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<DataInventory>()
            .HasOne(di => di.Tenant)
            .WithMany()
            .HasForeignKey(di => di.TenantId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<DataInventory>()
            .HasOne(di => di.RetentionPolicy)
            .WithMany()
            .HasForeignKey(di => di.RetentionPolicyId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureDataProcessor(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DataProcessor>()
            .HasKey(dp => dp.Id);

        modelBuilder.Entity<DataProcessor>()
            .Property(dp => dp.Name)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<DataProcessor>()
            .Property(dp => dp.DpaStatus)
            .IsRequired()
            .HasMaxLength(20);

        modelBuilder.Entity<DataProcessor>()
            .Property(dp => dp.IsActive)
            .HasDefaultValue(true);

        modelBuilder.Entity<DataProcessor>()
            .HasOne(dp => dp.Organization)
            .WithMany()
            .HasForeignKey(dp => dp.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DataProcessor>()
            .HasOne(dp => dp.Product)
            .WithMany()
            .HasForeignKey(dp => dp.ProductId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<DataProcessor>()
            .HasOne(dp => dp.Tenant)
            .WithMany()
            .HasForeignKey(dp => dp.TenantId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureRetentionPolicy(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RetentionPolicy>()
            .HasKey(rp => rp.Id);

        modelBuilder.Entity<RetentionPolicy>()
            .Property(rp => rp.DataCategory)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<RetentionPolicy>()
            .Property(rp => rp.RetentionPeriod)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<RetentionPolicy>()
            .Property(rp => rp.LegalBasis)
            .IsRequired()
            .HasMaxLength(300);

        modelBuilder.Entity<RetentionPolicy>()
            .Property(rp => rp.IsActive)
            .HasDefaultValue(true);

        modelBuilder.Entity<RetentionPolicy>()
            .HasOne(rp => rp.Organization)
            .WithMany()
            .HasForeignKey(rp => rp.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RetentionPolicy>()
            .HasOne(rp => rp.Product)
            .WithMany()
            .HasForeignKey(rp => rp.ProductId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<RetentionPolicy>()
            .HasOne(rp => rp.Tenant)
            .WithMany()
            .HasForeignKey(rp => rp.TenantId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureRole(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>()
            .HasKey(r => r.Id);

        modelBuilder.Entity<Role>()
            .Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<Role>()
            .Property(r => r.IsActive)
            .HasDefaultValue(true);

        modelBuilder.Entity<Role>()
            .HasOne(r => r.Organization)
            .WithMany()
            .HasForeignKey(r => r.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigurePermission(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Permission>()
            .HasKey(p => p.Id);

        modelBuilder.Entity<Permission>()
            .Property(p => p.Code)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<Permission>()
            .Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<Permission>()
            .Property(p => p.IsActive)
            .HasDefaultValue(true);

        modelBuilder.Entity<Permission>()
            .HasOne(p => p.Organization)
            .WithMany()
            .HasForeignKey(p => p.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureUserIdentity(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserIdentity>()
            .HasKey(ui => ui.Id);

        modelBuilder.Entity<UserIdentity>()
            .Property(ui => ui.UserName)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<UserIdentity>()
            .Property(ui => ui.ProviderName)
            .HasMaxLength(50);

        modelBuilder.Entity<UserIdentity>()
            .Property(ui => ui.IsActive)
            .HasDefaultValue(true);
    }

    private static void ConfigureUserRole(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserRole>()
            .HasKey(ur => ur.Id);

        modelBuilder.Entity<UserRole>()
            .HasOne(ur => ur.Organization)
            .WithMany()
            .HasForeignKey(ur => ur.OrganizationId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserRole>()
            .HasOne(ur => ur.User)
            .WithMany()
            .HasForeignKey(ur => ur.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserRole>()
            .HasOne(ur => ur.Role)
            .WithMany()
            .HasForeignKey(ur => ur.RoleId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureApiClientCredential(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ApiClientCredential>()
            .HasKey(ac => ac.Id);

        modelBuilder.Entity<ApiClientCredential>()
            .Property(ac => ac.ClientId)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<ApiClientCredential>()
            .Property(ac => ac.SecretHash)
            .IsRequired()
            .HasMaxLength(256);

        modelBuilder.Entity<ApiClientCredential>()
            .Property(ac => ac.IsActive)
            .HasDefaultValue(true);

        modelBuilder.Entity<ApiClientCredential>()
            .HasOne(ac => ac.Organization)
            .WithMany()
            .HasForeignKey(ac => ac.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ApiClientCredential>()
            .HasOne(ac => ac.Product)
            .WithMany()
            .HasForeignKey(ac => ac.ProductId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<ApiClientCredential>()
            .HasOne(ac => ac.Tenant)
            .WithMany()
            .HasForeignKey(ac => ac.TenantId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureSecurityIncident(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SecurityIncident>()
            .HasKey(si => si.Id);

        modelBuilder.Entity<SecurityIncident>()
            .Property(si => si.IncidentId)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<SecurityIncident>()
            .Property(si => si.IncidentType)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<SecurityIncident>()
            .Property(si => si.Status)
            .IsRequired()
            .HasMaxLength(30)
            .HasDefaultValue("PENDING_INVESTIGATION");

        modelBuilder.Entity<SecurityIncident>()
            .HasOne(si => si.Organization)
            .WithMany()
            .HasForeignKey(si => si.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SecurityIncident>()
            .HasOne(si => si.Product)
            .WithMany()
            .HasForeignKey(si => si.ProductId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<SecurityIncident>()
            .HasOne(si => si.Tenant)
            .WithMany()
            .HasForeignKey(si => si.TenantId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<SecurityIncident>()
            .HasOne(si => si.Operator)
            .WithMany()
            .HasForeignKey(si => si.OperatorId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureGrievanceCase(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GrievanceCase>()
            .HasKey(gc => gc.Id);

        modelBuilder.Entity<GrievanceCase>()
            .Property(gc => gc.Description)
            .IsRequired()
            .HasMaxLength(500);

        modelBuilder.Entity<GrievanceCase>()
            .Property(gc => gc.Status)
            .HasMaxLength(20)
            .HasDefaultValue("open");

        modelBuilder.Entity<GrievanceCase>()
            .HasOne(gc => gc.Organization)
            .WithMany()
            .HasForeignKey(gc => gc.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GrievanceCase>()
            .HasOne(gc => gc.User)
            .WithMany()
            .HasForeignKey(gc => gc.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    #endregion

    #region Entity Configurations — Phase 10 Compliance Pack Architecture

    private static void ConfigureJurisdictionRegistry(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<JurisdictionRegistry>()
            .HasKey(j => j.Id);

        modelBuilder.Entity<JurisdictionRegistry>()
            .Property(j => j.Code)
            .IsRequired()
            .HasMaxLength(10);

        modelBuilder.Entity<JurisdictionRegistry>()
            .Property(j => j.Name)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<JurisdictionRegistry>()
            .Property(j => j.Type)
            .IsRequired()
            .HasMaxLength(30);

        modelBuilder.Entity<JurisdictionRegistry>()
            .Property(j => j.IsActive)
            .HasDefaultValue(true);

        modelBuilder.Entity<JurisdictionRegistry>()
            .HasOne(j => j.ParentJurisdiction)
            .WithMany(j => j.ChildJurisdictions)
            .HasForeignKey(j => j.ParentJurisdictionId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureLegalFrameworkRegistry(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LegalFrameworkRegistry>()
            .HasKey(lf => lf.Id);

        modelBuilder.Entity<LegalFrameworkRegistry>()
            .Property(lf => lf.Code)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<LegalFrameworkRegistry>()
            .Property(lf => lf.Name)
            .IsRequired()
            .HasMaxLength(300);

        modelBuilder.Entity<LegalFrameworkRegistry>()
            .Property(lf => lf.Type)
            .IsRequired()
            .HasMaxLength(30);

        modelBuilder.Entity<LegalFrameworkRegistry>()
            .Property(lf => lf.IsInForce)
            .HasDefaultValue(true);

        modelBuilder.Entity<LegalFrameworkRegistry>()
            .HasOne(lf => lf.Jurisdiction)
            .WithMany(j => j.LegalFrameworks)
            .HasForeignKey(lf => lf.JurisdictionId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureLegalAmendment(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LegalAmendment>()
            .HasKey(a => a.Id);

        modelBuilder.Entity<LegalAmendment>()
            .Property(a => a.AmendmentNumber)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<LegalAmendment>()
            .Property(a => a.GazetteReference)
            .IsRequired()
            .HasMaxLength(300);

        modelBuilder.Entity<LegalAmendment>()
            .Property(a => a.IsProcessed)
            .HasDefaultValue(false);

        modelBuilder.Entity<LegalAmendment>()
            .HasOne(a => a.LegalFramework)
            .WithMany(lf => lf.Amendments)
            .HasForeignKey(a => a.LegalFrameworkId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureLegalSourceDocument(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LegalSourceDocument>()
            .HasKey(d => d.Id);

        modelBuilder.Entity<LegalSourceDocument>()
            .Property(d => d.DocumentType)
            .IsRequired()
            .HasMaxLength(30);

        modelBuilder.Entity<LegalSourceDocument>()
            .Property(d => d.Reference)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<LegalSourceDocument>()
            .Property(d => d.Title)
            .IsRequired()
            .HasMaxLength(500);

        modelBuilder.Entity<LegalSourceDocument>()
            .Property(d => d.IsVerified)
            .HasDefaultValue(false);

        modelBuilder.Entity<LegalSourceDocument>()
            .HasOne(d => d.Jurisdiction)
            .WithMany()
            .HasForeignKey(d => d.JurisdictionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LegalSourceDocument>()
            .HasOne(d => d.LegalFramework)
            .WithMany()
            .HasForeignKey(d => d.LegalFrameworkId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureLegalEffectiveDate(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LegalEffectiveDate>()
            .HasKey(d => d.Id);

        modelBuilder.Entity<LegalEffectiveDate>()
            .Property(d => d.ProvisionReference)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<LegalEffectiveDate>()
            .Property(d => d.EffectiveDate)
            .IsRequired();

        modelBuilder.Entity<LegalEffectiveDate>()
            .Property(d => d.IsEffective)
            .HasDefaultValue(false);

        modelBuilder.Entity<LegalEffectiveDate>()
            .HasOne(d => d.LegalFramework)
            .WithMany()
            .HasForeignKey(d => d.LegalFrameworkId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<LegalEffectiveDate>()
            .HasOne(d => d.LegalRequirement)
            .WithMany()
            .HasForeignKey(d => d.LegalRequirementId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureComplianceMapping(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ComplianceMapping>()
            .HasKey(cm => cm.Id);

        modelBuilder.Entity<ComplianceMapping>()
            .Property(cm => cm.SoftwareCapability)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<ComplianceMapping>()
            .Property(cm => cm.ImplementationStatus)
            .IsRequired()
            .HasMaxLength(30)
            .HasDefaultValue("not_implemented");

        modelBuilder.Entity<ComplianceMapping>()
            .Property(cm => cm.VerificationStatus)
            .IsRequired()
            .HasMaxLength(30)
            .HasDefaultValue("not_verified");

        modelBuilder.Entity<ComplianceMapping>()
            .HasOne(cm => cm.LegalRequirement)
            .WithMany(lr => lr.ComplianceMappings)
            .HasForeignKey(cm => cm.LegalRequirementId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ComplianceMapping>()
            .HasOne(cm => cm.Organization)
            .WithMany()
            .HasForeignKey(cm => cm.OrganizationId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureApplicabilityAssessment(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ApplicabilityAssessment>()
            .HasKey(aa => aa.Id);

        modelBuilder.Entity<ApplicabilityAssessment>()
            .Property(aa => aa.AssessmentResult)
            .IsRequired()
            .HasMaxLength(30)
            .HasDefaultValue("PENDING_ASSESSMENT");

        modelBuilder.Entity<ApplicabilityAssessment>()
            .HasOne(aa => aa.LegalRequirement)
            .WithMany(lr => lr.ApplicabilityAssessments)
            .HasForeignKey(aa => aa.LegalRequirementId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ApplicabilityAssessment>()
            .HasOne(aa => aa.Organization)
            .WithMany()
            .HasForeignKey(aa => aa.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ApplicabilityAssessment>()
            .HasOne(aa => aa.Product)
            .WithMany()
            .HasForeignKey(aa => aa.ProductId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<ApplicabilityAssessment>()
            .HasOne(aa => aa.ProcessingActivity)
            .WithMany()
            .HasForeignKey(aa => aa.ProcessingActivityId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private static void ConfigureComplianceEvidenceRequirement(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ComplianceEvidenceRequirement>()
            .HasKey(e => e.Id);

        modelBuilder.Entity<ComplianceEvidenceRequirement>()
            .Property(e => e.EvidenceType)
            .IsRequired()
            .HasMaxLength(50);

        modelBuilder.Entity<ComplianceEvidenceRequirement>()
            .Property(e => e.Description)
            .IsRequired()
            .HasMaxLength(500);

        modelBuilder.Entity<ComplianceEvidenceRequirement>()
            .Property(e => e.IsMandatory)
            .HasDefaultValue(true);

        modelBuilder.Entity<ComplianceEvidenceRequirement>()
            .Property(e => e.IsAutoGeneratable)
            .HasDefaultValue(false);

        modelBuilder.Entity<ComplianceEvidenceRequirement>()
            .HasOne(e => e.LegalRequirement)
            .WithMany(lr => lr.EvidenceRequirements)
            .HasForeignKey(e => e.LegalRequirementId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureComplianceReviewHistory(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ComplianceReviewHistory>()
            .HasKey(r => r.Id);

        modelBuilder.Entity<ComplianceReviewHistory>()
            .Property(r => r.ReviewType)
            .IsRequired()
            .HasMaxLength(30);

        modelBuilder.Entity<ComplianceReviewHistory>()
            .Property(r => r.NewStatus)
            .IsRequired()
            .HasMaxLength(30);

        modelBuilder.Entity<ComplianceReviewHistory>()
            .HasOne(r => r.LegalRequirement)
            .WithMany(lr => lr.ReviewHistory)
            .HasForeignKey(r => r.LegalRequirementId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ComplianceReviewHistory>()
            .HasOne(r => r.Organization)
            .WithMany()
            .HasForeignKey(r => r.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureCompliancePack(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CompliancePack>()
            .HasKey(cp => cp.Id);

        modelBuilder.Entity<CompliancePack>()
            .Property(cp => cp.Code)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<CompliancePack>()
            .Property(cp => cp.Name)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<CompliancePack>()
            .Property(cp => cp.IsEnabled)
            .HasDefaultValue(false);

        modelBuilder.Entity<CompliancePack>()
            .Property(cp => cp.IsCorePack)
            .HasDefaultValue(false);

        modelBuilder.Entity<CompliancePack>()
            .HasOne(cp => cp.Jurisdiction)
            .WithMany()
            .HasForeignKey(cp => cp.JurisdictionId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureOrganizationCompliancePack(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrganizationCompliancePack>()
            .HasKey(ocp => ocp.Id);

        modelBuilder.Entity<OrganizationCompliancePack>()
            .Property(ocp => ocp.IsEnabled)
            .HasDefaultValue(false);

        modelBuilder.Entity<OrganizationCompliancePack>()
            .HasOne(ocp => ocp.Organization)
            .WithMany(o => o.OrganizationPacks)
            .HasForeignKey(ocp => ocp.OrganizationId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrganizationCompliancePack>()
            .HasOne(ocp => ocp.CompliancePack)
            .WithMany(cp => cp.OrganizationPacks)
            .HasForeignKey(ocp => ocp.CompliancePackId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrganizationCompliancePack>()
            .HasIndex(ocp => new { ocp.OrganizationId, ocp.CompliancePackId })
            .IsUnique();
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