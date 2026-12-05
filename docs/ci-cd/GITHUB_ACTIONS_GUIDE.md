# GitHub Actions Guide

## Overview

This guide documents the GitHub Actions workflows for ORBIT TRUST CI/CD pipeline.

## Workflow Overview

| Workflow | File | Trigger | Purpose |
|----------|------|---------|---------|
| .NET CI | `dotnet-ci.yml` | Push, PR, manual | Build, unit tests, integration tests, CodeQL, Docker validation |
| Docker CI | `docker-ci.yml` | Push, PR, tags, manual | Docker build, Compose validation, security scan |
| Security CI | `security-ci.yml` | Push, PR, schedule, manual | Vulnerability scan, CodeQL, secret scan, license check |
| SBOM | `sbom.yml` | Push, tags, PR, schedule | Generate SBOMs (SPDX, CycloneDX) |
| Provenance | `provenance.yml` | Tags, manual | Build provenance, SLSA L3, signing |
| Release Verification | `release-verification.yml` | Manual | Release validation |

---

## Workflow Details

### dotnet-ci.yml

**Triggers:** Push to main, PR to main, manual dispatch

**Jobs:**
1. **build-and-test** — Restore, build, unit tests
2. **integration-tests** — PostgreSQL service, migrations, integration tests
3. **codeql-analysis** — CodeQL security analysis
4. **docker-build** — Docker image validation
5. **build-summary** — Aggregated summary

**Required Checks for PR:**
- `build-and-test`
- `integration-tests` (when tests exist)
- `codeql-analysis`

### docker-ci.yml

**Triggers:** Push to main, PR, tags, manual

**Jobs:**
1. **validate-dockerfile** — hadolint, compose validation
2. **build-api-image** — Multi-stage build, cache, SBOM, provenance
3. **compose-validation** — Compose syntax, service config
4. **compose-integration-test** — Full stack test with PostgreSQL
4. **security-scan** — Trivy vulnerability scan
5. **docker-summary** — Aggregated summary

### security-ci.yml

**Triggers:** Push, PR, weekly schedule, manual

**Jobs:**
1. **nuget-vulnerability-scan** — `dotnet list package --vulnerable`
2. **codeql-analysis** — CodeQL security + quality queries
3. **dependency-review** — PR dependency review
3. **secret-scanning** — Gitleaks secret detection
4. **deprecated-dependency-report** — Deprecated package tracking
5. **license-compliance** — Apache-2.0 compatibility check
6. **security-summary** — Aggregated report

### sbom.yml

**Triggers:** Push to main, tags, PR, weekly schedule

**Jobs:**
1. **dotnet-sbom** — SPDX 2.3 + CycloneDX for .NET solution
3. **docker-sbom** — SPDX + CycloneDX for Docker image
4. **npm-sbom** — TypeScript SDK (when implemented)
5. **sbom-summary** — Aggregated report

### provenance.yml

**Triggers:** Tags (v*), manual dispatch

**Jobs:**
1. **build-and-attest** — Full build, test, Docker, SBOM, SLSA provenance, Cosign signing
2. **verify-provenance** — SLSA verification, signature verification
3. **provenance-summary** — Aggregated report

### release-verification.yml

**Trigger:** Manual workflow dispatch with version input

**Jobs:**
1. **preflight-checks** — Tag validation, signature check
2. **build-verification** — Clean build, artifact verification
3. **test-verification** — Unit + integration tests
4. **security-verification** — Vuln scan, license check, deprecated deps
5. **docker-verification** — Docker build, Trivy scan
6. **sbom-verification** — SBOM generation and validation
6. **docker-verification** — Docker image verification
6. **release-summary** — Aggregated pass/fail

### release-verification.yml

Manual workflow for release validation before publication.

### dependabot.yml

Configures Dependabot for:
- NuGet (weekly, grouped by framework)
- GitHub Actions (weekly)
- Docker (weekly)
- npm (when TypeScript SDK exists)

---

## Required Secrets

| Secret | Purpose | Required For |
|--------|---------|--------------|
| `GITHUB_TOKEN` | Built-in | All workflows |
| `CODEQL_TOKEN` | CodeQL analysis | CodeQL workflow |
| `GITHUB_TOKEN` | Built-in | All workflows |

No additional secrets required for CI. Production secrets managed separately.

---

## Running Workflows Locally

### Using `act` (local GitHub Actions runner)

```bash
# Install act
brew install act  # macOS
# or
curl -s https://raw.githubusercontent.com/nektos/act/master/install.sh | sudo bash  # Linux

# Run specific workflow
act -W .github/workflows/dotnet-ci.yml -j build-and-test

# Run with specific event
act push -W .github/workflows/dotnet-ci.yml

# Run with secrets
act -s GITHUB_TOKEN=${GITHUB_TOKEN}
```

### Using `act` with Docker

```bash
# Requires Docker
act -P ubuntu-latest=catthehacker/ubuntu:act-latest
```

---

## Local Testing

### Full CI Simulation

```bash
#!/bin/bash
# scripts/ci-local.sh

set -euo pipefail

echo "🔍 Running local CI simulation..."

# 1. Restore
dotnet restore src/Orbit.Trust.sln

# 2. Build
dotnet build src/Orbit.Trust.sln --configuration Release --no-restore

# 3. Unit tests (when available)
if [ -d "tests/unit" ] && [ "$(ls -A tests/unit)" ]; then
  dotnet test tests/unit --configuration Release --no-build
fi

# 3. Docker build
docker compose build

# 4. Security scan
dotnet list package --vulnerable --include-transitive

# 5. License check
dotnet tool install --global dotnet-licenses
dotnet-licenses --input src/Orbit.Trust.sln --format csv --output licenses.csv

echo "✅ Local CI simulation complete"
```

### Docker Compose Test

```bash
#!/bin/bash
# scripts/test-compose.sh

set -euo pipefail

echo "🐳 Testing Docker Compose..."

# Start services
docker compose up -d postgres

# Wait for PostgreSQL
for i in {1..30}; do
  if docker exec $(docker compose ps -q postgres) pg_isready -U munimg -d orbit_trust; then
    break
  fi
  sleep 2
done

# Run migrations
cd src/backend/src/Orbit.Trust.Infrastructure
dotnet ef database update --startup-project ../Orbit.Trust.Api --connection "Host=localhost;Port=5432;Database=orbit_trust;Username=munimg;Password=postgres"

# Start API
docker compose up -d api

# Wait for API
for i in {1..30}; do
  if curl -f http://localhost:8080/health; then
    break
  fi
  sleep 2
done

# Test endpoints
curl -f http://localhost:8080/health
curl -f http://localhost:8080/api/products

# Cleanup
docker compose down -v

echo "✅ Docker Compose test passed"
```

---

## Troubleshooting

### Common Issues

| Issue | Cause | Solution |
|-------|-------|----------|
| `dotnet restore` fails | NuGet cache corrupted | `dotnet nuget locals all --clear` |
| Docker build fails | BuildKit not enabled | `export DOCKER_BUILDKIT=1` |
| PostgreSQL connection refused | Container not ready | Increase healthcheck retries |
| CodeQL fails | Build failed | Check build logs first |
| Secret scanning fails | Gitleaks not installed | `brew install gitleaks` |

### Debugging Failed Workflows

```bash
# View workflow logs
gh run view <run-id> --log

# Download artifacts
gh run download <run-id>

# Re-run failed job
gh run rerun <run-id> --failed
```

---

## Workflow Permissions Reference

### Minimum Permissions by Workflow

| Workflow | permissions |
|----------|-------------|
| dotnet-ci.yml | `contents: read`, `checks: write`, `pull-requests: write` |
| docker-ci.yml | `contents: read`, `packages: read`, `attestations: write`, `id-token: write` |
| security-ci.yml | `contents: read`, `security-events: write`, `packages: read` |
| sbom.yml | `contents: read`, `attestations: write`, `id-token: write` |
| provenance.yml | `contents: read`, `id-token: write`, `attestations: write`, `packages: write` |
| release-verification.yml | `contents: read`, `packages: read`, `attestations: read` |

---

## Adding New Workflows

1. Create workflow file in `.github/workflows/`
2. Follow naming convention: `<purpose>.yml`
3. Set minimal permissions
3. Pin action versions to SHA
4. Add to `docs/ci-cd/GITHUB_ACTIONS_GUIDE.md`
4. Test locally with `act` if possible
5. Document in `CI_WORKFLOW_ARCHITECTURE.md`

---

## Resources

- [GitHub Actions Documentation](https://docs.github.com/en/actions)
- [GitHub Actions Security](https://docs.github.com/en/actions/security-guides)
- [CodeQL Documentation](https://codeql.github.com/docs/)
- [Dependabot Configuration](https://docs.github.com/en/code-security/dependabot)
- [SLSA Provenance](https://slsa.dev/provenance/v1)
- [Cosign Documentation](https://docs.sigstore.dev/cosign/overview/)
- [SLSA GitHub Generator](https://github.com/slsa-framework/slsa-github-generator)