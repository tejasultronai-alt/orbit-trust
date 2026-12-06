using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Orbit.Trust.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPhase9Entities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActionsTaken",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "Actor",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "CorrelationId",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "InvolvedIpHash",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "Severity",
                table: "security_incidents");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "security_incidents",
                newName: "RegulatoryNotificationMade");

            migrationBuilder.RenameColumn(
                name: "FollowUp",
                table: "security_incidents",
                newName: "ContainmentMeasures");

            migrationBuilder.RenameColumn(
                name: "DetectedAt",
                table: "security_incidents",
                newName: "DiscoveryTime");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "security_incidents",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.RenameColumn(
                name: "ProductId",
                table: "security_incidents",
                newName: "LegacyProductId");

            migrationBuilder.AlterColumn<string>(
                name: "LegacyProductId",
                table: "security_incidents",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<Guid>(
                name: "ProductId",
                table: "security_incidents",
                type: "uuid",
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE security_incidents AS incident
                SET "ProductId" = product."Id"
                FROM product_registry AS product
                WHERE incident."LegacyProductId" = product."Code"
                   OR incident."LegacyProductId" = product."Id"::text;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "IncidentType",
                table: "security_incidents",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "security_incidents",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AffectedDataPrincipals",
                table: "security_incidents",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "BoardNotificationMade",
                table: "security_incidents",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "BoardNotificationTime",
                table: "security_incidents",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DataCategoriesInvolved",
                table: "security_incidents",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IncidentId",
                table: "security_incidents",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NotificationStatus",
                table: "security_incidents",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "OccurrenceTime",
                table: "security_incidents",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OperatorId",
                table: "security_incidents",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PersonalDataInvolved",
                table: "security_incidents",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "RecordsAffected",
                table: "security_incidents",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RegulatoryNotificationTime",
                table: "security_incidents",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RegulatoryReferenceNumber",
                table: "security_incidents",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RemediationActions",
                table: "security_incidents",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RootCauseAnalysis",
                table: "security_incidents",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "security_incidents",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "security_incidents",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "HoldAppliedAt",
                table: "retention_policies",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HoldAppliedBy",
                table: "retention_policies",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "HoldLiftedAt",
                table: "retention_policies",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HoldReason",
                table: "retention_policies",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "LegalHold",
                table: "retention_policies",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ProcessingPurpose",
                table: "retention_policies",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DataStorageLocation",
                table: "product_registry",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DefaultRetentionPeriod",
                table: "product_registry",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DpdpComplianceStatus",
                table: "product_registry",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "IntegrationStatus",
                table: "product_registry",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LegalRole",
                table: "product_registry",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "OwnerId",
                table: "product_registry",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "PrivacyNoticeVersion",
                table: "product_registry",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductDomain",
                table: "product_registry",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductType",
                table: "product_registry",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "LegalBasis",
                table: "data_inventory",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ConsentObtained",
                table: "data_inventory",
                type: "boolean",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "business_customers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    TradeName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    IndustrySector = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Country = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    PrimaryContact = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ContactEmail = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ContactPhone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    GSTNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    UdyamNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ProductCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_business_customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "data_principal_requests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DataPrincipalId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: true),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                    RequestType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Purpose = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "PENDING"),
                    VerificationMethod = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ResolvedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RejectionReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ResolutionSummary = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_data_principal_requests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_data_principal_requests_product_registry_ProductId",
                        column: x => x.ProductId,
                        principalTable: "product_registry",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_data_principal_requests_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "legal_requirements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ActNumber = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    RuleSection = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    GazetteReference = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    SourceUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    PublicationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EffectiveDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ApplicabilityCondition = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ResponsibleRole = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    SoftwareImplementation = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    EvidenceRequirement = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ReviewStatus = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "pending_review"),
                    LastVerifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsHistorical = table.Column<bool>(type: "boolean", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: true),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_legal_requirements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_legal_requirements_product_registry_ProductId",
                        column: x => x.ProductId,
                        principalTable: "product_registry",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_legal_requirements_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "operator_profiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProprietorLegalName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    TradeName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    BusinessType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    BusinessAddress = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    BusinessEmail = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    PrivacyContactEmail = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    GrievanceContact = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    PhoneNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Country = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    TimeZone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    BusinessRegistrationDetails = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    GSTDetails = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    UdyamDetails = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_operator_profiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "personal_data_breaches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SecurityIncidentId = table.Column<Guid>(type: "uuid", nullable: false),
                    BreachReference = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    BreachType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    AffectedDataPrincipals = table.Column<int>(type: "integer", nullable: false),
                    DataCategoriesAffected = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    RecordsAffected = table.Column<long>(type: "bigint", nullable: true),
                    LikelyConsequences = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    MeasuresTaken = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    MitigationMeasures = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    BoardNotificationRequired = table.Column<bool>(type: "boolean", nullable: false),
                    BoardNotified = table.Column<bool>(type: "boolean", nullable: false),
                    BoardNotifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    BoardNotificationRef = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DataPrincipalsNotified = table.Column<bool>(type: "boolean", nullable: false),
                    DataPrincipalsNotifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    NotificationMethod = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    LawEnforcementNotified = table.Column<bool>(type: "boolean", nullable: false),
                    LawEnforcementNotifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LawEnforcementRef = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    RootCause = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    RemediationPlan = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    RemediationCompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LessonsLearned = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "IDENTIFIED"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_personal_data_breaches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_personal_data_breaches_security_incidents_SecurityIncidentId",
                        column: x => x.SecurityIncidentId,
                        principalTable: "security_incidents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "privacy_notice_registry",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                    Version = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Language = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Content = table.Column<string>(type: "text", nullable: false),
                    ChangeSummary = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    EffectiveDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    IsPublished = table.Column<bool>(type: "boolean", nullable: false),
                    PublishedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DataCategories = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ProcessingPurposes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    LegalBases = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DataPrincipalRights = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ContactInformation = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    GrievanceMechanism = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DpoContact = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_privacy_notice_registry", x => x.Id);
                    table.ForeignKey(
                        name: "FK_privacy_notice_registry_product_registry_ProductId",
                        column: x => x.ProductId,
                        principalTable: "product_registry",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_privacy_notice_registry_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "processing_activities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    LegalRole = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    LegalBasis = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    LegalBasisReference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DataCategories = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Purpose = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    InvolvesChildrensData = table.Column<bool>(type: "boolean", nullable: false),
                    ChildAgeThreshold = table.Column<int>(type: "integer", nullable: false),
                    CrossBorderTransfer = table.Column<bool>(type: "boolean", nullable: false),
                    TransferCountries = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    TransferMechanism = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    RetentionPeriod = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DpiaRequired = table.Column<bool>(type: "boolean", nullable: false),
                    DpiaReference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "active"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeprecatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_processing_activities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_processing_activities_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_processing_activities_product_registry_ProductId",
                        column: x => x.ProductId,
                        principalTable: "product_registry",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_processing_activities_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "data_processing_agreements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AgreementId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CustomerId = table.Column<Guid>(type: "uuid", nullable: true),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: true),
                    OrbitRole = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    CustomerRole = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ProcessingInstructions = table.Column<string>(type: "text", nullable: true),
                    DataCategories = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ProcessingPurpose = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    EffectiveDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "ACTIVE"),
                    Subprocessors = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DataReturnDeletionTerms = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    SecurityObligations = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    LastReviewedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_data_processing_agreements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_data_processing_agreements_business_customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "business_customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_data_processing_agreements_product_registry_ProductId",
                        column: x => x.ProductId,
                        principalTable: "product_registry",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_data_processing_agreements_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "admin_audit_logs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ActionTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActionType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ActionDescription = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    OperatorId = table.Column<Guid>(type: "uuid", nullable: true),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: true),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                    CustomerId = table.Column<Guid>(type: "uuid", nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "SUCCESS"),
                    CorrelationId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    HashedIp = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    UserAgent = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Metadata = table.Column<string>(type: "json", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_admin_audit_logs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_admin_audit_logs_business_customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "business_customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_admin_audit_logs_operator_profiles_OperatorId",
                        column: x => x.OperatorId,
                        principalTable: "operator_profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_admin_audit_logs_product_registry_ProductId",
                        column: x => x.ProductId,
                        principalTable: "product_registry",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_admin_audit_logs_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "compliance_evidence",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EvidenceId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: true),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                    CustomerId = table.Column<Guid>(type: "uuid", nullable: true),
                    LegalRole = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    EvidenceType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "PENDING_REVIEW"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LastReviewedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    OverdueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EvidenceSummary = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    EvidenceReference = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Sha256Hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    OperatorId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_compliance_evidence", x => x.Id);
                    table.ForeignKey(
                        name: "FK_compliance_evidence_business_customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "business_customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_compliance_evidence_operator_profiles_OperatorId",
                        column: x => x.OperatorId,
                        principalTable: "operator_profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_compliance_evidence_product_registry_ProductId",
                        column: x => x.ProductId,
                        principalTable: "product_registry",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_compliance_evidence_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "government_requests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ReceivingDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IssuingAuthority = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    OfficerName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ReferenceNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DocumentDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ApplicableProvision = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    LegalPurpose = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Scope = table.Column<string>(type: "text", nullable: true),
                    RequestedDataCategories = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    RequestedProducts = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    RequestedDataPeriod = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ResponseDeadline = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ConfidentialityRestrictions = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "PENDING_REVIEW"),
                    Reviewer = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ApprovalDetails = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    LegalBasisForDecision = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    EvidenceManifest = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DisclosureMethod = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "none"),
                    DisclosureTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeliveryAcknowledgement = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: true),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                    OperatorId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_government_requests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_government_requests_operator_profiles_OperatorId",
                        column: x => x.OperatorId,
                        principalTable: "operator_profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_government_requests_product_registry_ProductId",
                        column: x => x.ProductId,
                        principalTable: "product_registry",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_government_requests_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "consent_ledger",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EntryId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    DataPrincipalId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    NoticeId = table.Column<Guid>(type: "uuid", nullable: true),
                    ProcessingActivityId = table.Column<Guid>(type: "uuid", nullable: true),
                    EventType = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ConsentStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ConsentChoices = table.Column<string>(type: "json", nullable: true),
                    LegalBasis = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CollectionMethod = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Source = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    HashedIp = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    UserAgent = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Location = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    EvidenceReference = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    RecordHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    PreviousEntryHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    CorrelationId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    EventTimestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_consent_ledger", x => x.Id);
                    table.ForeignKey(
                        name: "FK_consent_ledger_consent_notices_NoticeId",
                        column: x => x.NoticeId,
                        principalTable: "consent_notices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_consent_ledger_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_consent_ledger_processing_activities_ProcessingActivityId",
                        column: x => x.ProcessingActivityId,
                        principalTable: "processing_activities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_consent_ledger_product_registry_ProductId",
                        column: x => x.ProductId,
                        principalTable: "product_registry",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_consent_ledger_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "subprocessor_registry",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DataProcessingAgreementId = table.Column<Guid>(type: "uuid", nullable: false),
                    SubprocessorOrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    LegalName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ContactEmail = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Website = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ProcessingDescription = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    DataCategories = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ProcessingLocation = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CrossBorderTransfer = table.Column<bool>(type: "boolean", nullable: false),
                    TransferMechanism = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Certifications = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    EngagedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "ACTIVE"),
                    DataPrincipalNotified = table.Column<bool>(type: "boolean", nullable: false),
                    NotificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DpaSigned = table.Column<bool>(type: "boolean", nullable: false),
                    DpaSignedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_subprocessor_registry", x => x.Id);
                    table.ForeignKey(
                        name: "FK_subprocessor_registry_data_processing_agreements_DataProces~",
                        column: x => x.DataProcessingAgreementId,
                        principalTable: "data_processing_agreements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_subprocessor_registry_organizations_SubprocessorOrganizatio~",
                        column: x => x.SubprocessorOrganizationId,
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "evidence_exports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ExportId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    GovernmentRequestId = table.Column<Guid>(type: "uuid", nullable: true),
                    ComplianceEvidenceId = table.Column<Guid>(type: "uuid", nullable: true),
                    ExportType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Format = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Scope = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Manifest = table.Column<string>(type: "text", nullable: false),
                    SizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    RecordCount = table.Column<int>(type: "integer", nullable: false),
                    StorageLocation = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    EncryptionAlgorithm = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    EncryptionKeyRef = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ApprovedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ApprovalStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "PENDING"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DownloadCount = table.Column<int>(type: "integer", nullable: false),
                    LastDownloadedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsPurged = table.Column<bool>(type: "boolean", nullable: false),
                    PurgedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CorrelationId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_evidence_exports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_evidence_exports_compliance_evidence_ComplianceEvidenceId",
                        column: x => x.ComplianceEvidenceId,
                        principalTable: "compliance_evidence",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_evidence_exports_government_requests_GovernmentRequestId",
                        column: x => x.GovernmentRequestId,
                        principalTable: "government_requests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_security_incidents_OperatorId",
                table: "security_incidents",
                column: "OperatorId");

            migrationBuilder.CreateIndex(
                name: "IX_security_incidents_ProductId",
                table: "security_incidents",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_admin_audit_logs_ActionTime",
                table: "admin_audit_logs",
                column: "ActionTime");

            migrationBuilder.CreateIndex(
                name: "IX_admin_audit_logs_CustomerId",
                table: "admin_audit_logs",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_admin_audit_logs_OperatorId_ActionType",
                table: "admin_audit_logs",
                columns: new[] { "OperatorId", "ActionType" });

            migrationBuilder.CreateIndex(
                name: "IX_admin_audit_logs_ProductId",
                table: "admin_audit_logs",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_admin_audit_logs_TenantId",
                table: "admin_audit_logs",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_business_customers_LegalName_Country",
                table: "business_customers",
                columns: new[] { "LegalName", "Country" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_compliance_evidence_CustomerId",
                table: "compliance_evidence",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_compliance_evidence_EvidenceId",
                table: "compliance_evidence",
                column: "EvidenceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_compliance_evidence_OperatorId",
                table: "compliance_evidence",
                column: "OperatorId");

            migrationBuilder.CreateIndex(
                name: "IX_compliance_evidence_ProductId_TenantId_Status",
                table: "compliance_evidence",
                columns: new[] { "ProductId", "TenantId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_compliance_evidence_TenantId",
                table: "compliance_evidence",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_consent_ledger_EntryId",
                table: "consent_ledger",
                column: "EntryId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_consent_ledger_NoticeId",
                table: "consent_ledger",
                column: "NoticeId");

            migrationBuilder.CreateIndex(
                name: "IX_consent_ledger_OrganizationId",
                table: "consent_ledger",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_consent_ledger_ProcessingActivityId",
                table: "consent_ledger",
                column: "ProcessingActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_consent_ledger_ProductId_DataPrincipalId_ProcessingActivity~",
                table: "consent_ledger",
                columns: new[] { "ProductId", "DataPrincipalId", "ProcessingActivityId", "EventTimestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_consent_ledger_TenantId",
                table: "consent_ledger",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_data_principal_requests_DataPrincipalId_ProductId_RequestTy~",
                table: "data_principal_requests",
                columns: new[] { "DataPrincipalId", "ProductId", "RequestType" });

            migrationBuilder.CreateIndex(
                name: "IX_data_principal_requests_ProductId",
                table: "data_principal_requests",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_data_principal_requests_RequestId",
                table: "data_principal_requests",
                column: "RequestId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_data_principal_requests_TenantId",
                table: "data_principal_requests",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_data_processing_agreements_AgreementId",
                table: "data_processing_agreements",
                column: "AgreementId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_data_processing_agreements_CustomerId_ProductId",
                table: "data_processing_agreements",
                columns: new[] { "CustomerId", "ProductId" });

            migrationBuilder.CreateIndex(
                name: "IX_data_processing_agreements_ProductId",
                table: "data_processing_agreements",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_data_processing_agreements_TenantId",
                table: "data_processing_agreements",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_evidence_exports_ComplianceEvidenceId",
                table: "evidence_exports",
                column: "ComplianceEvidenceId");

            migrationBuilder.CreateIndex(
                name: "IX_evidence_exports_ExportId",
                table: "evidence_exports",
                column: "ExportId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_evidence_exports_GovernmentRequestId_ComplianceEvidenceId",
                table: "evidence_exports",
                columns: new[] { "GovernmentRequestId", "ComplianceEvidenceId" });

            migrationBuilder.CreateIndex(
                name: "IX_government_requests_OperatorId",
                table: "government_requests",
                column: "OperatorId");

            migrationBuilder.CreateIndex(
                name: "IX_government_requests_ProductId_Status",
                table: "government_requests",
                columns: new[] { "ProductId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_government_requests_RequestId",
                table: "government_requests",
                column: "RequestId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_government_requests_TenantId",
                table: "government_requests",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_legal_requirements_ActNumber_RuleSection_EffectiveDate_Prod~",
                table: "legal_requirements",
                columns: new[] { "ActNumber", "RuleSection", "EffectiveDate", "ProductId" });

            migrationBuilder.CreateIndex(
                name: "IX_legal_requirements_ProductId",
                table: "legal_requirements",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_legal_requirements_TenantId",
                table: "legal_requirements",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_personal_data_breaches_BreachReference",
                table: "personal_data_breaches",
                column: "BreachReference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_personal_data_breaches_SecurityIncidentId",
                table: "personal_data_breaches",
                column: "SecurityIncidentId");

            migrationBuilder.CreateIndex(
                name: "IX_privacy_notice_registry_ProductId_Version_Language_TenantId",
                table: "privacy_notice_registry",
                columns: new[] { "ProductId", "Version", "Language", "TenantId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_privacy_notice_registry_TenantId",
                table: "privacy_notice_registry",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_processing_activities_OrganizationId",
                table: "processing_activities",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_processing_activities_ProductId_Name_OrganizationId",
                table: "processing_activities",
                columns: new[] { "ProductId", "Name", "OrganizationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_processing_activities_TenantId",
                table: "processing_activities",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_subprocessor_registry_DataProcessingAgreementId_Subprocesso~",
                table: "subprocessor_registry",
                columns: new[] { "DataProcessingAgreementId", "SubprocessorOrganizationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_subprocessor_registry_SubprocessorOrganizationId",
                table: "subprocessor_registry",
                column: "SubprocessorOrganizationId");

            migrationBuilder.AddForeignKey(
                name: "FK_security_incidents_operator_profiles_OperatorId",
                table: "security_incidents",
                column: "OperatorId",
                principalTable: "operator_profiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_security_incidents_product_registry_ProductId",
                table: "security_incidents",
                column: "ProductId",
                principalTable: "product_registry",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_security_incidents_operator_profiles_OperatorId",
                table: "security_incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_security_incidents_product_registry_ProductId",
                table: "security_incidents");

            migrationBuilder.DropTable(
                name: "admin_audit_logs");

            migrationBuilder.DropTable(
                name: "consent_ledger");

            migrationBuilder.DropTable(
                name: "data_principal_requests");

            migrationBuilder.DropTable(
                name: "evidence_exports");

            migrationBuilder.DropTable(
                name: "legal_requirements");

            migrationBuilder.DropTable(
                name: "personal_data_breaches");

            migrationBuilder.DropTable(
                name: "privacy_notice_registry");

            migrationBuilder.DropTable(
                name: "subprocessor_registry");

            migrationBuilder.DropTable(
                name: "processing_activities");

            migrationBuilder.DropTable(
                name: "compliance_evidence");

            migrationBuilder.DropTable(
                name: "government_requests");

            migrationBuilder.DropTable(
                name: "data_processing_agreements");

            migrationBuilder.DropTable(
                name: "operator_profiles");

            migrationBuilder.DropTable(
                name: "business_customers");

            migrationBuilder.DropIndex(
                name: "IX_security_incidents_OperatorId",
                table: "security_incidents");

            migrationBuilder.DropIndex(
                name: "IX_security_incidents_ProductId",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "AffectedDataPrincipals",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "BoardNotificationMade",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "BoardNotificationTime",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "DataCategoriesInvolved",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "IncidentId",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "NotificationStatus",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "OccurrenceTime",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "OperatorId",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "PersonalDataInvolved",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "RecordsAffected",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "RegulatoryNotificationTime",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "RegulatoryReferenceNumber",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "RemediationActions",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "RootCauseAnalysis",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "HoldAppliedAt",
                table: "retention_policies");

            migrationBuilder.DropColumn(
                name: "HoldAppliedBy",
                table: "retention_policies");

            migrationBuilder.DropColumn(
                name: "HoldLiftedAt",
                table: "retention_policies");

            migrationBuilder.DropColumn(
                name: "HoldReason",
                table: "retention_policies");

            migrationBuilder.DropColumn(
                name: "LegalHold",
                table: "retention_policies");

            migrationBuilder.DropColumn(
                name: "ProcessingPurpose",
                table: "retention_policies");

            migrationBuilder.DropColumn(
                name: "DataStorageLocation",
                table: "product_registry");

            migrationBuilder.DropColumn(
                name: "DefaultRetentionPeriod",
                table: "product_registry");

            migrationBuilder.DropColumn(
                name: "DpdpComplianceStatus",
                table: "product_registry");

            migrationBuilder.DropColumn(
                name: "IntegrationStatus",
                table: "product_registry");

            migrationBuilder.DropColumn(
                name: "LegalRole",
                table: "product_registry");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "product_registry");

            migrationBuilder.DropColumn(
                name: "PrivacyNoticeVersion",
                table: "product_registry");

            migrationBuilder.DropColumn(
                name: "ProductDomain",
                table: "product_registry");

            migrationBuilder.DropColumn(
                name: "ProductType",
                table: "product_registry");

            migrationBuilder.DropColumn(
                name: "ConsentObtained",
                table: "data_inventory");

            migrationBuilder.RenameColumn(
                name: "RegulatoryNotificationMade",
                table: "security_incidents",
                newName: "IsActive");

            migrationBuilder.RenameColumn(
                name: "DiscoveryTime",
                table: "security_incidents",
                newName: "DetectedAt");

            migrationBuilder.RenameColumn(
                name: "ContainmentMeasures",
                table: "security_incidents",
                newName: "FollowUp");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "security_incidents",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30);

            migrationBuilder.Sql(
                """
                UPDATE security_incidents
                SET "LegacyProductId" = COALESCE("LegacyProductId", "ProductId"::text, '')
                WHERE "LegacyProductId" IS NULL;
                """);

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "security_incidents");

            migrationBuilder.RenameColumn(
                name: "LegacyProductId",
                table: "security_incidents",
                newName: "ProductId");

            migrationBuilder.AlterColumn<string>(
                name: "ProductId",
                table: "security_incidents",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "IncidentType",
                table: "security_incidents",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "security_incidents",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ActionsTaken",
                table: "security_incidents",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Actor",
                table: "security_incidents",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CorrelationId",
                table: "security_incidents",
                type: "character varying(36)",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InvolvedIpHash",
                table: "security_incidents",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Severity",
                table: "security_incidents",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "LegalBasis",
                table: "data_inventory",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true);
        }
    }
}
