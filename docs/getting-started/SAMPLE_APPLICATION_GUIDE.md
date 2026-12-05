# SamplePrivacyApp Guide

Complete guide to the SamplePrivacyApp - an independent developer demonstration of ORBIT TRUST capabilities.

## Overview

The SamplePrivacyApp is a **standalone .NET 10 console application** that demonstrates all core ORBIT TRUST features by connecting to a running ORBIT TRUST instance via its public REST API.

### Key Characteristics

- ✅ **Independent** - No internal ORBIT source code imports
- ✅ **Real API Integration** - Uses actual ORBIT TRUST endpoints
- ✅ **OAuth 2.0** - Proper Client Credentials flow
- ✅ **Complete Workflow** - All 15 required operations
- ✅ **Test Mode** - Individual operation testing
- ✅ **Synthetic Data** - No real personal data
- ✅ **Documentation** - Self-documenting output

## Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                    SamplePrivacyApp                              │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────────────────┐  │
│  │  Program.cs │  │   Demo.cs   │  │      TestMode.cs        │  │
│  │  (Entry)    │──▶│ (Full Demo) │  │   (Individual Tests)    │  │
│  └─────────────┘  └─────────────┘  └─────────────────────────┘  │
│         │                │                     │                  │
│         └────────────────┼─────────────────────┘                  │
│                          ▼                                       │
│              ┌───────────────────────┐                           │
│              │   OrbitTrustSdk       │                           │
│              │   (HTTP Client)       │                           │
│              └───────────────────────┘                           │
│                          │                                       │
│                          ▼                                       │
│              ┌───────────────────────┐                           │
│              │   ORBIT TRUST API     │                           │
│              │   (localhost:8080)    │                           │
│              └───────────────────────┘                           │
└─────────────────────────────────────────────────────────────────┘
```

## Project Structure

```
examples/SamplePrivacyApp/
├── Program.cs                 # Main entry point + test mode router
├── SamplePrivacyAppDemo.cs    # Full 15-step demonstration
├── TestMode.cs                # Individual operation testing
├── SamplePrivacyApp.csproj    # Project file
├── appsettings.json           # Production config
├── appsettings.Development.json # Development config
└── README.md                  # Quick reference
```

## Running the Application

### Full Demonstration (Recommended)

Runs all 15 operations in sequence:

```bash
cd examples/SamplePrivacyApp
dotnet run
```

### Test Mode - Individual Operations

Test specific operations for debugging:

```bash
# Test API connectivity
dotnet run test health

# Test OAuth token acquisition
dotnet run test token

# Test privacy notice creation
dotnet run test privacy-notice

# Test consent purpose configuration
dotnet run test purposes

# Test consent recording
dotnet run test consent-create

# Test consent retrieval (requires ID from create)
dotnet run test consent-get <consent-id>

# Test consent withdrawal (requires ID)
dotnet run test consent-withdraw <consent-id>

# Test Data Principal request
dotnet run test dp-request

# Test request status (requires ID)
dotnet run test dp-status <request-id>

# Test audit event creation
dotnet run test audit

# Test compliance evidence
dotnet run test evidence

# Test evidence report export
dotnet run test export

# Run all tests in sequence
dotnet run test full
```

## Configuration

### appsettings.json (Production)

```json
{
  "OrbitTrust": {
    "ApiBaseUrl": "https://api.orbit-trust.example.com",
    "ClientId": "your-production-client-id",
    "ClientSecret": "your-production-secret",
    "OrganizationId": "your-org-id",
    "ProductCode": "your-product-code",
    "TenantId": "your-tenant-id"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "SamplePrivacyApp": "Information"
    }
  }
}
```

### appsettings.Development.json (Development)

```json
{
  "OrbitTrust": {
    "ApiBaseUrl": "http://localhost:8080",
    "ClientId": "sample-privacy-app",
    "ClientSecret": "dev-secret-change-in-production",
    "OrganizationId": "00000000-0000-0000-0000-000000000001",
    "ProductCode": "sample-privacy-app",
    "TenantId": "00000000-0000-0000-0000-000000000001"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "SamplePrivacyApp": "Debug"
    }
  }
}
```

### Environment Variable Overrides

| Variable | Config Property | Default |
|----------|-----------------|---------|
| `ORBIT_API_URL` | `ApiBaseUrl` | `http://localhost:8080` |
| `ORBIT_CLIENT_ID` | `ClientId` | `sample-privacy-app` |
| `ORBIT_CLIENT_SECRET` | `ClientSecret` | `dev-secret-change-in-production` |
| `ORBIT_ORG_ID` | `OrganizationId` | `00000000-0000-0000-0000-000000000001` |

## Demonstration Steps Detail

### Step 1: Connect to ORBIT TRUST

**Endpoint**: `GET /health`

Verifies API connectivity and retrieves version info.

### Step 2: Obtain OAuth Access Token

**Endpoint**: `POST /connect/token`

Uses OAuth 2.0 Client Credentials flow:
- `grant_type=client_credentials`
- `client_id` + `client_secret`
- Requested scopes: `consents.read consents.write privacy.read privacy.write audit.read`

Token stored and used for all subsequent requests.

### Step 3: Create Privacy Notice

**Endpoint**: `POST /api/privacy/notices`

Creates a privacy notice with:
- Organization & product identification
- Data controller information
- Processing purposes with legal bases
- Data categories and retention periods
- Third-party sharing disclosures
- Data subject rights

### Step 4: Configure Consent Purposes

**Endpoint**: `POST /api/consents/purposes`

Registers three purposes:
| Code | Name | Legal Basis | Required |
|------|------|-------------|----------|
| `analytics` | Analytics & Product Improvement | consent | No |
| `marketing` | Marketing Communications | consent | No |
| `personalization` | Service Personalization | legitimate_interest | Yes |

### Step 5: Record Consent

**Endpoint**: `POST /api/consents`

Records consent for a synthetic user:
- User ID (generated)
- Product code
- Purpose: `analytics`
- Granted: `true`
- Legal basis: `consent`
- Metadata (source, version, IP, user agent)

### Step 6: Retrieve Consent

**Endpoint**: `GET /api/consents/{id}`

Retrieves and displays the consent record created in Step 5.

### Step 7: Withdraw Consent

**Endpoint**: `POST /api/consents/{id}/withdraw`

Exercises right to withdraw consent:
- Reason: "User requested withdrawal via SamplePrivacyApp demo"
- Withdrawn by: "user"
- Verifies status change to `Withdrawn`

### Step 8: Submit Data Principal Request

**Endpoint**: `POST /api/privacy/requests`

Submits an access request:
- User ID (generated)
- Organization ID
- Request type: `access`
- Description: "Request for all personal data held by SamplePrivacyApp"

### Step 9: Retrieve Request Status

**Endpoint**: `GET /api/privacy/requests/{id}`

Checks status of the Data Principal request:
- Request type
- Current status
- Due date (per regulatory requirements)

### Step 10: Create Audit Event

**Endpoint**: `POST /api/audit/events`

Creates compliance audit trail:
- Event type: `consent_recorded`
- Category: `privacy`
- Severity: `information`
- Resource linkage to consent
- Correlation ID for tracing

### Step 11: Display Compliance Evidence

**Endpoint**: `GET /api/compliance/evidence`

Retrieves compliance evidence for the organization:
- Consent records
- Data Principal requests
- Audit events
- Privacy notices

### Step 12: Export Evidence Report

**Endpoint**: `POST /api/compliance/evidence/export`

Generates comprehensive evidence report:
- Date range: Last 30 days
- Includes all evidence types
- JSON format
- Saved to local file with timestamp

## Output Files

The demo generates an evidence report file:

```
evidence-report-20261205-143022.json
```

Contains:
```json
{
  "organizationId": "00000000-0000-0000-0000-000000000001",
  "period": { "start": "2026-11-05", "end": "2026-12-05" },
  "consentCount": 1,
  "requestCount": 1,
  "auditEventCount": 1,
  "noticeCount": 1,
  "generatedAt": "2026-12-05T14:30:22Z"
}
```

## Error Handling

The application handles common errors:

| Error | Cause | Resolution |
|-------|-------|------------|
| Connection refused | API not running | `docker compose up -d` |
| 401 Unauthorized | Invalid token | Re-run to get fresh token |
| 404 Not Found | Wrong endpoint | Check API version |
| 500 Server Error | Database issue | Check migrations applied |

## Extending the Sample

### Add New Operations

1. Add method to `SamplePrivacyAppDemo.cs`
2. Call from `RunAsync()` 
3. Add test case to `TestMode.cs`

### Use with Different ORBIT TRUST Instance

```bash
# Via environment variables
ORBIT_API_URL=https://your-api.example.com \
ORBIT_CLIENT_ID=your-client \
ORBIT_CLIENT_SECRET=your-secret \
ORBIT_ORG_ID=your-org-id \
dotnet run
```

### Integrate into Your Application

```csharp
// Use the SDK directly in your app
var httpClient = new HttpClient { BaseAddress = new Uri("https://api.example.com") };
var sdk = new OrbitTrustSdk(httpClient);

// Authenticate
var token = await GetTokenAsync(httpClient, clientId, clientSecret);
httpClient.DefaultRequestHeaders.Authorization = 
    new AuthenticationHeaderValue("Bearer", token);

// Use SDK clients
var consent = await sdk.Consent.CreateConsentAsync(userId, productCode, purpose, true, "consent");
```

## Troubleshooting

### Build Errors

```bash
# Clean and rebuild
dotnet clean
dotnet build
```

### Runtime Errors

| Error | Solution |
|-------|----------|
| `HttpRequestException` | Check API URL and network |
| `JsonException` | Verify API response format matches expectations |
| `UnauthorizedAccessException` | Verify client credentials and scopes |

### Test Mode Issues

```bash
# Run with verbose logging
dotnet run test health --verbosity detailed
```

## License

Apache 2.0 - See [LICENSE](../../LICENSE)