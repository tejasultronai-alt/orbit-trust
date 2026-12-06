using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Orbit.Trust.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCompliancePackArchitecture : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_api_client_credentials_product_registry_ProductId",
                table: "api_client_credentials");

            migrationBuilder.DropForeignKey(
                name: "FK_api_client_credentials_tenants_TenantId",
                table: "api_client_credentials");

            migrationBuilder.DropForeignKey(
                name: "FK_consent_records_consent_notices_NoticeId",
                table: "consent_records");

            migrationBuilder.DropForeignKey(
                name: "FK_consent_records_tenants_TenantId",
                table: "consent_records");

            migrationBuilder.DropForeignKey(
                name: "FK_consent_withdrawals_consent_records_ConsentRecordId",
                table: "consent_withdrawals");

            migrationBuilder.DropForeignKey(
                name: "FK_data_inventory_product_registry_ProductId",
                table: "data_inventory");

            migrationBuilder.DropForeignKey(
                name: "FK_data_inventory_retention_policies_RetentionPolicyId",
                table: "data_inventory");

            migrationBuilder.DropForeignKey(
                name: "FK_data_inventory_tenants_TenantId",
                table: "data_inventory");

            migrationBuilder.DropForeignKey(
                name: "FK_data_processors_product_registry_ProductId",
                table: "data_processors");

            migrationBuilder.DropForeignKey(
                name: "FK_data_processors_tenants_TenantId",
                table: "data_processors");

            migrationBuilder.DropForeignKey(
                name: "FK_GrievanceCase_user_identities_UserId",
                table: "GrievanceCase");

            migrationBuilder.DropForeignKey(
                name: "FK_organizations_tenants_TenantId",
                table: "organizations");

            migrationBuilder.DropForeignKey(
                name: "FK_privacy_requests_tenants_TenantId",
                table: "privacy_requests");

            migrationBuilder.DropForeignKey(
                name: "FK_retention_policies_product_registry_ProductId",
                table: "retention_policies");

            migrationBuilder.DropForeignKey(
                name: "FK_retention_policies_tenants_TenantId",
                table: "retention_policies");

            migrationBuilder.DropForeignKey(
                name: "FK_roles_permissions_PermissionCode",
                table: "roles");

            migrationBuilder.DropForeignKey(
                name: "FK_security_incidents_operator_profiles_OperatorId",
                table: "security_incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_security_incidents_product_registry_ProductId",
                table: "security_incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_security_incidents_tenants_TenantId",
                table: "security_incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_service_clients_product_registry_ProductId",
                table: "service_clients");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRole_roles_RoleId",
                table: "UserRole");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRole_user_identities_UserId",
                table: "UserRole");

            migrationBuilder.DropIndex(
                name: "IX_subprocessor_registry_DataProcessingAgreementId_Subprocesso~",
                table: "subprocessor_registry");

            migrationBuilder.DropIndex(
                name: "IX_service_clients_ClientId_ProductCode",
                table: "service_clients");

            migrationBuilder.DropIndex(
                name: "IX_roles_PermissionCode",
                table: "roles");

            migrationBuilder.DropIndex(
                name: "IX_retention_policies_ProductId_TenantId_DataCategory",
                table: "retention_policies");

            migrationBuilder.DropIndex(
                name: "IX_privacy_requests_RequestId_ProductCode_TenantId",
                table: "privacy_requests");

            migrationBuilder.DropIndex(
                name: "IX_privacy_requests_UserId_ProductCode_TenantId_RequestType",
                table: "privacy_requests");

            migrationBuilder.DropIndex(
                name: "IX_privacy_notice_registry_ProductId_Version_Language_TenantId",
                table: "privacy_notice_registry");

            migrationBuilder.DropPrimaryKey(
                name: "PK_permissions",
                table: "permissions");

            migrationBuilder.DropIndex(
                name: "IX_legal_requirements_ActNumber_RuleSection_EffectiveDate_Prod~",
                table: "legal_requirements");

            migrationBuilder.DropIndex(
                name: "IX_government_requests_ProductId_Status",
                table: "government_requests");

            migrationBuilder.DropIndex(
                name: "IX_evidence_exports_GovernmentRequestId_ComplianceEvidenceId",
                table: "evidence_exports");

            migrationBuilder.DropIndex(
                name: "IX_data_processing_agreements_CustomerId_ProductId",
                table: "data_processing_agreements");

            migrationBuilder.DropIndex(
                name: "IX_data_principal_requests_DataPrincipalId_ProductId_RequestTy~",
                table: "data_principal_requests");

            migrationBuilder.DropIndex(
                name: "IX_data_inventory_ProductId_TenantId_DataCategory_ProcessingPu~",
                table: "data_inventory");

            migrationBuilder.DropIndex(
                name: "IX_consent_records_UserId_NoticeId_ProductCode_TenantId",
                table: "consent_records");

            migrationBuilder.DropIndex(
                name: "IX_consent_notices_ProductCode_Version_TenantId",
                table: "consent_notices");

            migrationBuilder.DropIndex(
                name: "IX_consent_ledger_ProductId_DataPrincipalId_ProcessingActivity~",
                table: "consent_ledger");

            migrationBuilder.DropIndex(
                name: "IX_compliance_evidence_ProductId_TenantId_Status",
                table: "compliance_evidence");

            migrationBuilder.DropIndex(
                name: "IX_business_customers_LegalName_Country",
                table: "business_customers");

            migrationBuilder.DropIndex(
                name: "IX_api_client_credentials_ClientId_ProductCode",
                table: "api_client_credentials");

            migrationBuilder.DropIndex(
                name: "IX_admin_audit_logs_OperatorId_ActionType",
                table: "admin_audit_logs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserRole",
                table: "UserRole");

            migrationBuilder.DropIndex(
                name: "IX_UserRole_UserId",
                table: "UserRole");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GrievanceCase",
                table: "GrievanceCase");

            migrationBuilder.DropColumn(
                name: "AssignedRoles",
                table: "user_identities");

            migrationBuilder.DropColumn(
                name: "Department",
                table: "user_identities");

            migrationBuilder.DropColumn(
                name: "DirectPermissions",
                table: "user_identities");

            migrationBuilder.DropColumn(
                name: "ProductCode",
                table: "service_clients");

            migrationBuilder.DropColumn(
                name: "PermissionCode",
                table: "roles");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "organizations");

            migrationBuilder.RenameTable(
                name: "UserRole",
                newName: "user_roles");

            migrationBuilder.RenameTable(
                name: "GrievanceCase",
                newName: "grievance_cases");

            migrationBuilder.RenameColumn(
                name: "OwnerId",
                table: "product_registry",
                newName: "OrganizationId");

            migrationBuilder.RenameColumn(
                name: "Type",
                table: "organizations",
                newName: "TaxId");

            migrationBuilder.RenameIndex(
                name: "IX_UserRole_RoleId",
                table: "user_roles",
                newName: "IX_user_roles_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_GrievanceCase_UserId",
                table: "grievance_cases",
                newName: "IX_grievance_cases_UserId");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "user_identities",
                type: "boolean",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastLoginAt",
                table: "user_identities",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProviderName",
                table: "user_identities",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "subprocessor_registry",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "service_clients",
                type: "boolean",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "service_clients",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId1",
                table: "service_clients",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ProductRegistryId",
                table: "service_clients",
                type: "uuid",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "security_incidents",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "PENDING_INVESTIGATION",
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30);

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "security_incidents",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ProductRegistryId",
                table: "security_incidents",
                type: "uuid",
                nullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "roles",
                type: "boolean",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "roles",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "PermissionId",
                table: "roles",
                type: "uuid",
                nullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "retention_policies",
                type: "boolean",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "retention_policies",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ProductRegistryId",
                table: "retention_policies",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId1",
                table: "retention_policies",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ProductRegistryId",
                table: "processing_activities",
                type: "uuid",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "privacy_requests",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "REQUESTED",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "privacy_requests",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ProductId",
                table: "privacy_requests",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId1",
                table: "privacy_requests",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "privacy_notice_registry",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ProductRegistryId",
                table: "privacy_notice_registry",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "personal_data_breaches",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "permissions",
                type: "boolean",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "permissions",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "permissions",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "organizations",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BusinessRegistrationNumber",
                table: "organizations",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactEmail",
                table: "organizations",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactPhone",
                table: "organizations",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LegalName",
                table: "organizations",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LegalType",
                table: "organizations",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LogoUrl",
                table: "organizations",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OwnerId",
                table: "organizations",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Settings",
                table: "organizations",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "organizations",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "active");

            migrationBuilder.AddColumn<DateTime>(
                name: "SuspendedAt",
                table: "organizations",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SuspensionReason",
                table: "organizations",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId1",
                table: "organizations",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Website",
                table: "organizations",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "legal_requirements",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "LegalFrameworkId",
                table: "legal_requirements",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "legal_requirements",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ProductRegistryId",
                table: "legal_requirements",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequirementCode",
                table: "legal_requirements",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "legal_requirements",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedAt",
                table: "government_requests",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ApprovedBy",
                table: "government_requests",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "government_requests",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "government_requests",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "government_requests",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "government_requests",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "evidence_exports",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "UserIdentityId",
                table: "evidence_exports",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserIdentityId1",
                table: "evidence_exports",
                type: "uuid",
                nullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "data_processors",
                type: "boolean",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "data_processors",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId1",
                table: "data_processors",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "data_processing_agreements",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "data_processing_agreements",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "data_processing_agreements",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "data_principal_requests",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "data_inventory",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ProductRegistryId",
                table: "data_inventory",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId1",
                table: "data_inventory",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "consent_withdrawals",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ConsentNoticeId",
                table: "consent_records",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "consent_records",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "consent_records",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ProductId",
                table: "consent_records",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId1",
                table: "consent_records",
                type: "uuid",
                nullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "consent_purposes",
                type: "boolean",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "consent_purposes",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<bool>(
                name: "IsCurrent",
                table: "consent_notices",
                type: "boolean",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "consent_notices",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ProductId",
                table: "consent_notices",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "consent_events",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "compliance_evidence",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ProductRegistryId",
                table: "compliance_evidence",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "compliance_evidence",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "UserIdentityId",
                table: "compliance_evidence",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "business_customers",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ProductId",
                table: "business_customers",
                type: "uuid",
                nullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "api_client_credentials",
                type: "boolean",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "api_client_credentials",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "admin_audit_logs",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "UserIdentityId",
                table: "admin_audit_logs",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "user_roles",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "RoleId1",
                table: "user_roles",
                type: "uuid",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "grievance_cases",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "open",
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "grievance_cases",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "UserIdentityId",
                table: "grievance_cases",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_permissions",
                table: "permissions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_user_roles",
                table: "user_roles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_grievance_cases",
                table: "grievance_cases",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "applicability_assessments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalRequirementId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: true),
                    ProcessingActivityId = table.Column<Guid>(type: "uuid", nullable: true),
                    AssessmentResult = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "PENDING_ASSESSMENT"),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    LegalBasis = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    FactorsConsidered = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ExemptionsClaimed = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    AssessedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AssessedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalReviewCompleted = table.Column<bool>(type: "boolean", nullable: false),
                    LegalReviewedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LegalReviewedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    NextReviewDue = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_applicability_assessments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_applicability_assessments_legal_requirements_LegalRequireme~",
                        column: x => x.LegalRequirementId,
                        principalTable: "legal_requirements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_applicability_assessments_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_applicability_assessments_processing_activities_ProcessingA~",
                        column: x => x.ProcessingActivityId,
                        principalTable: "processing_activities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_applicability_assessments_product_registry_ProductId",
                        column: x => x.ProductId,
                        principalTable: "product_registry",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "compliance_evidence_requirements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalRequirementId = table.Column<Guid>(type: "uuid", nullable: false),
                    EvidenceType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ExpectedFormat = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    IsMandatory = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CollectionFrequency = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    RetentionPeriod = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    GenerationEndpoint = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    IsAutoGeneratable = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_compliance_evidence_requirements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_compliance_evidence_requirements_legal_requirements_LegalRe~",
                        column: x => x.LegalRequirementId,
                        principalTable: "legal_requirements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "compliance_mappings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalRequirementId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: true),
                    SoftwareCapability = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ApiEndpoint = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    OperationalProcess = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    EvidenceType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ImplementationStatus = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "not_implemented"),
                    VerificationStatus = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "not_verified"),
                    ImplementedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    VerifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    VerifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ImplementationNotes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_compliance_mappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_compliance_mappings_legal_requirements_LegalRequirementId",
                        column: x => x.LegalRequirementId,
                        principalTable: "legal_requirements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_compliance_mappings_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "compliance_review_history",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalRequirementId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReviewType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    PreviousStatus = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    NewStatus = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Findings = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    GapsIdentified = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    RemediationActions = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ReviewedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ReviewedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    NextReviewDue = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_compliance_review_history", x => x.Id);
                    table.ForeignKey(
                        name: "FK_compliance_review_history_legal_requirements_LegalRequireme~",
                        column: x => x.LegalRequirementId,
                        principalTable: "legal_requirements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_compliance_review_history_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "jurisdiction_registry",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ParentJurisdictionId = table.Column<Guid>(type: "uuid", nullable: true),
                    Alpha3Code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    NumericCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    OfficialLanguages = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jurisdiction_registry", x => x.Id);
                    table.ForeignKey(
                        name: "FK_jurisdiction_registry_jurisdiction_registry_ParentJurisdict~",
                        column: x => x.ParentJurisdictionId,
                        principalTable: "jurisdiction_registry",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "organization_invitations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Role = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Permissions = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    TokenHash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "pending"),
                    InvitedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AcceptedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RevokedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    OrganizationId1 = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_organization_invitations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_organization_invitations_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_organization_invitations_organizations_OrganizationId1",
                        column: x => x.OrganizationId1,
                        principalTable: "organizations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "organization_memberships",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Role = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Permissions = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "active"),
                    InvitedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActivatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RevokedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    OrganizationId1 = table.Column<Guid>(type: "uuid", nullable: true),
                    UserIdentityId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_organization_memberships", x => x.Id);
                    table.ForeignKey(
                        name: "FK_organization_memberships_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_organization_memberships_organizations_OrganizationId1",
                        column: x => x.OrganizationId1,
                        principalTable: "organizations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_organization_memberships_user_identities_UserId",
                        column: x => x.UserId,
                        principalTable: "user_identities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_organization_memberships_user_identities_UserIdentityId",
                        column: x => x.UserIdentityId,
                        principalTable: "user_identities",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "organization_settings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Key = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Value = table.Column<string>(type: "jsonb", nullable: false),
                    Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsEditable = table.Column<bool>(type: "boolean", nullable: false),
                    RequiresOwnerApproval = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_organization_settings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_organization_settings_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "compliance_packs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    JurisdictionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Version = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    IsEnabled = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsCorePack = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    MinimumOrbitTrustVersion = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Maintainer = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    SourceUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    License = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_compliance_packs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_compliance_packs_jurisdiction_registry_JurisdictionId",
                        column: x => x.JurisdictionId,
                        principalTable: "jurisdiction_registry",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "legal_framework_registry",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    JurisdictionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Citation = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    EnactmentDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PublicationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SourceUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    IsInForce = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_legal_framework_registry", x => x.Id);
                    table.ForeignKey(
                        name: "FK_legal_framework_registry_jurisdiction_registry_Jurisdiction~",
                        column: x => x.JurisdictionId,
                        principalTable: "jurisdiction_registry",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "organization_compliance_packs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompliancePackId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsEnabled = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    Configuration = table.Column<string>(type: "jsonb", nullable: true),
                    EnabledBy = table.Column<Guid>(type: "uuid", nullable: true),
                    EnabledAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DisabledBy = table.Column<Guid>(type: "uuid", nullable: true),
                    DisabledAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DisableReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_organization_compliance_packs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_organization_compliance_packs_compliance_packs_CompliancePa~",
                        column: x => x.CompliancePackId,
                        principalTable: "compliance_packs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_organization_compliance_packs_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "legal_amendments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalFrameworkId = table.Column<Guid>(type: "uuid", nullable: false),
                    AmendmentNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Title = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    GazetteReference = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    SourceUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    PublicationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EffectiveDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ChangesSummary = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    IsProcessed = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    ProcessedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ProcessedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_legal_amendments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_legal_amendments_legal_framework_registry_LegalFrameworkId",
                        column: x => x.LegalFrameworkId,
                        principalTable: "legal_framework_registry",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "legal_effective_dates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalFrameworkId = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalRequirementId = table.Column<Guid>(type: "uuid", nullable: true),
                    ProvisionReference = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CommencementNotification = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    GazetteReference = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    SourceUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    EffectiveDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsEffective = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    ApplicabilityCondition = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LegalRequirementId1 = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_legal_effective_dates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_legal_effective_dates_legal_framework_registry_LegalFramewo~",
                        column: x => x.LegalFrameworkId,
                        principalTable: "legal_framework_registry",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_legal_effective_dates_legal_requirements_LegalRequirementId",
                        column: x => x.LegalRequirementId,
                        principalTable: "legal_requirements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_legal_effective_dates_legal_requirements_LegalRequirementId1",
                        column: x => x.LegalRequirementId1,
                        principalTable: "legal_requirements",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "legal_source_documents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    JurisdictionId = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalFrameworkId = table.Column<Guid>(type: "uuid", nullable: true),
                    DocumentType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Reference = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Title = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    PublicationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EffectiveDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    GazetteUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    SourceUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    FilePath = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Sha256Hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    Language = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Summary = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    IsVerified = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    VerifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    VerifiedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_legal_source_documents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_legal_source_documents_jurisdiction_registry_JurisdictionId",
                        column: x => x.JurisdictionId,
                        principalTable: "jurisdiction_registry",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_legal_source_documents_legal_framework_registry_LegalFramew~",
                        column: x => x.LegalFrameworkId,
                        principalTable: "legal_framework_registry",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_subprocessor_registry_DataProcessingAgreementId_Subprocesso~",
                table: "subprocessor_registry",
                columns: new[] { "DataProcessingAgreementId", "SubprocessorOrganizationId", "OrganizationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_subprocessor_registry_OrganizationId",
                table: "subprocessor_registry",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_service_clients_ClientId_OrganizationId",
                table: "service_clients",
                columns: new[] { "ClientId", "OrganizationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_service_clients_OrganizationId",
                table: "service_clients",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_service_clients_OrganizationId1",
                table: "service_clients",
                column: "OrganizationId1");

            migrationBuilder.CreateIndex(
                name: "IX_service_clients_ProductRegistryId",
                table: "service_clients",
                column: "ProductRegistryId");

            migrationBuilder.CreateIndex(
                name: "IX_security_incidents_OrganizationId",
                table: "security_incidents",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_security_incidents_ProductRegistryId",
                table: "security_incidents",
                column: "ProductRegistryId");

            migrationBuilder.CreateIndex(
                name: "IX_roles_OrganizationId",
                table: "roles",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_roles_PermissionId",
                table: "roles",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_retention_policies_OrganizationId",
                table: "retention_policies",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_retention_policies_ProductId_TenantId_DataCategory_Organiza~",
                table: "retention_policies",
                columns: new[] { "ProductId", "TenantId", "DataCategory", "OrganizationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_retention_policies_ProductRegistryId",
                table: "retention_policies",
                column: "ProductRegistryId");

            migrationBuilder.CreateIndex(
                name: "IX_retention_policies_TenantId1",
                table: "retention_policies",
                column: "TenantId1");

            migrationBuilder.CreateIndex(
                name: "IX_product_registry_OrganizationId",
                table: "product_registry",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_processing_activities_ProductRegistryId",
                table: "processing_activities",
                column: "ProductRegistryId");

            migrationBuilder.CreateIndex(
                name: "IX_privacy_requests_OrganizationId",
                table: "privacy_requests",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_privacy_requests_ProductId",
                table: "privacy_requests",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_privacy_requests_RequestId_ProductCode_TenantId_Organizatio~",
                table: "privacy_requests",
                columns: new[] { "RequestId", "ProductCode", "TenantId", "OrganizationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_privacy_requests_TenantId1",
                table: "privacy_requests",
                column: "TenantId1");

            migrationBuilder.CreateIndex(
                name: "IX_privacy_requests_UserId_ProductCode_TenantId_OrganizationId~",
                table: "privacy_requests",
                columns: new[] { "UserId", "ProductCode", "TenantId", "OrganizationId", "RequestType" });

            migrationBuilder.CreateIndex(
                name: "IX_privacy_notice_registry_OrganizationId",
                table: "privacy_notice_registry",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_privacy_notice_registry_ProductId_Version_Language_TenantId~",
                table: "privacy_notice_registry",
                columns: new[] { "ProductId", "Version", "Language", "TenantId", "OrganizationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_privacy_notice_registry_ProductRegistryId",
                table: "privacy_notice_registry",
                column: "ProductRegistryId");

            migrationBuilder.CreateIndex(
                name: "IX_personal_data_breaches_OrganizationId",
                table: "personal_data_breaches",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_permissions_OrganizationId",
                table: "permissions",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_organizations_Name",
                table: "organizations",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_organizations_TenantId1",
                table: "organizations",
                column: "TenantId1");

            migrationBuilder.CreateIndex(
                name: "IX_legal_requirements_ActNumber_RuleSection_EffectiveDate_Prod~",
                table: "legal_requirements",
                columns: new[] { "ActNumber", "RuleSection", "EffectiveDate", "ProductId", "OrganizationId" });

            migrationBuilder.CreateIndex(
                name: "IX_legal_requirements_LegalFrameworkId",
                table: "legal_requirements",
                column: "LegalFrameworkId");

            migrationBuilder.CreateIndex(
                name: "IX_legal_requirements_OrganizationId",
                table: "legal_requirements",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_legal_requirements_ProductRegistryId",
                table: "legal_requirements",
                column: "ProductRegistryId");

            migrationBuilder.CreateIndex(
                name: "IX_government_requests_OrganizationId",
                table: "government_requests",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_government_requests_ProductId_Status_OrganizationId",
                table: "government_requests",
                columns: new[] { "ProductId", "Status", "OrganizationId" });

            migrationBuilder.CreateIndex(
                name: "IX_evidence_exports_GovernmentRequestId_ComplianceEvidenceId_O~",
                table: "evidence_exports",
                columns: new[] { "GovernmentRequestId", "ComplianceEvidenceId", "OrganizationId" });

            migrationBuilder.CreateIndex(
                name: "IX_evidence_exports_OrganizationId",
                table: "evidence_exports",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_evidence_exports_UserIdentityId",
                table: "evidence_exports",
                column: "UserIdentityId");

            migrationBuilder.CreateIndex(
                name: "IX_evidence_exports_UserIdentityId1",
                table: "evidence_exports",
                column: "UserIdentityId1");

            migrationBuilder.CreateIndex(
                name: "IX_data_processors_OrganizationId",
                table: "data_processors",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_data_processors_TenantId1",
                table: "data_processors",
                column: "TenantId1");

            migrationBuilder.CreateIndex(
                name: "IX_data_processing_agreements_CustomerId_ProductId_Organizatio~",
                table: "data_processing_agreements",
                columns: new[] { "CustomerId", "ProductId", "OrganizationId" });

            migrationBuilder.CreateIndex(
                name: "IX_data_processing_agreements_OrganizationId",
                table: "data_processing_agreements",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_data_principal_requests_DataPrincipalId_ProductId_RequestTy~",
                table: "data_principal_requests",
                columns: new[] { "DataPrincipalId", "ProductId", "RequestType", "OrganizationId" });

            migrationBuilder.CreateIndex(
                name: "IX_data_principal_requests_OrganizationId",
                table: "data_principal_requests",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_data_inventory_OrganizationId",
                table: "data_inventory",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_data_inventory_ProductId_TenantId_DataCategory_ProcessingPu~",
                table: "data_inventory",
                columns: new[] { "ProductId", "TenantId", "DataCategory", "ProcessingPurpose", "OrganizationId" });

            migrationBuilder.CreateIndex(
                name: "IX_data_inventory_ProductRegistryId",
                table: "data_inventory",
                column: "ProductRegistryId");

            migrationBuilder.CreateIndex(
                name: "IX_data_inventory_TenantId1",
                table: "data_inventory",
                column: "TenantId1");

            migrationBuilder.CreateIndex(
                name: "IX_consent_withdrawals_OrganizationId",
                table: "consent_withdrawals",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_consent_records_ConsentNoticeId",
                table: "consent_records",
                column: "ConsentNoticeId");

            migrationBuilder.CreateIndex(
                name: "IX_consent_records_OrganizationId",
                table: "consent_records",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_consent_records_ProductId",
                table: "consent_records",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_consent_records_TenantId1",
                table: "consent_records",
                column: "TenantId1");

            migrationBuilder.CreateIndex(
                name: "IX_consent_records_UserId_NoticeId_ProductCode_TenantId_Organi~",
                table: "consent_records",
                columns: new[] { "UserId", "NoticeId", "ProductCode", "TenantId", "OrganizationId" },
                unique: true,
                filter: "\"IsActive\" = TRUE");

            migrationBuilder.CreateIndex(
                name: "IX_consent_purposes_OrganizationId",
                table: "consent_purposes",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_consent_notices_OrganizationId",
                table: "consent_notices",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_consent_notices_ProductCode_Version_TenantId_OrganizationId",
                table: "consent_notices",
                columns: new[] { "ProductCode", "Version", "TenantId", "OrganizationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_consent_notices_ProductId",
                table: "consent_notices",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_consent_notices_TenantId",
                table: "consent_notices",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_consent_ledger_ProductId_DataPrincipalId_ProcessingActivity~",
                table: "consent_ledger",
                columns: new[] { "ProductId", "DataPrincipalId", "ProcessingActivityId", "EventTimestamp", "OrganizationId" });

            migrationBuilder.CreateIndex(
                name: "IX_consent_events_OrganizationId",
                table: "consent_events",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_compliance_evidence_OrganizationId",
                table: "compliance_evidence",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_compliance_evidence_ProductId_TenantId_Status_OrganizationId",
                table: "compliance_evidence",
                columns: new[] { "ProductId", "TenantId", "Status", "OrganizationId" });

            migrationBuilder.CreateIndex(
                name: "IX_compliance_evidence_ProductRegistryId",
                table: "compliance_evidence",
                column: "ProductRegistryId");

            migrationBuilder.CreateIndex(
                name: "IX_compliance_evidence_UserIdentityId",
                table: "compliance_evidence",
                column: "UserIdentityId");

            migrationBuilder.CreateIndex(
                name: "IX_business_customers_LegalName_Country_OrganizationId",
                table: "business_customers",
                columns: new[] { "LegalName", "Country", "OrganizationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_business_customers_OrganizationId",
                table: "business_customers",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_business_customers_ProductId",
                table: "business_customers",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_api_client_credentials_ClientId_OrganizationId",
                table: "api_client_credentials",
                columns: new[] { "ClientId", "OrganizationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_api_client_credentials_OrganizationId",
                table: "api_client_credentials",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_admin_audit_logs_OperatorId_ActionType_OrganizationId",
                table: "admin_audit_logs",
                columns: new[] { "OperatorId", "ActionType", "OrganizationId" });

            migrationBuilder.CreateIndex(
                name: "IX_admin_audit_logs_OrganizationId",
                table: "admin_audit_logs",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_admin_audit_logs_UserIdentityId",
                table: "admin_audit_logs",
                column: "UserIdentityId");

            migrationBuilder.CreateIndex(
                name: "IX_user_roles_OrganizationId",
                table: "user_roles",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_user_roles_RoleId1",
                table: "user_roles",
                column: "RoleId1");

            migrationBuilder.CreateIndex(
                name: "IX_user_roles_UserId_RoleId_OrganizationId",
                table: "user_roles",
                columns: new[] { "UserId", "RoleId", "OrganizationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_grievance_cases_OrganizationId",
                table: "grievance_cases",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_grievance_cases_UserIdentityId",
                table: "grievance_cases",
                column: "UserIdentityId");

            migrationBuilder.CreateIndex(
                name: "IX_applicability_assessments_LegalRequirementId",
                table: "applicability_assessments",
                column: "LegalRequirementId");

            migrationBuilder.CreateIndex(
                name: "IX_applicability_assessments_OrganizationId",
                table: "applicability_assessments",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_applicability_assessments_ProcessingActivityId",
                table: "applicability_assessments",
                column: "ProcessingActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_applicability_assessments_ProductId",
                table: "applicability_assessments",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_compliance_evidence_requirements_LegalRequirementId",
                table: "compliance_evidence_requirements",
                column: "LegalRequirementId");

            migrationBuilder.CreateIndex(
                name: "IX_compliance_mappings_LegalRequirementId",
                table: "compliance_mappings",
                column: "LegalRequirementId");

            migrationBuilder.CreateIndex(
                name: "IX_compliance_mappings_OrganizationId",
                table: "compliance_mappings",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_compliance_packs_JurisdictionId",
                table: "compliance_packs",
                column: "JurisdictionId");

            migrationBuilder.CreateIndex(
                name: "IX_compliance_review_history_LegalRequirementId",
                table: "compliance_review_history",
                column: "LegalRequirementId");

            migrationBuilder.CreateIndex(
                name: "IX_compliance_review_history_OrganizationId",
                table: "compliance_review_history",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_jurisdiction_registry_ParentJurisdictionId",
                table: "jurisdiction_registry",
                column: "ParentJurisdictionId");

            migrationBuilder.CreateIndex(
                name: "IX_legal_amendments_LegalFrameworkId",
                table: "legal_amendments",
                column: "LegalFrameworkId");

            migrationBuilder.CreateIndex(
                name: "IX_legal_effective_dates_LegalFrameworkId",
                table: "legal_effective_dates",
                column: "LegalFrameworkId");

            migrationBuilder.CreateIndex(
                name: "IX_legal_effective_dates_LegalRequirementId",
                table: "legal_effective_dates",
                column: "LegalRequirementId");

            migrationBuilder.CreateIndex(
                name: "IX_legal_effective_dates_LegalRequirementId1",
                table: "legal_effective_dates",
                column: "LegalRequirementId1");

            migrationBuilder.CreateIndex(
                name: "IX_legal_framework_registry_JurisdictionId",
                table: "legal_framework_registry",
                column: "JurisdictionId");

            migrationBuilder.CreateIndex(
                name: "IX_legal_source_documents_JurisdictionId",
                table: "legal_source_documents",
                column: "JurisdictionId");

            migrationBuilder.CreateIndex(
                name: "IX_legal_source_documents_LegalFrameworkId",
                table: "legal_source_documents",
                column: "LegalFrameworkId");

            migrationBuilder.CreateIndex(
                name: "IX_organization_compliance_packs_CompliancePackId",
                table: "organization_compliance_packs",
                column: "CompliancePackId");

            migrationBuilder.CreateIndex(
                name: "IX_organization_compliance_packs_OrganizationId_CompliancePack~",
                table: "organization_compliance_packs",
                columns: new[] { "OrganizationId", "CompliancePackId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_organization_invitations_OrganizationId_Email_Status",
                table: "organization_invitations",
                columns: new[] { "OrganizationId", "Email", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_organization_invitations_OrganizationId1",
                table: "organization_invitations",
                column: "OrganizationId1");

            migrationBuilder.CreateIndex(
                name: "IX_organization_invitations_TokenHash",
                table: "organization_invitations",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_organization_memberships_OrganizationId_UserId",
                table: "organization_memberships",
                columns: new[] { "OrganizationId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_organization_memberships_OrganizationId1",
                table: "organization_memberships",
                column: "OrganizationId1");

            migrationBuilder.CreateIndex(
                name: "IX_organization_memberships_UserId",
                table: "organization_memberships",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_organization_memberships_UserIdentityId",
                table: "organization_memberships",
                column: "UserIdentityId");

            migrationBuilder.CreateIndex(
                name: "IX_organization_settings_OrganizationId_Key",
                table: "organization_settings",
                columns: new[] { "OrganizationId", "Key" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_admin_audit_logs_organizations_OrganizationId",
                table: "admin_audit_logs",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_admin_audit_logs_user_identities_UserIdentityId",
                table: "admin_audit_logs",
                column: "UserIdentityId",
                principalTable: "user_identities",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_api_client_credentials_organizations_OrganizationId",
                table: "api_client_credentials",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_api_client_credentials_product_registry_ProductId",
                table: "api_client_credentials",
                column: "ProductId",
                principalTable: "product_registry",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_api_client_credentials_tenants_TenantId",
                table: "api_client_credentials",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_business_customers_organizations_OrganizationId",
                table: "business_customers",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_business_customers_product_registry_ProductId",
                table: "business_customers",
                column: "ProductId",
                principalTable: "product_registry",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_compliance_evidence_organizations_OrganizationId",
                table: "compliance_evidence",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_compliance_evidence_product_registry_ProductRegistryId",
                table: "compliance_evidence",
                column: "ProductRegistryId",
                principalTable: "product_registry",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_compliance_evidence_user_identities_UserIdentityId",
                table: "compliance_evidence",
                column: "UserIdentityId",
                principalTable: "user_identities",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_consent_events_organizations_OrganizationId",
                table: "consent_events",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_consent_notices_organizations_OrganizationId",
                table: "consent_notices",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_consent_notices_product_registry_ProductId",
                table: "consent_notices",
                column: "ProductId",
                principalTable: "product_registry",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_consent_notices_tenants_TenantId",
                table: "consent_notices",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_consent_purposes_organizations_OrganizationId",
                table: "consent_purposes",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_consent_records_consent_notices_ConsentNoticeId",
                table: "consent_records",
                column: "ConsentNoticeId",
                principalTable: "consent_notices",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_consent_records_consent_notices_NoticeId",
                table: "consent_records",
                column: "NoticeId",
                principalTable: "consent_notices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_consent_records_organizations_OrganizationId",
                table: "consent_records",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_consent_records_product_registry_ProductId",
                table: "consent_records",
                column: "ProductId",
                principalTable: "product_registry",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_consent_records_tenants_TenantId",
                table: "consent_records",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_consent_records_tenants_TenantId1",
                table: "consent_records",
                column: "TenantId1",
                principalTable: "tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_consent_withdrawals_consent_records_ConsentRecordId",
                table: "consent_withdrawals",
                column: "ConsentRecordId",
                principalTable: "consent_records",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_consent_withdrawals_organizations_OrganizationId",
                table: "consent_withdrawals",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_data_inventory_organizations_OrganizationId",
                table: "data_inventory",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_data_inventory_product_registry_ProductId",
                table: "data_inventory",
                column: "ProductId",
                principalTable: "product_registry",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_data_inventory_product_registry_ProductRegistryId",
                table: "data_inventory",
                column: "ProductRegistryId",
                principalTable: "product_registry",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_data_inventory_retention_policies_RetentionPolicyId",
                table: "data_inventory",
                column: "RetentionPolicyId",
                principalTable: "retention_policies",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_data_inventory_tenants_TenantId",
                table: "data_inventory",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_data_inventory_tenants_TenantId1",
                table: "data_inventory",
                column: "TenantId1",
                principalTable: "tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_data_principal_requests_organizations_OrganizationId",
                table: "data_principal_requests",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_data_processing_agreements_organizations_OrganizationId",
                table: "data_processing_agreements",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_data_processors_organizations_OrganizationId",
                table: "data_processors",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_data_processors_product_registry_ProductId",
                table: "data_processors",
                column: "ProductId",
                principalTable: "product_registry",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_data_processors_tenants_TenantId",
                table: "data_processors",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_data_processors_tenants_TenantId1",
                table: "data_processors",
                column: "TenantId1",
                principalTable: "tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_evidence_exports_organizations_OrganizationId",
                table: "evidence_exports",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_evidence_exports_user_identities_UserIdentityId",
                table: "evidence_exports",
                column: "UserIdentityId",
                principalTable: "user_identities",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_evidence_exports_user_identities_UserIdentityId1",
                table: "evidence_exports",
                column: "UserIdentityId1",
                principalTable: "user_identities",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_government_requests_organizations_OrganizationId",
                table: "government_requests",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_grievance_cases_organizations_OrganizationId",
                table: "grievance_cases",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_grievance_cases_user_identities_UserId",
                table: "grievance_cases",
                column: "UserId",
                principalTable: "user_identities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_grievance_cases_user_identities_UserIdentityId",
                table: "grievance_cases",
                column: "UserIdentityId",
                principalTable: "user_identities",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_legal_requirements_legal_framework_registry_LegalFrameworkId",
                table: "legal_requirements",
                column: "LegalFrameworkId",
                principalTable: "legal_framework_registry",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_legal_requirements_organizations_OrganizationId",
                table: "legal_requirements",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_legal_requirements_product_registry_ProductRegistryId",
                table: "legal_requirements",
                column: "ProductRegistryId",
                principalTable: "product_registry",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_organizations_tenants_TenantId",
                table: "organizations",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_organizations_tenants_TenantId1",
                table: "organizations",
                column: "TenantId1",
                principalTable: "tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_permissions_organizations_OrganizationId",
                table: "permissions",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_personal_data_breaches_organizations_OrganizationId",
                table: "personal_data_breaches",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_privacy_notice_registry_organizations_OrganizationId",
                table: "privacy_notice_registry",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_privacy_notice_registry_product_registry_ProductRegistryId",
                table: "privacy_notice_registry",
                column: "ProductRegistryId",
                principalTable: "product_registry",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_privacy_requests_organizations_OrganizationId",
                table: "privacy_requests",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_privacy_requests_product_registry_ProductId",
                table: "privacy_requests",
                column: "ProductId",
                principalTable: "product_registry",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_privacy_requests_tenants_TenantId",
                table: "privacy_requests",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_privacy_requests_tenants_TenantId1",
                table: "privacy_requests",
                column: "TenantId1",
                principalTable: "tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_processing_activities_product_registry_ProductRegistryId",
                table: "processing_activities",
                column: "ProductRegistryId",
                principalTable: "product_registry",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_product_registry_organizations_OrganizationId",
                table: "product_registry",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_retention_policies_organizations_OrganizationId",
                table: "retention_policies",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_retention_policies_product_registry_ProductId",
                table: "retention_policies",
                column: "ProductId",
                principalTable: "product_registry",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_retention_policies_product_registry_ProductRegistryId",
                table: "retention_policies",
                column: "ProductRegistryId",
                principalTable: "product_registry",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_retention_policies_tenants_TenantId",
                table: "retention_policies",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_retention_policies_tenants_TenantId1",
                table: "retention_policies",
                column: "TenantId1",
                principalTable: "tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_roles_organizations_OrganizationId",
                table: "roles",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_roles_permissions_PermissionId",
                table: "roles",
                column: "PermissionId",
                principalTable: "permissions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_security_incidents_operator_profiles_OperatorId",
                table: "security_incidents",
                column: "OperatorId",
                principalTable: "operator_profiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_security_incidents_organizations_OrganizationId",
                table: "security_incidents",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_security_incidents_product_registry_ProductId",
                table: "security_incidents",
                column: "ProductId",
                principalTable: "product_registry",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_security_incidents_product_registry_ProductRegistryId",
                table: "security_incidents",
                column: "ProductRegistryId",
                principalTable: "product_registry",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_security_incidents_tenants_TenantId",
                table: "security_incidents",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_service_clients_organizations_OrganizationId",
                table: "service_clients",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_service_clients_organizations_OrganizationId1",
                table: "service_clients",
                column: "OrganizationId1",
                principalTable: "organizations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_service_clients_product_registry_ProductId",
                table: "service_clients",
                column: "ProductId",
                principalTable: "product_registry",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_service_clients_product_registry_ProductRegistryId",
                table: "service_clients",
                column: "ProductRegistryId",
                principalTable: "product_registry",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_subprocessor_registry_organizations_OrganizationId",
                table: "subprocessor_registry",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_user_roles_organizations_OrganizationId",
                table: "user_roles",
                column: "OrganizationId",
                principalTable: "organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_user_roles_roles_RoleId",
                table: "user_roles",
                column: "RoleId",
                principalTable: "roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_user_roles_roles_RoleId1",
                table: "user_roles",
                column: "RoleId1",
                principalTable: "roles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_user_roles_user_identities_UserId",
                table: "user_roles",
                column: "UserId",
                principalTable: "user_identities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_admin_audit_logs_organizations_OrganizationId",
                table: "admin_audit_logs");

            migrationBuilder.DropForeignKey(
                name: "FK_admin_audit_logs_user_identities_UserIdentityId",
                table: "admin_audit_logs");

            migrationBuilder.DropForeignKey(
                name: "FK_api_client_credentials_organizations_OrganizationId",
                table: "api_client_credentials");

            migrationBuilder.DropForeignKey(
                name: "FK_api_client_credentials_product_registry_ProductId",
                table: "api_client_credentials");

            migrationBuilder.DropForeignKey(
                name: "FK_api_client_credentials_tenants_TenantId",
                table: "api_client_credentials");

            migrationBuilder.DropForeignKey(
                name: "FK_business_customers_organizations_OrganizationId",
                table: "business_customers");

            migrationBuilder.DropForeignKey(
                name: "FK_business_customers_product_registry_ProductId",
                table: "business_customers");

            migrationBuilder.DropForeignKey(
                name: "FK_compliance_evidence_organizations_OrganizationId",
                table: "compliance_evidence");

            migrationBuilder.DropForeignKey(
                name: "FK_compliance_evidence_product_registry_ProductRegistryId",
                table: "compliance_evidence");

            migrationBuilder.DropForeignKey(
                name: "FK_compliance_evidence_user_identities_UserIdentityId",
                table: "compliance_evidence");

            migrationBuilder.DropForeignKey(
                name: "FK_consent_events_organizations_OrganizationId",
                table: "consent_events");

            migrationBuilder.DropForeignKey(
                name: "FK_consent_notices_organizations_OrganizationId",
                table: "consent_notices");

            migrationBuilder.DropForeignKey(
                name: "FK_consent_notices_product_registry_ProductId",
                table: "consent_notices");

            migrationBuilder.DropForeignKey(
                name: "FK_consent_notices_tenants_TenantId",
                table: "consent_notices");

            migrationBuilder.DropForeignKey(
                name: "FK_consent_purposes_organizations_OrganizationId",
                table: "consent_purposes");

            migrationBuilder.DropForeignKey(
                name: "FK_consent_records_consent_notices_ConsentNoticeId",
                table: "consent_records");

            migrationBuilder.DropForeignKey(
                name: "FK_consent_records_consent_notices_NoticeId",
                table: "consent_records");

            migrationBuilder.DropForeignKey(
                name: "FK_consent_records_organizations_OrganizationId",
                table: "consent_records");

            migrationBuilder.DropForeignKey(
                name: "FK_consent_records_product_registry_ProductId",
                table: "consent_records");

            migrationBuilder.DropForeignKey(
                name: "FK_consent_records_tenants_TenantId",
                table: "consent_records");

            migrationBuilder.DropForeignKey(
                name: "FK_consent_records_tenants_TenantId1",
                table: "consent_records");

            migrationBuilder.DropForeignKey(
                name: "FK_consent_withdrawals_consent_records_ConsentRecordId",
                table: "consent_withdrawals");

            migrationBuilder.DropForeignKey(
                name: "FK_consent_withdrawals_organizations_OrganizationId",
                table: "consent_withdrawals");

            migrationBuilder.DropForeignKey(
                name: "FK_data_inventory_organizations_OrganizationId",
                table: "data_inventory");

            migrationBuilder.DropForeignKey(
                name: "FK_data_inventory_product_registry_ProductId",
                table: "data_inventory");

            migrationBuilder.DropForeignKey(
                name: "FK_data_inventory_product_registry_ProductRegistryId",
                table: "data_inventory");

            migrationBuilder.DropForeignKey(
                name: "FK_data_inventory_retention_policies_RetentionPolicyId",
                table: "data_inventory");

            migrationBuilder.DropForeignKey(
                name: "FK_data_inventory_tenants_TenantId",
                table: "data_inventory");

            migrationBuilder.DropForeignKey(
                name: "FK_data_inventory_tenants_TenantId1",
                table: "data_inventory");

            migrationBuilder.DropForeignKey(
                name: "FK_data_principal_requests_organizations_OrganizationId",
                table: "data_principal_requests");

            migrationBuilder.DropForeignKey(
                name: "FK_data_processing_agreements_organizations_OrganizationId",
                table: "data_processing_agreements");

            migrationBuilder.DropForeignKey(
                name: "FK_data_processors_organizations_OrganizationId",
                table: "data_processors");

            migrationBuilder.DropForeignKey(
                name: "FK_data_processors_product_registry_ProductId",
                table: "data_processors");

            migrationBuilder.DropForeignKey(
                name: "FK_data_processors_tenants_TenantId",
                table: "data_processors");

            migrationBuilder.DropForeignKey(
                name: "FK_data_processors_tenants_TenantId1",
                table: "data_processors");

            migrationBuilder.DropForeignKey(
                name: "FK_evidence_exports_organizations_OrganizationId",
                table: "evidence_exports");

            migrationBuilder.DropForeignKey(
                name: "FK_evidence_exports_user_identities_UserIdentityId",
                table: "evidence_exports");

            migrationBuilder.DropForeignKey(
                name: "FK_evidence_exports_user_identities_UserIdentityId1",
                table: "evidence_exports");

            migrationBuilder.DropForeignKey(
                name: "FK_government_requests_organizations_OrganizationId",
                table: "government_requests");

            migrationBuilder.DropForeignKey(
                name: "FK_grievance_cases_organizations_OrganizationId",
                table: "grievance_cases");

            migrationBuilder.DropForeignKey(
                name: "FK_grievance_cases_user_identities_UserId",
                table: "grievance_cases");

            migrationBuilder.DropForeignKey(
                name: "FK_grievance_cases_user_identities_UserIdentityId",
                table: "grievance_cases");

            migrationBuilder.DropForeignKey(
                name: "FK_legal_requirements_legal_framework_registry_LegalFrameworkId",
                table: "legal_requirements");

            migrationBuilder.DropForeignKey(
                name: "FK_legal_requirements_organizations_OrganizationId",
                table: "legal_requirements");

            migrationBuilder.DropForeignKey(
                name: "FK_legal_requirements_product_registry_ProductRegistryId",
                table: "legal_requirements");

            migrationBuilder.DropForeignKey(
                name: "FK_organizations_tenants_TenantId",
                table: "organizations");

            migrationBuilder.DropForeignKey(
                name: "FK_organizations_tenants_TenantId1",
                table: "organizations");

            migrationBuilder.DropForeignKey(
                name: "FK_permissions_organizations_OrganizationId",
                table: "permissions");

            migrationBuilder.DropForeignKey(
                name: "FK_personal_data_breaches_organizations_OrganizationId",
                table: "personal_data_breaches");

            migrationBuilder.DropForeignKey(
                name: "FK_privacy_notice_registry_organizations_OrganizationId",
                table: "privacy_notice_registry");

            migrationBuilder.DropForeignKey(
                name: "FK_privacy_notice_registry_product_registry_ProductRegistryId",
                table: "privacy_notice_registry");

            migrationBuilder.DropForeignKey(
                name: "FK_privacy_requests_organizations_OrganizationId",
                table: "privacy_requests");

            migrationBuilder.DropForeignKey(
                name: "FK_privacy_requests_product_registry_ProductId",
                table: "privacy_requests");

            migrationBuilder.DropForeignKey(
                name: "FK_privacy_requests_tenants_TenantId",
                table: "privacy_requests");

            migrationBuilder.DropForeignKey(
                name: "FK_privacy_requests_tenants_TenantId1",
                table: "privacy_requests");

            migrationBuilder.DropForeignKey(
                name: "FK_processing_activities_product_registry_ProductRegistryId",
                table: "processing_activities");

            migrationBuilder.DropForeignKey(
                name: "FK_product_registry_organizations_OrganizationId",
                table: "product_registry");

            migrationBuilder.DropForeignKey(
                name: "FK_retention_policies_organizations_OrganizationId",
                table: "retention_policies");

            migrationBuilder.DropForeignKey(
                name: "FK_retention_policies_product_registry_ProductId",
                table: "retention_policies");

            migrationBuilder.DropForeignKey(
                name: "FK_retention_policies_product_registry_ProductRegistryId",
                table: "retention_policies");

            migrationBuilder.DropForeignKey(
                name: "FK_retention_policies_tenants_TenantId",
                table: "retention_policies");

            migrationBuilder.DropForeignKey(
                name: "FK_retention_policies_tenants_TenantId1",
                table: "retention_policies");

            migrationBuilder.DropForeignKey(
                name: "FK_roles_organizations_OrganizationId",
                table: "roles");

            migrationBuilder.DropForeignKey(
                name: "FK_roles_permissions_PermissionId",
                table: "roles");

            migrationBuilder.DropForeignKey(
                name: "FK_security_incidents_operator_profiles_OperatorId",
                table: "security_incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_security_incidents_organizations_OrganizationId",
                table: "security_incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_security_incidents_product_registry_ProductId",
                table: "security_incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_security_incidents_product_registry_ProductRegistryId",
                table: "security_incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_security_incidents_tenants_TenantId",
                table: "security_incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_service_clients_organizations_OrganizationId",
                table: "service_clients");

            migrationBuilder.DropForeignKey(
                name: "FK_service_clients_organizations_OrganizationId1",
                table: "service_clients");

            migrationBuilder.DropForeignKey(
                name: "FK_service_clients_product_registry_ProductId",
                table: "service_clients");

            migrationBuilder.DropForeignKey(
                name: "FK_service_clients_product_registry_ProductRegistryId",
                table: "service_clients");

            migrationBuilder.DropForeignKey(
                name: "FK_subprocessor_registry_organizations_OrganizationId",
                table: "subprocessor_registry");

            migrationBuilder.DropForeignKey(
                name: "FK_user_roles_organizations_OrganizationId",
                table: "user_roles");

            migrationBuilder.DropForeignKey(
                name: "FK_user_roles_roles_RoleId",
                table: "user_roles");

            migrationBuilder.DropForeignKey(
                name: "FK_user_roles_roles_RoleId1",
                table: "user_roles");

            migrationBuilder.DropForeignKey(
                name: "FK_user_roles_user_identities_UserId",
                table: "user_roles");

            migrationBuilder.DropTable(
                name: "applicability_assessments");

            migrationBuilder.DropTable(
                name: "compliance_evidence_requirements");

            migrationBuilder.DropTable(
                name: "compliance_mappings");

            migrationBuilder.DropTable(
                name: "compliance_review_history");

            migrationBuilder.DropTable(
                name: "legal_amendments");

            migrationBuilder.DropTable(
                name: "legal_effective_dates");

            migrationBuilder.DropTable(
                name: "legal_source_documents");

            migrationBuilder.DropTable(
                name: "organization_compliance_packs");

            migrationBuilder.DropTable(
                name: "organization_invitations");

            migrationBuilder.DropTable(
                name: "organization_memberships");

            migrationBuilder.DropTable(
                name: "organization_settings");

            migrationBuilder.DropTable(
                name: "legal_framework_registry");

            migrationBuilder.DropTable(
                name: "compliance_packs");

            migrationBuilder.DropTable(
                name: "jurisdiction_registry");

            migrationBuilder.DropIndex(
                name: "IX_subprocessor_registry_DataProcessingAgreementId_Subprocesso~",
                table: "subprocessor_registry");

            migrationBuilder.DropIndex(
                name: "IX_subprocessor_registry_OrganizationId",
                table: "subprocessor_registry");

            migrationBuilder.DropIndex(
                name: "IX_service_clients_ClientId_OrganizationId",
                table: "service_clients");

            migrationBuilder.DropIndex(
                name: "IX_service_clients_OrganizationId",
                table: "service_clients");

            migrationBuilder.DropIndex(
                name: "IX_service_clients_OrganizationId1",
                table: "service_clients");

            migrationBuilder.DropIndex(
                name: "IX_service_clients_ProductRegistryId",
                table: "service_clients");

            migrationBuilder.DropIndex(
                name: "IX_security_incidents_OrganizationId",
                table: "security_incidents");

            migrationBuilder.DropIndex(
                name: "IX_security_incidents_ProductRegistryId",
                table: "security_incidents");

            migrationBuilder.DropIndex(
                name: "IX_roles_OrganizationId",
                table: "roles");

            migrationBuilder.DropIndex(
                name: "IX_roles_PermissionId",
                table: "roles");

            migrationBuilder.DropIndex(
                name: "IX_retention_policies_OrganizationId",
                table: "retention_policies");

            migrationBuilder.DropIndex(
                name: "IX_retention_policies_ProductId_TenantId_DataCategory_Organiza~",
                table: "retention_policies");

            migrationBuilder.DropIndex(
                name: "IX_retention_policies_ProductRegistryId",
                table: "retention_policies");

            migrationBuilder.DropIndex(
                name: "IX_retention_policies_TenantId1",
                table: "retention_policies");

            migrationBuilder.DropIndex(
                name: "IX_product_registry_OrganizationId",
                table: "product_registry");

            migrationBuilder.DropIndex(
                name: "IX_processing_activities_ProductRegistryId",
                table: "processing_activities");

            migrationBuilder.DropIndex(
                name: "IX_privacy_requests_OrganizationId",
                table: "privacy_requests");

            migrationBuilder.DropIndex(
                name: "IX_privacy_requests_ProductId",
                table: "privacy_requests");

            migrationBuilder.DropIndex(
                name: "IX_privacy_requests_RequestId_ProductCode_TenantId_Organizatio~",
                table: "privacy_requests");

            migrationBuilder.DropIndex(
                name: "IX_privacy_requests_TenantId1",
                table: "privacy_requests");

            migrationBuilder.DropIndex(
                name: "IX_privacy_requests_UserId_ProductCode_TenantId_OrganizationId~",
                table: "privacy_requests");

            migrationBuilder.DropIndex(
                name: "IX_privacy_notice_registry_OrganizationId",
                table: "privacy_notice_registry");

            migrationBuilder.DropIndex(
                name: "IX_privacy_notice_registry_ProductId_Version_Language_TenantId~",
                table: "privacy_notice_registry");

            migrationBuilder.DropIndex(
                name: "IX_privacy_notice_registry_ProductRegistryId",
                table: "privacy_notice_registry");

            migrationBuilder.DropIndex(
                name: "IX_personal_data_breaches_OrganizationId",
                table: "personal_data_breaches");

            migrationBuilder.DropPrimaryKey(
                name: "PK_permissions",
                table: "permissions");

            migrationBuilder.DropIndex(
                name: "IX_permissions_OrganizationId",
                table: "permissions");

            migrationBuilder.DropIndex(
                name: "IX_organizations_Name",
                table: "organizations");

            migrationBuilder.DropIndex(
                name: "IX_organizations_TenantId1",
                table: "organizations");

            migrationBuilder.DropIndex(
                name: "IX_legal_requirements_ActNumber_RuleSection_EffectiveDate_Prod~",
                table: "legal_requirements");

            migrationBuilder.DropIndex(
                name: "IX_legal_requirements_LegalFrameworkId",
                table: "legal_requirements");

            migrationBuilder.DropIndex(
                name: "IX_legal_requirements_OrganizationId",
                table: "legal_requirements");

            migrationBuilder.DropIndex(
                name: "IX_legal_requirements_ProductRegistryId",
                table: "legal_requirements");

            migrationBuilder.DropIndex(
                name: "IX_government_requests_OrganizationId",
                table: "government_requests");

            migrationBuilder.DropIndex(
                name: "IX_government_requests_ProductId_Status_OrganizationId",
                table: "government_requests");

            migrationBuilder.DropIndex(
                name: "IX_evidence_exports_GovernmentRequestId_ComplianceEvidenceId_O~",
                table: "evidence_exports");

            migrationBuilder.DropIndex(
                name: "IX_evidence_exports_OrganizationId",
                table: "evidence_exports");

            migrationBuilder.DropIndex(
                name: "IX_evidence_exports_UserIdentityId",
                table: "evidence_exports");

            migrationBuilder.DropIndex(
                name: "IX_evidence_exports_UserIdentityId1",
                table: "evidence_exports");

            migrationBuilder.DropIndex(
                name: "IX_data_processors_OrganizationId",
                table: "data_processors");

            migrationBuilder.DropIndex(
                name: "IX_data_processors_TenantId1",
                table: "data_processors");

            migrationBuilder.DropIndex(
                name: "IX_data_processing_agreements_CustomerId_ProductId_Organizatio~",
                table: "data_processing_agreements");

            migrationBuilder.DropIndex(
                name: "IX_data_processing_agreements_OrganizationId",
                table: "data_processing_agreements");

            migrationBuilder.DropIndex(
                name: "IX_data_principal_requests_DataPrincipalId_ProductId_RequestTy~",
                table: "data_principal_requests");

            migrationBuilder.DropIndex(
                name: "IX_data_principal_requests_OrganizationId",
                table: "data_principal_requests");

            migrationBuilder.DropIndex(
                name: "IX_data_inventory_OrganizationId",
                table: "data_inventory");

            migrationBuilder.DropIndex(
                name: "IX_data_inventory_ProductId_TenantId_DataCategory_ProcessingPu~",
                table: "data_inventory");

            migrationBuilder.DropIndex(
                name: "IX_data_inventory_ProductRegistryId",
                table: "data_inventory");

            migrationBuilder.DropIndex(
                name: "IX_data_inventory_TenantId1",
                table: "data_inventory");

            migrationBuilder.DropIndex(
                name: "IX_consent_withdrawals_OrganizationId",
                table: "consent_withdrawals");

            migrationBuilder.DropIndex(
                name: "IX_consent_records_ConsentNoticeId",
                table: "consent_records");

            migrationBuilder.DropIndex(
                name: "IX_consent_records_OrganizationId",
                table: "consent_records");

            migrationBuilder.DropIndex(
                name: "IX_consent_records_ProductId",
                table: "consent_records");

            migrationBuilder.DropIndex(
                name: "IX_consent_records_TenantId1",
                table: "consent_records");

            migrationBuilder.DropIndex(
                name: "IX_consent_records_UserId_NoticeId_ProductCode_TenantId_Organi~",
                table: "consent_records");

            migrationBuilder.DropIndex(
                name: "IX_consent_purposes_OrganizationId",
                table: "consent_purposes");

            migrationBuilder.DropIndex(
                name: "IX_consent_notices_OrganizationId",
                table: "consent_notices");

            migrationBuilder.DropIndex(
                name: "IX_consent_notices_ProductCode_Version_TenantId_OrganizationId",
                table: "consent_notices");

            migrationBuilder.DropIndex(
                name: "IX_consent_notices_ProductId",
                table: "consent_notices");

            migrationBuilder.DropIndex(
                name: "IX_consent_notices_TenantId",
                table: "consent_notices");

            migrationBuilder.DropIndex(
                name: "IX_consent_ledger_ProductId_DataPrincipalId_ProcessingActivity~",
                table: "consent_ledger");

            migrationBuilder.DropIndex(
                name: "IX_consent_events_OrganizationId",
                table: "consent_events");

            migrationBuilder.DropIndex(
                name: "IX_compliance_evidence_OrganizationId",
                table: "compliance_evidence");

            migrationBuilder.DropIndex(
                name: "IX_compliance_evidence_ProductId_TenantId_Status_OrganizationId",
                table: "compliance_evidence");

            migrationBuilder.DropIndex(
                name: "IX_compliance_evidence_ProductRegistryId",
                table: "compliance_evidence");

            migrationBuilder.DropIndex(
                name: "IX_compliance_evidence_UserIdentityId",
                table: "compliance_evidence");

            migrationBuilder.DropIndex(
                name: "IX_business_customers_LegalName_Country_OrganizationId",
                table: "business_customers");

            migrationBuilder.DropIndex(
                name: "IX_business_customers_OrganizationId",
                table: "business_customers");

            migrationBuilder.DropIndex(
                name: "IX_business_customers_ProductId",
                table: "business_customers");

            migrationBuilder.DropIndex(
                name: "IX_api_client_credentials_ClientId_OrganizationId",
                table: "api_client_credentials");

            migrationBuilder.DropIndex(
                name: "IX_api_client_credentials_OrganizationId",
                table: "api_client_credentials");

            migrationBuilder.DropIndex(
                name: "IX_admin_audit_logs_OperatorId_ActionType_OrganizationId",
                table: "admin_audit_logs");

            migrationBuilder.DropIndex(
                name: "IX_admin_audit_logs_OrganizationId",
                table: "admin_audit_logs");

            migrationBuilder.DropIndex(
                name: "IX_admin_audit_logs_UserIdentityId",
                table: "admin_audit_logs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_user_roles",
                table: "user_roles");

            migrationBuilder.DropIndex(
                name: "IX_user_roles_OrganizationId",
                table: "user_roles");

            migrationBuilder.DropIndex(
                name: "IX_user_roles_RoleId1",
                table: "user_roles");

            migrationBuilder.DropIndex(
                name: "IX_user_roles_UserId_RoleId_OrganizationId",
                table: "user_roles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_grievance_cases",
                table: "grievance_cases");

            migrationBuilder.DropIndex(
                name: "IX_grievance_cases_OrganizationId",
                table: "grievance_cases");

            migrationBuilder.DropIndex(
                name: "IX_grievance_cases_UserIdentityId",
                table: "grievance_cases");

            migrationBuilder.DropColumn(
                name: "LastLoginAt",
                table: "user_identities");

            migrationBuilder.DropColumn(
                name: "ProviderName",
                table: "user_identities");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "subprocessor_registry");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "service_clients");

            migrationBuilder.DropColumn(
                name: "OrganizationId1",
                table: "service_clients");

            migrationBuilder.DropColumn(
                name: "ProductRegistryId",
                table: "service_clients");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "ProductRegistryId",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "roles");

            migrationBuilder.DropColumn(
                name: "PermissionId",
                table: "roles");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "retention_policies");

            migrationBuilder.DropColumn(
                name: "ProductRegistryId",
                table: "retention_policies");

            migrationBuilder.DropColumn(
                name: "TenantId1",
                table: "retention_policies");

            migrationBuilder.DropColumn(
                name: "ProductRegistryId",
                table: "processing_activities");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "privacy_requests");

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "privacy_requests");

            migrationBuilder.DropColumn(
                name: "TenantId1",
                table: "privacy_requests");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "privacy_notice_registry");

            migrationBuilder.DropColumn(
                name: "ProductRegistryId",
                table: "privacy_notice_registry");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "personal_data_breaches");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "permissions");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "permissions");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "organizations");

            migrationBuilder.DropColumn(
                name: "BusinessRegistrationNumber",
                table: "organizations");

            migrationBuilder.DropColumn(
                name: "ContactEmail",
                table: "organizations");

            migrationBuilder.DropColumn(
                name: "ContactPhone",
                table: "organizations");

            migrationBuilder.DropColumn(
                name: "LegalName",
                table: "organizations");

            migrationBuilder.DropColumn(
                name: "LegalType",
                table: "organizations");

            migrationBuilder.DropColumn(
                name: "LogoUrl",
                table: "organizations");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "organizations");

            migrationBuilder.DropColumn(
                name: "Settings",
                table: "organizations");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "organizations");

            migrationBuilder.DropColumn(
                name: "SuspendedAt",
                table: "organizations");

            migrationBuilder.DropColumn(
                name: "SuspensionReason",
                table: "organizations");

            migrationBuilder.DropColumn(
                name: "TenantId1",
                table: "organizations");

            migrationBuilder.DropColumn(
                name: "Website",
                table: "organizations");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "legal_requirements");

            migrationBuilder.DropColumn(
                name: "LegalFrameworkId",
                table: "legal_requirements");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "legal_requirements");

            migrationBuilder.DropColumn(
                name: "ProductRegistryId",
                table: "legal_requirements");

            migrationBuilder.DropColumn(
                name: "RequirementCode",
                table: "legal_requirements");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "legal_requirements");

            migrationBuilder.DropColumn(
                name: "ApprovedAt",
                table: "government_requests");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "government_requests");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "government_requests");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "government_requests");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "government_requests");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "government_requests");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "evidence_exports");

            migrationBuilder.DropColumn(
                name: "UserIdentityId",
                table: "evidence_exports");

            migrationBuilder.DropColumn(
                name: "UserIdentityId1",
                table: "evidence_exports");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "data_processors");

            migrationBuilder.DropColumn(
                name: "TenantId1",
                table: "data_processors");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "data_processing_agreements");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "data_processing_agreements");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "data_processing_agreements");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "data_principal_requests");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "data_inventory");

            migrationBuilder.DropColumn(
                name: "ProductRegistryId",
                table: "data_inventory");

            migrationBuilder.DropColumn(
                name: "TenantId1",
                table: "data_inventory");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "consent_withdrawals");

            migrationBuilder.DropColumn(
                name: "ConsentNoticeId",
                table: "consent_records");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "consent_records");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "consent_records");

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "consent_records");

            migrationBuilder.DropColumn(
                name: "TenantId1",
                table: "consent_records");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "consent_purposes");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "consent_notices");

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "consent_notices");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "consent_events");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "compliance_evidence");

            migrationBuilder.DropColumn(
                name: "ProductRegistryId",
                table: "compliance_evidence");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "compliance_evidence");

            migrationBuilder.DropColumn(
                name: "UserIdentityId",
                table: "compliance_evidence");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "business_customers");

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "business_customers");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "api_client_credentials");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "admin_audit_logs");

            migrationBuilder.DropColumn(
                name: "UserIdentityId",
                table: "admin_audit_logs");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "user_roles");

            migrationBuilder.DropColumn(
                name: "RoleId1",
                table: "user_roles");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "grievance_cases");

            migrationBuilder.DropColumn(
                name: "UserIdentityId",
                table: "grievance_cases");

            migrationBuilder.RenameTable(
                name: "user_roles",
                newName: "UserRole");

            migrationBuilder.RenameTable(
                name: "grievance_cases",
                newName: "GrievanceCase");

            migrationBuilder.RenameColumn(
                name: "OrganizationId",
                table: "product_registry",
                newName: "OwnerId");

            migrationBuilder.RenameColumn(
                name: "TaxId",
                table: "organizations",
                newName: "Type");

            migrationBuilder.RenameIndex(
                name: "IX_user_roles_RoleId",
                table: "UserRole",
                newName: "IX_UserRole_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_grievance_cases_UserId",
                table: "GrievanceCase",
                newName: "IX_GrievanceCase_UserId");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "user_identities",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "AssignedRoles",
                table: "user_identities",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "user_identities",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DirectPermissions",
                table: "user_identities",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "service_clients",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductCode",
                table: "service_clients",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "security_incidents",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldDefaultValue: "PENDING_INVESTIGATION");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "roles",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "PermissionCode",
                table: "roles",
                type: "character varying(100)",
                nullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "retention_policies",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "privacy_requests",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldDefaultValue: "REQUESTED");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "permissions",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "organizations",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "data_processors",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "consent_purposes",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsCurrent",
                table: "consent_notices",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "api_client_credentials",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "GrievanceCase",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldDefaultValue: "open");

            migrationBuilder.AddPrimaryKey(
                name: "PK_permissions",
                table: "permissions",
                column: "Code");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserRole",
                table: "UserRole",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GrievanceCase",
                table: "GrievanceCase",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_subprocessor_registry_DataProcessingAgreementId_Subprocesso~",
                table: "subprocessor_registry",
                columns: new[] { "DataProcessingAgreementId", "SubprocessorOrganizationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_service_clients_ClientId_ProductCode",
                table: "service_clients",
                columns: new[] { "ClientId", "ProductCode" });

            migrationBuilder.CreateIndex(
                name: "IX_roles_PermissionCode",
                table: "roles",
                column: "PermissionCode");

            migrationBuilder.CreateIndex(
                name: "IX_retention_policies_ProductId_TenantId_DataCategory",
                table: "retention_policies",
                columns: new[] { "ProductId", "TenantId", "DataCategory" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_privacy_requests_RequestId_ProductCode_TenantId",
                table: "privacy_requests",
                columns: new[] { "RequestId", "ProductCode", "TenantId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_privacy_requests_UserId_ProductCode_TenantId_RequestType",
                table: "privacy_requests",
                columns: new[] { "UserId", "ProductCode", "TenantId", "RequestType" });

            migrationBuilder.CreateIndex(
                name: "IX_privacy_notice_registry_ProductId_Version_Language_TenantId",
                table: "privacy_notice_registry",
                columns: new[] { "ProductId", "Version", "Language", "TenantId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_legal_requirements_ActNumber_RuleSection_EffectiveDate_Prod~",
                table: "legal_requirements",
                columns: new[] { "ActNumber", "RuleSection", "EffectiveDate", "ProductId" });

            migrationBuilder.CreateIndex(
                name: "IX_government_requests_ProductId_Status",
                table: "government_requests",
                columns: new[] { "ProductId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_evidence_exports_GovernmentRequestId_ComplianceEvidenceId",
                table: "evidence_exports",
                columns: new[] { "GovernmentRequestId", "ComplianceEvidenceId" });

            migrationBuilder.CreateIndex(
                name: "IX_data_processing_agreements_CustomerId_ProductId",
                table: "data_processing_agreements",
                columns: new[] { "CustomerId", "ProductId" });

            migrationBuilder.CreateIndex(
                name: "IX_data_principal_requests_DataPrincipalId_ProductId_RequestTy~",
                table: "data_principal_requests",
                columns: new[] { "DataPrincipalId", "ProductId", "RequestType" });

            migrationBuilder.CreateIndex(
                name: "IX_data_inventory_ProductId_TenantId_DataCategory_ProcessingPu~",
                table: "data_inventory",
                columns: new[] { "ProductId", "TenantId", "DataCategory", "ProcessingPurpose" });

            migrationBuilder.CreateIndex(
                name: "IX_consent_records_UserId_NoticeId_ProductCode_TenantId",
                table: "consent_records",
                columns: new[] { "UserId", "NoticeId", "ProductCode", "TenantId" },
                unique: true,
                filter: "\"WithdrawnAt\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_consent_notices_ProductCode_Version_TenantId",
                table: "consent_notices",
                columns: new[] { "ProductCode", "Version", "TenantId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_consent_ledger_ProductId_DataPrincipalId_ProcessingActivity~",
                table: "consent_ledger",
                columns: new[] { "ProductId", "DataPrincipalId", "ProcessingActivityId", "EventTimestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_compliance_evidence_ProductId_TenantId_Status",
                table: "compliance_evidence",
                columns: new[] { "ProductId", "TenantId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_business_customers_LegalName_Country",
                table: "business_customers",
                columns: new[] { "LegalName", "Country" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_api_client_credentials_ClientId_ProductCode",
                table: "api_client_credentials",
                columns: new[] { "ClientId", "ProductCode" });

            migrationBuilder.CreateIndex(
                name: "IX_admin_audit_logs_OperatorId_ActionType",
                table: "admin_audit_logs",
                columns: new[] { "OperatorId", "ActionType" });

            migrationBuilder.CreateIndex(
                name: "IX_UserRole_UserId",
                table: "UserRole",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_api_client_credentials_product_registry_ProductId",
                table: "api_client_credentials",
                column: "ProductId",
                principalTable: "product_registry",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_api_client_credentials_tenants_TenantId",
                table: "api_client_credentials",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_consent_records_consent_notices_NoticeId",
                table: "consent_records",
                column: "NoticeId",
                principalTable: "consent_notices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_consent_records_tenants_TenantId",
                table: "consent_records",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_consent_withdrawals_consent_records_ConsentRecordId",
                table: "consent_withdrawals",
                column: "ConsentRecordId",
                principalTable: "consent_records",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_data_inventory_product_registry_ProductId",
                table: "data_inventory",
                column: "ProductId",
                principalTable: "product_registry",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_data_inventory_retention_policies_RetentionPolicyId",
                table: "data_inventory",
                column: "RetentionPolicyId",
                principalTable: "retention_policies",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_data_inventory_tenants_TenantId",
                table: "data_inventory",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_data_processors_product_registry_ProductId",
                table: "data_processors",
                column: "ProductId",
                principalTable: "product_registry",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_data_processors_tenants_TenantId",
                table: "data_processors",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GrievanceCase_user_identities_UserId",
                table: "GrievanceCase",
                column: "UserId",
                principalTable: "user_identities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_organizations_tenants_TenantId",
                table: "organizations",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_privacy_requests_tenants_TenantId",
                table: "privacy_requests",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_retention_policies_product_registry_ProductId",
                table: "retention_policies",
                column: "ProductId",
                principalTable: "product_registry",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_retention_policies_tenants_TenantId",
                table: "retention_policies",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_roles_permissions_PermissionCode",
                table: "roles",
                column: "PermissionCode",
                principalTable: "permissions",
                principalColumn: "Code");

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

            migrationBuilder.AddForeignKey(
                name: "FK_security_incidents_tenants_TenantId",
                table: "security_incidents",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_service_clients_product_registry_ProductId",
                table: "service_clients",
                column: "ProductId",
                principalTable: "product_registry",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserRole_roles_RoleId",
                table: "UserRole",
                column: "RoleId",
                principalTable: "roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRole_user_identities_UserId",
                table: "UserRole",
                column: "UserId",
                principalTable: "user_identities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
