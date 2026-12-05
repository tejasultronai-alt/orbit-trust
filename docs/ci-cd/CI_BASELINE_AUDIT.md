# CI Baseline Audit

**Date**: 2026-12-05  
**Repository**: `E:\OpenSource\orbit-trust` (staging)  
**Auditor**: Phase 10 Step 11 — CI/CD Setup

---

## Solution Structure

### Solution File
**Path**: `src/Orbit.Trust.sln/Orbit.Trust.slnx`

### Projects (7 total)

| # | Project | Path | Type | Target Framework |
|---|---------|------|------|------------------|
| 1 | Orbit.Trust.Api | `src/backend/src/Orbit.Trust.Api/Orbit.Trust.Api.csproj` | Web API | net10.0 |
| 2 | Orbit.Trust.Application | `src/backend/src/Orbit.Trust.Application/Orbit.Trust.Application.csproj` | Class Library | net10.0 |
| 3 | Orbit.Trust.Contracts | `src/backend/src/Orbit.Trust.Contracts/Orbit.Trust.Contracts.csproj` | Class Library | net10.0 |
| 4 | Orbit.Trust.Domain | `src/backend/src/Orbit.Trust.Domain/Orbit.Trust.Domain.csproj` | Class Library | net10.0 |
| 5 | Orbit.Trust.Identity | `src/backend/src/Orbit.Trust.Identity/Orbit.Trust.Identity.csproj` | Class Library | net10.0 |
| 6 | Orbit.Trust.Infrastructure | `src/backend/src/Orbit.Trust.Infrastructure/Orbit.Trust.Infrastructure.csproj` | Class Library | net10.0 |
| 7 | Orbit.Trust.Sdk | `src/sdks/dotnet/Orbit.Trust.Sdk/Orbit.Trust.Sdk.csproj` | Class Library | net10.0 |

### Project Dependencies

```
Orbit.Trust.Api
  ├── Orbit.Trust.Application
  ├── Orbit.Trust.Infrastructure
  └── Orbit.Trust.Identity

Orbit.Trust.Application
  ├── Orbit.Trust.Domain
  └── Orbit.Trust.Infrastructure

Orbit.Trust.Contracts (no dependencies)

Orbit.Trust.Domain
  └── OpenIddict.EntityFrameworkCore (7.10.1)

Orbit.Trust.Identity (no dependencies)

Orbit.Trust.Infrastructure
  ├── Orbit.Trust.Domain
  └── Npgsql.EntityFrameworkCore.PostgreSQL (10.0.1)
  └── Microsoft.EntityFrameworkCore (10.0.15)
  └── Microsoft.Extensions.Configuration (10.0.0)
  └── Microsoft.Extensions.Configuration.Json (10.0.0)
  └── Microsoft.Extensions.Configuration.EnvironmentVariables (10.0.0)

Orbit.Trust.Sdk
  ├── Orbit.Trust.Domain
  └── Orbit.Trust.Contracts
```

---

## Build Commands

### Standard Build

```bash
# From repository root
dotnet restore src/Orbit.Trust.sln
dotnet build src/Orbit.Trust.sln --configuration Release --no-restore
```

### Clean Build

```bash
dotnet clean src/Orbit.Trust.sln
dotnet restore src/Orbit.Trust.sln
dotnet build src/Orbit.Trust.sln --configuration Release
```

### Test Commands (when tests exist)

```bash
# Unit tests
dotnet test tests/unit --configuration Release --no-build

# Integration tests (requires PostgreSQL)
dotnet test tests/integration --configuration Release --no-build

# SDK tests
dotnet test tests/SdkTests --configuration Release --no-build
```

---

## Docker Build

### Dockerfile Location
`src/backend/Dockerfile`

### Build Context
Root of repository (`.`)

### Build Command

```bash
docker compose build
# or
docker build -f src/backend/Dockerfile -t orbittrust/api:latest .
```

### Docker Compose Services

| Service | Image | Ports | Health Check |
|---------|-------|-------|--------------|
| postgres | postgres:16 | 5433:5432 | pg_isready |
| api | Built from Dockerfile | 8080:8080 | curl /health |

### Environment Variables

| Variable | Source | Required |
|----------|--------|----------|
| `DefaultConnection__Host` | compose env | Yes |
| `DefaultConnection__Port` | compose env | Yes |
| `DefaultConnection__Database` | compose env | Yes |
| `DefaultConnection__Username` | compose env | Yes |
| `DefaultConnection__Password_FILE` | Docker secret | Yes |
| `OPENIDDICT_SIGNING_CERT_PATH` | compose env | Production only |
| `OPENIDDICT_ENCRYPTION_CERT_PATH` | compose env | Production only |
| `OPENIDDICT_CERT_PASSWORD_FILE` | Docker secret | Production only |
| `ASPNETCORE_ENVIRONMENT` | compose env | Yes |
| `ASPNETCORE_URLS` | compose env | Yes |

---

## Test Structure

### Test Directories (Currently Empty)

| Directory | Purpose | Status |
|-----------|---------|--------|
| `tests/unit` | Unit tests | Empty |
| `tests/integration` | Integration tests | Empty |
| `tests/SdkTests` | SDK integration tests | Empty |

### Test Projects (When Created)

| Project | Purpose | Dependencies |
|---------|---------|--------------|
| `tests/unit/Orbit.Trust.UnitTests` | Unit tests | Domain, Application, Contracts |
| `tests/integration/Orbit.Trust.IntegrationTests` | Integration tests | Api, Infrastructure, PostgreSQL |
| `tests/SdkTests/Orbit.Trust.Sdk.Tests` | SDK tests | Sdk, Contracts |

---

## Current Build Baseline

### Build Status

```bash
dotnet build src/Orbit.Trust.sln --configuration Release --no-restore
```

**Result**: ✅ **Build Succeeded**

### Warning Baseline

| Warning ID | Count | Location | Status |
|------------|-------|----------|--------|
| SYSLIB0057 | 2 | Program.cs (X509Certificate2 constructor) | ACCEPTED_RISK |
| CS8600 | 4 | Program.cs (nullable conversions) | VERIFIED |
| CS8601 | 5 | Program.cs, RetentionPolicyService.cs | VERIFIED |
| CS8602 | 1 | OrbitTrustSeed.cs | VERIFIED |
| CS8603 | 1 | RetentionPolicyService.cs | VERIFIED |

**Total**: 13 warnings (0 errors)

**Note**: These warnings are pre-existing and documented in the security audit. They do not block CI.

---

## Database Migrations

### Migration Files

| Migration | Description | Date |
|-----------|-------------|------|
| `20261204124316_InitialCreate` | Initial schema | 2026-12-04 |
| `20261205122237_AddPhase9Entities` | Phase 9 DPDP entities | 2026-12-05 |
| `20261205132708_AddCompliancePackArchitecture` | Compliance pack entities | 2026-12-05 |
| `20261205133229_AddIndiaDpdpCompliancePack` | India DPDP seed data | 2026-12-05 |

### Migration Commands

```bash
# Add migration
dotnet ef migrations add "MigrationName" \
  --project src/backend/src/Orbit.Trust.Infrastructure \
  --startup-project src/backend/src/Orbit.Trust.Api

# Apply migrations
dotnet ef database update \
  --project src/backend/src/Orbit.Trust.Infrastructure \
  --startup-project src/backend/src/Orbit.Trust.Api

# Remove last migration
dotnet ef migrations remove \
  --project src/backend/src/Orbit.Trust.Infrastructure \
  --startup-project src/backend/src/Orbit.Trust.Api
```

---

## Security Configuration

### OpenIddict Configuration

| Setting | Value |
|---------|-------|
| Version | 7.10.1 |
| Flow | Client Credentials |
| Token Lifetime | 2 hours |
| Signing Algorithm | RS256 |
| Token Endpoint | `/connect/token` |
| Scopes | `consents.read`, `consents.write`, `privacy.read`, `privacy.write` |

### Security Headers

| Header | Value |
|--------|-------|
| X-Content-Type-Options | nosniff |
| X-Frame-Options | DENY |
| X-XSS-Protection | 1; mode=block |
| Referrer-Policy | strict-origin-when-cross-origin |
| Permissions-Policy | geolocation=(), microphone=(), camera=() |

### Rate Limiting

| Endpoint | Limit | Window |
|----------|-------|--------|
| `/connect/token` | 10 req | 1 minute |
| `/api/consents` | 100 req | 1 minute |
| `/api/privacy` | 50 req | 1 minute |

### CORS Policy

| Environment | Origins |
|-------------|---------|
| Development | * (allow all) |
| Production | `https://orbitinsta.in`, `https://www.orbitinsta.in` |

---

## Docker Security

### Base Images

| Stage | Image | Digest (Recommended) |
|-------|-------|---------------------|
| Build | `mcr.microsoft.com/dotnet/sdk:10.0` | Pin by digest in production |
| Runtime | `mcr.microsoft.com/dotnet/aspnet:10.0` | Pin by digest in production |

### Security Features

| Feature | Implementation |
|---------|----------------|
| Non-root user | UID 1001 (appuser) |
| Read-only rootfs | Not implemented (recommended) |
| Capabilities dropped | Not implemented (recommended) |
| Secrets | Docker secrets (certs, DB password) |
| Certificates | Mounted read-only volume |

---

## CI/CD Baseline Summary

| Component | Status | Notes |
|-----------|--------|-------|
| Solution restore | ✅ | Works |
| Solution build | ✅ | 13 warnings, 0 errors |
| Unit tests | ❌ | No tests exist |
| Integration tests | ❌ | No tests exist |
| Docker build | ✅ | Multi-stage works |
| Docker Compose | ✅ | Services defined |
| Database migrations | ✅ | 4 migrations |
| Security config | ✅ | OpenIddict 7.10.1 |
| Security audit | ✅ | Phase 10 Step 9 complete |

---

## Next Steps for CI/CD

1. **Create .github/workflows/dotnet-ci.yml** — .NET build, test, restore
2. **Create .github/workflows/docker-ci.yml** — Docker build, Compose validation
3. **Create .github/workflows/security-ci.yml** — CodeQL, vulnerability scan, secrets
4. **Create .github/workflows/release-verification.yml** — Release validation
4. **Create .github/dependabot.yml** — Dependency updates
4. **Create .github/workflows/sbom.yml** — SBOM generation
5. **Create .github/workflows/provenance.yml** — Build provenance/attestations
6. **Create PR quality gates** — Branch protection, required checks
6. **Document everything** in `docs/ci-cd/`

---

## Build Warning Summary (Final)

| Project | Warning | Count | Action |
|---------|---------|-------|--------|
| Orbit.Trust.Api | SYSLIB0057 | 2 | Accepted risk (migrate to X509CertificateLoader) |
| Orbit.Trust.Api | CS8600 | 4 | Nullable context (verified) |
| Orbit.Trust.Api | CS8601 | 5 | Nullable context (verified) |
| Orbit.Trust.Infrastructure | CS8602 | 1 | Seed data guard |
| Orbit.Trust.Application | CS8603 | 1 | Nullable return (verified) |

**Total: 13 warnings, 0 errors** — All documented, none blocking.