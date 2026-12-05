# SamplePrivacyApp

Independent developer demonstration of ORBIT TRUST platform capabilities.

This is a **completely independent** sample application that connects to a running ORBIT TRUST instance via its public API. It does not import any internal ORBIT product source code.

## Features Demonstrated

1. **Connect** to a running ORBIT TRUST instance
2. **Obtain OAuth 2.0 access token** via Client Credentials flow
3. **Create a privacy notice** for a product
4. **Configure consent purposes** with legal bases
5. **Record consent** for a data principal
6. **Retrieve consent** records
7. **Withdraw consent** (right to withdraw)
8. **Submit Data Principal requests** (access, erasure, etc.)
9. **Retrieve request status**
10. **Create audit events** for compliance tracking
11. **Display compliance evidence**
12. **Export evidence reports** (JSON)

## Prerequisites

- .NET 10 SDK
- Running ORBIT TRUST instance (via Docker Compose)
- PostgreSQL 16 (included in Docker Compose)

## Quick Start

### 1. Start ORBIT TRUST Platform

```bash
# From repository root
docker compose up -d
```

Wait for services to be healthy:
```bash
docker compose ps
# Both postgres and api should show "healthy"
```

### 2. Configure SamplePrivacyApp

Edit `appsettings.json` or set environment variables:

```json
{
  "OrbitTrust": {
    "ApiBaseUrl": "http://localhost:8080",
    "ClientId": "sample-privacy-app",
    "ClientSecret": "dev-secret-change-in-production",
    "OrganizationId": "00000000-0000-0000-0000-000000000001",
    "ProductCode": "sample-privacy-app",
    "TenantId": "00000000-0000-0000-0000-000000000001"
  }
}
```

### 3. Run the Demo

```bash
cd examples/SamplePrivacyApp
dotnet run
```

### 4. Run Test Mode (Individual Operations)

```bash
# Test health endpoint
dotnet run test health

# Test OAuth token
dotnet run test token

# Test privacy notice creation
dotnet run test privacy-notice

# Test consent purposes
dotnet run test purposes

# Test full suite
dotnet run test full
```

## Environment Variables

| Variable | Default | Description |
|----------|---------|-------------|
| `ORBIT_API_URL` | `http://localhost:8080` | ORBIT TRUST API base URL |
| `ORBIT_CLIENT_ID` | `sample-privacy-app` | OAuth client ID |
| `ORBIT_CLIENT_SECRET` | `dev-secret-change-in-production` | OAuth client secret |
| `ORBIT_ORG_ID` | `00000000-0000-0000-0000-000000000001` | Organization ID |
| `ASPNETCORE_ENVIRONMENT` | `Development` | Environment name |

## Development Credentials

**⚠️ DEVELOPMENT ONLY - DO NOT USE IN PRODUCTION**

| Credential | Value |
|------------|-------|
| Client ID | `sample-privacy-app` |
| Client Secret | `dev-secret-change-in-production` |
| Organization ID | `00000000-0000-0000-0000-000000000001` |
| Tenant ID | `00000000-0000-0000-0000-000000000001` |

These credentials are pre-seeded in the development Docker Compose environment.

## API Endpoints Used

| Operation | Endpoint | Method |
|-----------|----------|--------|
| Health check | `/health` | GET |
| OAuth token | `/connect/token` | POST |
| Privacy notices | `/api/privacy/notices` | POST, GET |
| Consent purposes | `/api/consents/purposes` | POST |
| Consents | `/api/consents` | POST, GET |
| Consent withdrawal | `/api/consents/{id}/withdraw` | POST |
| Data Principal requests | `/api/privacy/requests` | POST, GET |
| Audit events | `/api/audit/events` | POST |
| Compliance evidence | `/api/compliance/evidence` | GET |
| Evidence export | `/api/compliance/evidence/export` | POST |

## Project Structure

```
SamplePrivacyApp/
├── Program.cs              # Main entry point + test mode
├── SamplePrivacyAppDemo.cs # Full demonstration workflow
├── TestMode.cs             # Individual operation testing
├── SamplePrivacyApp.csproj # Project file
├── appsettings.json        # Production configuration
├── appsettings.Development.json # Development configuration
└── README.md               # This file
```

## Running in CI/CD

The SamplePrivacyApp can be run as an integration test in CI pipelines:

```yaml
# Example GitHub Actions step
- name: Run SamplePrivacyApp Integration Test
  run: |
    docker compose up -d
    # Wait for health
    sleep 30
    cd examples/SamplePrivacyApp
    dotnet run test full
```

## Troubleshooting

### Connection Refused
- Ensure Docker Compose services are running: `docker compose ps`
- Check API health: `curl http://localhost:8080/health`
- Verify ports: API on 8080, PostgreSQL on 5433

### Authentication Failed
- Verify client credentials in appsettings.json match ORBIT TRUST registration
- Check that the client exists: `docker compose logs api | grep sample-privacy-app`
- Ensure client has required scopes: `consents.read consents.write privacy.read privacy.write audit.read`

### Database Errors
- Run migrations: `cd src/backend/src/Orbit.Trust.Infrastructure && dotnet ef database update --startup-project ../Orbit.Trust.Api`
- Check PostgreSQL logs: `docker compose logs postgres`

## License

Apache 2.0 - See [LICENSE](../../LICENSE) for details.