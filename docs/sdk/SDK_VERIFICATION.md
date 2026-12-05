# SDK Verification Guide

## Overview

This guide describes how to verify the ORBIT TRUST SDK integration and test all compliance pack functionality.

## SDK Packages

### .NET SDK
- **Package**: `Orbit.Trust.Sdk`
- **NuGet**: `dotnet add package Orbit.Trust.Sdk`
- **Source**: `src/sdks/dotnet/Orbit.Trust.Sdk/`

### TypeScript/JavaScript SDK
- **Package**: `@orbit-trust/sdk`
- **NPM**: `npm install @orbit-trust/sdk`
- **Source**: `src/sdks/typescript/`

## Verification Checklist

### 1. Installation Verification

#### .NET
```bash
dotnet add package Orbit.Trust.Sdk
dotnet build
```

Expected: Build succeeds with no errors.

#### TypeScript
```bash
npm install @orbit-trust/sdk
npm run build
```

Expected: Build succeeds with no TypeScript errors.

### 2. Authentication Verification

#### .NET
```csharp
var client = new OrbitTrustClient("https://api.orbit-trust.local", "client-id", "client-secret");
var token = await client.AuthenticateAsync();
Console.WriteLine($"Token: {token.AccessToken[..20]}...");
```

Expected: Valid JWT token returned.

#### TypeScript
```typescript
const client = new OrbitTrustClient({
  baseUrl: 'https://api.orbit-trust.local',
  clientId: 'client-id',
  clientSecret: 'client-secret'
});
const token = await client.authenticate();
console.log(`Token: ${token.accessToken.substring(0, 20)}...`);
```

Expected: Valid JWT token returned.

### 3. Core API Verification

#### Consent Management
```csharp
// Create consent
var consent = await client.Consents.CreateAsync(new ConsentRequest
{
    UserId = "user-123",
    ProductCode = "my-product",
    Purpose = "marketing",
    NoticeVersion = "1.0"
});

// Get consents
var consents = await client.Consents.GetAsync("user-123", "my-product");

// Withdraw consent
await client.Consents.WithdrawAsync(consent.Id);
```

#### Privacy Requests
```csharp
// Submit request
var request = await client.PrivacyRequests.CreateAsync(new PrivacyRequestRequest
{
    UserId = "user-123",
    ProductCode = "my-product",
    RequestType = "access",
    Details = "Requesting all personal data"
});

// Check status
var status = await client.PrivacyRequests.GetStatusAsync(request.Id);
```

### 4. Compliance Pack Verification

#### Enable India DPDP Pack
```csharp
await client.CompliancePacks.EnableAsync("india-dpdp", new EnablePackRequest
{
    OrganizationId = orgId,
    Configuration = new { ageThreshold = 18 }
});
```

#### Get Applicable Requirements
```csharp
var requirements = await client.LegalRequirements.GetApplicableAsync(
    productId: productId,
    asOfDate: DateTime.UtcNow
);
```

#### Create Applicability Assessment
```csharp
await client.ApplicabilityAssessments.CreateBatchAsync(new BatchAssessmentRequest
{
    OrganizationId = orgId,
    LegalFrameworkId = dpdpFrameworkId,
    Assessments = new[]
    {
        new AssessmentItem
        {
            LegalRequirementId = reqId,
            AssessmentResult = "APPLICABLE",
            Reason = "User registration with consent"
        }
    }
});
```

### 5. Evidence Export Verification

#### Create Evidence Export
```csharp
var export = await client.EvidenceExports.CreateAsync(new EvidenceExportRequest
{
    ExportType = "COMPLIANCE_AUDIT",
    Format = "JSON",
    Scope = "All DPDP requirements for product X",
    OrganizationId = orgId
});
```

#### Approve Export
```csharp
await client.EvidenceExports.ApproveAsync(export.Id, new ApproveExportRequest
{
    ApproverId = adminUserId
});
```

#### Download Export
```csharp
var download = await client.EvidenceExports.DownloadAsync(export.Id);
// Verify SHA-256 manifest
var manifest = download.Manifest;
var files = download.Files;
```

### 6. Multi-Organization Verification

#### Create Organization
```csharp
var org = await client.Organizations.CreateAsync(new OrganizationRequest
{
    Name = "Test Org",
    LegalType = "individual",
    OwnerId = userId,
    ContactEmail = "test@example.com"
});
```

#### Invite Member
```csharp
await client.Organizations.InviteMemberAsync(org.Id, new InvitationRequest
{
    Email = "member@example.com",
    Role = "admin"
});
```

#### Switch Organization Context
```csharp
client.SetOrganizationContext(org.Id);
// All subsequent calls use this organization
```

### 7. Error Handling Verification

#### Test 401 Unauthorized
```csharp
var badClient = new OrbitTrustClient("https://api.orbit-trust.local", "bad-id", "bad-secret");
try {
    await badClient.Consents.GetAsync("user", "product");
} catch (OrbitTrustException ex) when (ex.StatusCode == 401) {
    Console.WriteLine("Correctly rejected unauthorized request");
}
```

#### Test 403 Forbidden (Cross-org)
```csharp
// Client authenticated as Org A
try {
    await client.Consents.GetAsync("user", "org-b-product");
} catch (OrbitTrustException ex) when (ex.StatusCode == 403) {
    Console.WriteLine("Correctly rejected cross-org access");
}
```

#### Test 404 Not Found
```csharp
try {
    await client.Consents.GetByIdAsync(Guid.NewGuid());
} catch (OrbitTrustException ex) when (ex.StatusCode == 404) {
    Console.WriteLine("Correctly returned 404");
}
```

### 7. Rate Limiting Verification

```csharp
// Make rapid requests to trigger rate limit
for (int i = 0; i < 15; i++) {
    try {
        await client.Consents.GetAsync("user", "product");
    } catch (OrbitTrustException ex) when (ex.StatusCode == 429) {
        Console.WriteLine($"Rate limited after {i} requests");
        break;
    }
}
```

Expected: 429 response with `Retry-After` header.

### 8. Audit Log Verification

```csharp
var logs = await client.AdminAuditLogs.GetAsync(new AuditLogFilter
{
    OrganizationId = orgId,
    From = DateTime.UtcNow.AddDays(-1),
    To = DateTime.UtcNow,
    ActionTypes = new[] { "EXPORT_APPROVE", "GOVERNMENT_REQUEST_APPROVE" }
});

// Verify SHA-256 hashed IPs
foreach (var log in logs) {
    Console.WriteLine($"Action: {log.ActionType}, HashedIP: {log.HashedIp}");
}
```

### 9. Compliance Dashboard Verification

```csharp
var dashboard = await client.ComplianceEvidence.GetDashboardAsync(new DashboardFilter
{
    OrganizationId = orgId,
    Status = new[] { "ACTION_REQUIRED", "OVERDUE" }
});

foreach (var item in dashboard) {
    Console.WriteLine($"{item.EvidenceType}: {item.Status} - {item.EvidenceSummary}");
}
```

### 10. Legal Effective Dates Verification

```csharp
var upcoming = await client.LegalEffectiveDates.GetUpcomingAsync(
    frameworkId: dpdpFrameworkId,
    daysAhead: 365
);

foreach (var date in upcoming) {
    Console.WriteLine($"{date.ProvisionReference}: {date.EffectiveDate:yyyy-MM-dd} - {date.IsEffective ? "Effective" : "Pending"}");
}
```

## Automated Verification Script

### .NET Verification Script
```csharp
// VerifyAll.cs
using Orbit.Trust.Sdk;

var client = new OrbitTrustClient(
    Environment.GetEnvironmentVariable("ORBIT_TRUST_URL")!,
    Environment.GetEnvironmentVariable("ORBIT_TRUST_CLIENT_ID")!,
    Environment.GetEnvironmentVariable("ORBIT_TRUST_CLIENT_SECRET")!
);

var results = new List<VerificationResult>();

async Task Verify(string name, Func<Task> action) {
    try {
        await action();
        results.Add(new VerificationResult(name, true, null));
    } catch (Exception ex) {
        results.Add(new VerificationResult(name, false, ex.Message));
    }
}

await Verify("Authentication", async () => await client.AuthenticateAsync());
await Verify("Consent Create", async () => await client.Consents.CreateAsync(...));
await Verify("Privacy Request", async () => await client.PrivacyRequests.CreateAsync(...));
await Verify("Compliance Pack Enable", async () => await client.CompliancePacks.EnableAsync(...));
await Verify("Evidence Export", async () => await client.EvidenceExports.CreateAsync(...));
await Verify("Multi-org Isolation", async () => { /* cross-org test */ });

// Print results
foreach (var r in results) {
    Console.WriteLine($"{(r.Success ? "✅" : "❌")} {r.Name}: {r.Error ?? "OK"}");
}

var failed = results.Count(r => !r.Success);
Environment.ExitCode = failed > 0 ? 1 : 0;
```

### TypeScript Verification Script
```typescript
// verify.ts
import { OrbitTrustClient } from '@orbit-trust/sdk';

const client = new OrbitTrustClient({
  baseUrl: process.env.ORBIT_TRUST_URL!,
  clientId: process.env.ORBIT_TRUST_CLIENT_ID!,
  clientSecret: process.env.ORBIT_TRUST_CLIENT_SECRET!
});

const results: { name: string; success: boolean; error?: string }[] = [];

async function verify(name: string, action: () => Promise<void>) {
  try {
    await action();
    results.push({ name, success: true });
  } catch (error) {
    results.push({ name, success: false, error: error.message });
  }
}

await verify('Authentication', () => client.authenticate());
await verify('Consent Create', () => client.consents.create({...}));
await verify('Privacy Request', () => client.privacyRequests.create({...}));
await verify('Compliance Pack Enable', () => client.compliancePacks.enable('india-dpdp', {...}));
await verify('Evidence Export', () => client.evidenceExports.create({...}));

results.forEach(r => console.log(`${r.success ? '✅' : '❌'} ${r.name}: ${r.error ?? 'OK'}`));

const failed = results.filter(r => !r.success).length;
process.exitCode = failed > 0 ? 1 : 0;
```

## CI/CD Integration

### GitHub Actions
```yaml
# .github/workflows/sdk-verification.yml
name: SDK Verification
on: [push, pull_request]
jobs:
  verify:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '10.0.x'
      - name: Build SDK
        run: dotnet build src/sdks/dotnet/Orbit.Trust.Sdk
      - name: Run Verification
        env:
          ORBIT_TRUST_URL: ${{ secrets.ORBIT_TRUST_URL }}
          ORBIT_TRUST_CLIENT_ID: ${{ secrets.ORBIT_TRUST_CLIENT_ID }}
          ORBIT_TRUST_CLIENT_SECRET: ${{ secrets.ORBIT_TRUST_CLIENT_SECRET }}
        run: dotnet run --project tools/VerifyAll
```

## Troubleshooting

| Issue | Cause | Solution |
|-------|-------|----------|
| 401 Unauthorized | Invalid credentials | Check client ID/secret |
| 403 Forbidden | Wrong organization context | Set correct organization context |
| 404 Not Found | Resource doesn't exist | Verify IDs |
| 429 Too Many Requests | Rate limit exceeded | Implement exponential backoff |
| 500 Internal Error | Server bug | Check server logs, report issue |
| SSL Certificate Error | Self-signed cert in dev | Configure HttpClient to accept dev certs |

## Reporting Issues

If verification fails unexpectedly:
1. Check server logs (`docker logs orbit-trust-api`)
2. Verify database connectivity
3. Check migration status (`dotnet ef migrations list`)
4. Open GitHub issue with:
   - SDK version
   - Error message + stack trace
   - Steps to reproduce
   - Environment details