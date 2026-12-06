# Independent Developer Setup Guide

This guide walks you through setting up ORBIT TRUST from scratch as an independent developer. No access to private ORBIT systems, no production credentials, no internal knowledge required.

## Prerequisites

### Required Software

| Software | Version | Installation |
|----------|---------|--------------|
| **Docker Desktop** | Latest | https://docker.com/products/docker-desktop |
| **Docker Compose** | v2.x | Included with Docker Desktop |
| **.NET 10 SDK** | 10.0.x | https://dotnet.microsoft.com/download/dotnet/10.0 |
| **Git** | Latest | https://git-scm.com |
| **PowerShell 7+** (Windows) / **Bash** (Linux/macOS) | Latest | https://github.com/PowerShell/PowerShell |

### Verify Installation

```bash
# Verify Docker
docker --version
docker compose version

# Verify .NET
dotnet --version
# Should show 10.0.x

# Verify Git
git --version
```

## Step 1: Clone Repository

```bash
# Clone the repository
git clone https://github.com/tejasultronai-alt/orbit-trust.git
cd orbit-trust
```

## Step 2: Start Infrastructure with Docker Compose

ORBIT TRUST requires PostgreSQL. Use the provided Docker Compose file:

```bash
# Start PostgreSQL and API services
docker compose up -d
```

### Verify Services

```bash
# Check service status
docker compose ps

# Expected output:
# NAME                IMAGE                 STATUS                 PORTS
# orbit-trust-postgres postgres:16          Up (healthy)           5433:5432
# orbit-trust-api      orbittrust/api:latest Up (healthy)           8080:8080

# Check API health
curl http://localhost:8080/health

# Expected response:
# {"status":"Healthy","version":"1.0.0","timestamp":"..."}
```

### Service Ports

| Service | Internal Port | External Port | Purpose |
|---------|---------------|---------------|---------|
| PostgreSQL | 5432 | 5433 | Database |
| API | 8080 | 8080 | REST API |
| OpenIddict Token | 8080 | 8080 | `/connect/token` |

## Step 3: Database Migrations

The database schema is managed via Entity Framework Core migrations.

```bash
# Navigate to Infrastructure project
cd src/backend/src/Orbit.Trust.Infrastructure

# Apply migrations
dotnet ef database update \
  --startup-project ../Orbit.Trust.Api \
  --connection "Host=localhost;Port=5433;Database=orbit_trust;Username=munimg;Password=postgres"

# Verify migrations applied
dotnet ef migrations list \
  --startup-project ../Orbit.Trust.Api \
  --connection "Host=localhost;Port=5433;Database=orbit_trust;Username=munimg;Password=postgres"
```

Expected migrations:
1. `20261204124316_InitialCreate` - Core schema
2. `20261205122237_AddPhase9Entities` - DPDP compliance entities
3. `20261205132708_AddCompliancePackArchitecture` - Compliance pack framework
4. `20261205133229_AddIndiaDpdpCompliancePack` - India DPDP seed data

## Step 4: Verify API Startup

```bash
# Check API logs
docker compose logs -f api

# Or test endpoints directly
curl http://localhost:8080/health
curl http://localhost:8080/api/products
```

## Step 5: OAuth 2.0 Client Setup

ORBIT TRUST uses OpenIddict for OAuth 2.0. The development environment includes a pre-configured client.

### Development Client Credentials

| Parameter | Value |
|-----------|-------|
| **Client ID** | `sample-privacy-app` |
| **Client Secret** | `dev-secret-change-in-production` |
| **Grant Type** | `client_credentials` |
| **Scopes** | `consents.read consents.write privacy.read privacy.write audit.read` |
| **Token Endpoint** | `http://localhost:8080/connect/token` |

### Test Token Acquisition

```bash
# Request access token
curl -X POST http://localhost:8080/connect/token \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "grant_type=client_credentials" \
  -d "client_id=sample-privacy-app" \
  -d "client_secret=dev-secret-change-in-production" \
  -d "scope=consents.read consents.write privacy.read privacy.write audit.read"

# Expected response:
# {
#   "access_token": "eyJhbGciOiJSUzI1NiIs...",
#   "token_type": "Bearer",
#   "expires_in": 7200,
#   "scope": "consents.read consents.write privacy.read privacy.write audit.read"
# }
```

### Use Token for API Calls

```bash
# Set token variable (replace with actual token)
TOKEN="eyJhbGciOiJSUzI1NiIs..."

# Test authenticated endpoint
curl -H "Authorization: Bearer $TOKEN" \
  http://localhost:8080/api/consents/purposes
```

## Step 6: Run SamplePrivacyApp

The SamplePrivacyApp is a complete independent demonstration.

```bash
# Navigate to sample app
cd examples/SamplePrivacyApp

# Run full demonstration
dotnet run

# Or run test mode for individual operations
dotnet run test health
dotnet run test token
dotnet run test full
```

### Expected Output

```
╔═══════════════════════════════════════════════════════════════╗
║           SamplePrivacyApp - ORBIT TRUST Demo                  ║
║         Independent Developer Demonstration                    ║
╚═══════════════════════════════════════════════════════════════╝

STEP 1: Connecting to ORBIT TRUST instance
  ✓ API reachable at http://localhost:8080
  ✓ Health status: Healthy
  ✓ Version: 1.0.0

STEP 2: Obtaining OAuth access token
  ✓ Token type: Bearer
  ✓ Expires in: 7200 seconds
  ✓ Scopes: consents.read, consents.write, privacy.read, privacy.write, audit.read

STEP 3: Creating privacy notice
  ✓ Privacy notice created: xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
  ...

STEP 12: Exporting sample evidence report
  ✓ Evidence report exported
  ✓ Report saved to: evidence-report-20261205-123456.json

╔════════════════════════════════════════════════════════════════╗
║              DEMONSTRATION COMPLETE                            ║
╚════════════════════════════════════════════════════════════════╝
```

## Step 7: Verify Operations Manually

You can also test individual API endpoints manually:

### Privacy Notices

```bash
# Create privacy notice
curl -X POST http://localhost:8080/api/privacy/notices \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "organizationId": "00000000-0000-0000-0000-000000000001",
    "productCode": "sample-privacy-app",
    "version": "1.0.0",
    "title": "Test Notice",
    "description": "Test privacy notice",
    "effectiveDate": "2026-12-05T00:00:00Z",
    "dataController": {"name": "Test", "contactEmail": "test@example.com"},
    "purposes": [{"code": "test", "description": "Test", "legalBasis": "consent"}],
    "dataCategories": ["test"],
    "retentionPeriods": [{"category": "test", "periodDays": 30}],
    "thirdPartySharing": [],
    "dataSubjectRights": ["access"],
    "contactEmail": "test@example.com",
    "language": "en"
  }'
```

### Consent Purposes

```bash
# Register consent purpose
curl -X POST http://localhost:8080/api/consents/purposes \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "code": "analytics",
    "name": "Analytics",
    "description": "Product analytics",
    "legalBasis": "consent",
    "categories": ["usage"],
    "retentionDays": 365,
    "required": false
  }'
```

### Consents

```bash
# Record consent
curl -X POST http://localhost:8080/api/consents \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
    "productCode": "sample-privacy-app",
    "purpose": "analytics",
    "granted": true,
    "legalBasis": "consent"
  }'

# Get consent
curl -H "Authorization: Bearer $TOKEN" \
  http://localhost:8080/api/consents/{consent-id}

# Withdraw consent
curl -X POST http://localhost:8080/api/consents/{consent-id}/withdraw \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"reason": "User withdrew", "withdrawnBy": "user"}'
```

### Data Principal Requests

```bash
# Submit request
curl -X POST http://localhost:8080/api/privacy/requests \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
    "organizationId": "00000000-0000-0000-0000-000000000001",
    "requestType": "access",
    "description": "Request all my data"
  }'

# Check status
curl -H "Authorization: Bearer $TOKEN" \
  http://localhost:8080/api/privacy/requests/{request-id}
```

### Audit Events

```bash
# Create audit event
curl -X POST http://localhost:8080/api/audit/events \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "organizationId": "00000000-0000-0000-0000-000000000001",
    "eventType": "consent_recorded",
    "category": "privacy",
    "severity": "information",
    "userId": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
    "resourceType": "consent",
    "resourceId": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
    "description": "Test audit event",
    "metadata": {"source": "manual-test"},
    "correlationId": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
    "timestamp": "2026-12-05T12:00:00Z"
  }'
```

### Compliance Evidence

```bash
# Get evidence
curl -H "Authorization: Bearer $TOKEN" \
  "http://localhost:8080/api/compliance/evidence?organizationId=00000000-0000-0000-0000-000000000001&limit=10"

# Export report
curl -X POST http://localhost:8080/api/compliance/evidence/export \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "organizationId": "00000000-0000-0000-0000-000000000001",
    "startDate": "2026-11-05T00:00:00Z",
    "endDate": "2026-12-05T00:00:00Z",
    "includeConsents": true,
    "includeDataPrincipalRequests": true,
    "includeAuditEvents": true,
    "includePrivacyNotices": true,
    "format": "json"
  }'
```

## Development-Only Credentials

**⚠️ THESE CREDENTIALS ARE FOR DEVELOPMENT ONLY - NEVER USE IN PRODUCTION**

| Credential | Value | Notes |
|------------|-------|-------|
| PostgreSQL Host | `localhost` | |
| PostgreSQL Port | `5433` | Mapped from container 5432 |
| PostgreSQL Database | `orbit_trust` | |
| PostgreSQL User | `munimg` | |
| PostgreSQL Password | `postgres` | **Change in production** |
| API Base URL | `http://localhost:8080` | |
| OAuth Client ID | `sample-privacy-app` | Pre-seeded in dev |
| OAuth Client Secret | `dev-secret-change-in-production` | **Change in production** |
| Organization ID | `00000000-0000-0000-0000-000000000001` | Default dev org |
| Tenant ID | `00000000-0000-0000-0000-000000000001` | Default dev tenant |

## Troubleshooting

### Docker Compose Issues

```bash
# Reset everything
docker compose down -v
docker compose up -d --build

# Check logs
docker compose logs postgres
docker compose logs api
```

### Database Connection Issues

```bash
# Test PostgreSQL connection
docker exec -it orbit-trust-postgres pg_isready -U munimg -d orbit_trust

# Check migration status
cd src/backend/src/Orbit.Trust.Infrastructure
dotnet ef migrations list --startup-project ../Orbit.Trust.Api
```

### API Not Responding

```bash
# Check API logs
docker compose logs api --tail 100

# Verify ports
netstat -an | findstr 8080  # Windows
netstat -an | grep 8080     # Linux/macOS
```

### Authentication Failures

```bash
# Verify client exists in OpenIddict
curl -H "Authorization: Bearer $TOKEN" \
  http://localhost:8080/api/consents/purposes

# Check token endpoint
curl -X POST http://localhost:8080/connect/token \
  -d "grant_type=client_credentials&client_id=sample-privacy-app&client_secret=dev-secret-change-in-production"
```

## Next Steps

1. **Explore the API** - Review [API Documentation](https://github.com/tejasultronai-alt/orbit-trust/docs)
2. **Build Your Integration** - Use the [Orbit.Trust.Sdk](../src/sdks/dotnet/Orbit.Trust.Sdk)
3. **Read Compliance Packs** - See [India DPDP Pack](../src/compliance/IndiaDpdp)
4. **Contribute** - See [CONTRIBUTING.md](../../CONTRIBUTING.md)

## Support

- **Documentation**: https://github.com/tejasultronai-alt/orbit-trust/docs
- **Issues**: https://github.com/tejasultronai-alt/orbit-trust/issues
- **Discussions**: https://github.com/tejasultronai-alt/orbit-trust/discussions
- **Security**: security@orbit-trust.example.com
