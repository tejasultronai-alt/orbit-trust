# ORBIT TRUST — Service Health Checklist

## Pre-Deployment Checklist

### Code Verification
- [ ] `dotnet build` — 0 errors, 0 warnings
- [ ] `dotnet restore` — All 7 projects resolved
- [ ] `dotnet list package --include-transitive --vulnerable` — Zero vulnerable packages
- [ ] `npm run check` (ORBIT INSTA) — 0 TypeScript errors, 0 warnings
- [ ] `npm run build` (ORBIT INSTA) — SUCCESS
- [ ] OpenIddict 7.10.1 packages aligned across all projects
- [ ] EF Core 10.0.15 migrations verified (InitialCreate with 23 tables)
- [ ] System.Security.Cryptography.Pkcs removed (was unnecessary dependency)

### Docker Configuration
- [ ] `docker compose config` — Validates without errors
- [ ] `docker compose build api` — Image built successfully
- [ ] Multi-stage Dockerfile with correct project references
- [ ] Internal network: `orbittrust-network` (bridge driver)
- [ ] Service DNS resolution: API → PostgreSQL via `Host=postgres;Port=5432`
- [ ] Port mapping: `5433:5432` (host:container) — noted environment limitation
- [ ] Non-root user: UID 1001 in API container
- [ ] Secrets mounted: `openiddict_cert_password`, `db_password`
- [ ] Certificate volume: `./certs:/app/certs:ro` (read-only)
- [ ] Health checks configured (PostgreSQL: `pg_isready`, API: `curl localhost:8080/health`)

### Environment Configuration
- [ ] `.env.example` created (without real secrets)
- [ ] `ASPNETCORE_ENVIRONMENT=Production` for production deployments
- [ ] `DefaultConnection__Host=postgres` (Docker Compose service name)
- [ ] `DefaultConnection__Port=5432` (PostgreSQL internal port)
- [ ] `DefaultConnection__Database=orbit_trust`
- [ ] `DefaultConnection__Username=munimg`
- [ ] `DefaultConnection__Password_FILE=/run/secrets/db_password`
- [ ] `OPENIDDICT_SIGNING_CERT_PATH=/app/certs/signing.pfx`
- [ ] `OPENIDDICT_ENCRYPTION_CERT_PATH=/app/certs/encryption.pfx`
- [ ] `OPENIDDICT_CERT_PASSWORD_FILE=/run/secrets/openiddict_cert_password`
- [ ] `CORS_ALLOWED_ORIGINS=https://orbitinsta.in,https://www.orbitinsta.in`
- [ ] `ORBIT_TRUST_ENABLED=false` (preserves D1 behavior)
- [ ] Rate limiting parameters configured (Token: 10/min, Consents: 100/min, Privacy: 50/min)
- [ ] Certificate password not set to development value in production

### OpenIddict Configuration
- [ ] `AddCore()` with `UseEntityFrameworkCore().UseDbContext<OrbitTrustDbContext>()`
- [ ] `AddServer()` with `/connect/token`, Client Credentials flow, 2hr tokens
- [ ] `AddValidation()` with `UseLocalServer()` + `UseAspNetCore()`
- [ ] 4 scope-based policies: ConsentsRead/ConsentsWrite/PrivacyRead/PrivacyWrite
- [ ] Service client `orbit-insta-service` registered via `IOpenIddictApplicationManager`
- [ ] Client secrets auto-hashed by OpenIddict (PBKDF2-SHA256)
- [ ] Development: `AddDevelopmentSigningCertificate()` + `AddDevelopmentEncryptionCertificate()`
- [ ] Production: Certificates loaded from mounted volume

### Database Configuration
- [ ] PostgreSQL 16 database `orbit_trust` created
- [ ] Migration role `orbit_trust_migrate` with CREAT/ALTER/DROP permissions
- [ ] Runtime role `orbit_trust_runtime` with SELECT/INSERT/UPDATE/DELETE on tables
- [ ] No unrestricted admin privileges for runtime role
- [ ] Tenant/product isolation enforced (UserId, ProductCode filtering)
- [ ] Seed data populated (products, roles, permissions)
- [ ] Foreign key constraints enforced
- [ ] Indexes created for performance and constraint enforcement

### Security Controls
- [ ] CORS: Production explicit allowlist, no wildcard with credentials
- [ ] Rate limiting: Per-endpoint fixed windows with 429 responses
- [ ] Audit logging middleware active (structured JSON, correlation IDs)
- [ ] IP pseudonymization: SHA-256 hash (first 16 chars) — raw IP never logged
- [ ] Security headers configured:
  - [ ] `X-Content-Type-Options: nosniff`
  - [ ] `X-Frame-Options: DENY`
  - [ ] `X-XSS-Protection: 1; mode=block`
  - [ ] `Referrer-Policy: strict-origin-when-cross-origin`
  - [ ] `Permissions-Policy: geolocation=(), microphone=(), camera=()`
- [ ] HTTPS/TLS configured (production certificates from mounted volume)
- [ ] HSTS configured (per deployment guide)
- [ ] Trusted forwarded headers only (never from untrusted clients)

### ORBIT INSTA Integration
- [ ] ORBIT INSTA website files verified intact (not modified)
- [ ] DPDP rules table preserved
- [ ] Consent forms preserved
- [ ] Privacy notices preserved
- [ ] Worker routes preserved
- [ ] `ORBIT_TRUST_ENABLED=false` in production configuration
- [ ] Adapter `orbit-trust.adapter.ts` compiles (`npm run check` ✅)
- [ ] Adapter builds successfully (`npm run build` ✅)
- [ ] OAuth 2.0 Client Credentials flow tested (token caching, consent ops, privacy ops)
- [ ] Feature flag behavior verified (`false` = D1, `true` = OAuth)
- [ ] Correlation IDs implemented in adapter
- [ ] Sensitive data redaction implemented (CC, Aadhaar, PAN, passport)
- [ ] Error handling with D1 fallback verified

### Backup & Recovery
- [ ] Daily pg_dump backup script documented (`docs/deployment/BACKUP_RESTORE_GUIDE.md`)
- [ ] WAL archiving configuration documented
- [ ] Restore script documented (`restore-db.sh`)
- [ ] Retention policy: 30 days for database backups, 90 days for certificates
- [ ] RTO/RPO targets documented (API: 15min/0, DB: 1hr/24hr, Certificates: 30min/0)
- [ ] Backup integrity verified (sha256 checksums)
- [ ] Point-in-Time Recovery (PITR) configuration documented
- [ ] Never restore over original database (use isolated staging)

### Monitoring & Observability
- [ ] Prometheus metrics endpoint `/metrics` exposed
- [ ] Health endpoints: `/health` (liveness), `/health/ready` (readiness)
- [ ] Structured JSON logging configured (correlation IDs, IP hashing)
- [ ] Audit log fields verified (timestamp, correlation_id, method, path, status_code, duration_ms, client_ip, user_agent, scopes)
- [ ] Alert rules configured (APIDown, HighErrorRate, HighLatency, DatabaseDown, CertificateExpiring)
- [ ] Log destinations configured (production: Seq/ELK/Splunk/Datadog)
- [ ] Disk usage monitoring configured (PostgreSQL data directory, certificate directory)

### Deployment Procedures
- [ ] Production Deployment Guide reviewed (`docs/deployment/PRODUCTION_DEPLOYMENT_GUIDE.md`)
- [ ] Rollback Guide reviewed (`docs/deployment/ROLLBACK_GUIDE.md`)
- [ ] Backup & Recovery Guide reviewed (`docs/deployment/BACKUP_RESTORE_GUIDE.md`)
- [ ] Certificate Rotation Guide reviewed (`docs/security/KEY_ROTATION.md`)
- [ ] Client Credential Rotation Guide reviewed (`docs/security/OAUTH_CLIENT_MANAGEMENT.md`)
- [ ] Monitoring Guide reviewed (`docs/monitoring/MONITORING_GUIDE.md`)
- [ ] Incident Response Guide reviewed (`docs/incident/INCIDENT_RESPONSE_GUIDE.md`)
- [ ] API Integration Guide reviewed (`docs/integration/API_INTEGRATION_GUIDE.md`)
- [ ] Service Health Checklist completed (this document)

### ORBIT INSTA-Specific
- [ ] ORBIT INSTA D1 database preserved (no migration, no schema changes)
- [ ] ORBIT INSTA DPDP routes preserved (all existing pages/worksheets)
- [ ] ORBIT INSTA consent forms preserved (all existing forms)
- [ ] New adapter separately documented from pre-existing files
- [ ] `ORBIT_TRUST_ENABLED=false` does not migrate live traffic
- [ ] ORBIT INSTA `npm run check` passes (0 errors, 0 warnings)
- [ ] ORBIT INSTA `npm run build` succeeds
- [ ] Adapter `init()` function called before any other adapter functions
- [ ] Service credentials remain server-side (never exposed to browser JavaScript)

### Post-Deployment Verification
- [ ] API health endpoint: `curl http://localhost:8080/health` → `OK`
- [ ] API readiness endpoint: `curl http://localhost:8080/health/ready` → `ready`
- [ ] OAuth token issuance: `curl -X POST http://localhost:8080/connect/token -d "grant_type=client_credentials&client_id=orbit-insta-service&client_secret=<secret>"` → `access_token`
- [ ] Protected consent retrieval: `curl -H "Authorization: Bearer $TOKEN" "http://localhost:8080/api/consents?userId=test&productCode=TEST"` → consent records
- [ ] Protected consent creation: `curl -H "Authorization: Bearer $TOKEN" -X POST http://localhost:8080/api/consents -d "userId=test&productCode=TEST&purpose=test&consentText=test"` → new consent
- [ ] Protected privacy request: `curl -H "Authorization: Bearer $TOKEN" -X POST http://localhost:8080/api/privacy-requests -d "userId=test&requestType=access&details=test"` → request created
- [ ] Rate limiting test: 15 rapid token requests → HTTP 429 on 11th+ request
- [ ] CORS test: Preflight OPTIONS with approved origin → 200 with CORS headers
- [ ] CORS test: Unapproved origin → rejected (not in allowlist)
- [ ] Database connectivity verified (pg_isready, application can connect)
- [ ] Certificate validity verified (not expired, properly loaded)
- [ ] ORBIT INSTA adapter integration tested (both ORBIT_TRUST_ENABLED=true and =false)
- [ ] No credentials or tokens in audit logs (verified via log inspection)
- [ ] No raw IP addresses in audit logs (only SHA-256 hashed values)

## Post-Deployment Day-1 Tasks

### Within 1 Hour of Deployment
- [ ] Verify API health endpoint responds
- [ ] Verify OAuth token endpoint works with valid credentials
- [ ] Verify protected endpoints require valid scope
- [ ] Check logs for errors (first 100 lines)
- [ ] Verify database connectivity and data accessibility
- [ ] Confirm ORBIT INSTA adapter feature flag behavior
- [ ] Verify rate limiting activates at threshold

### Within 24 Hours of Deployment
- [ ] Run full OAuth flow end-to-end test
- [ ] Verify database backup performed successfully
- [ ] Check certificate validity period
- [ ] Review audit log entries for sample requests
- [ ] Monitor error rates and latency
- [ ] Verify backup restore procedure (documented, not executed on production)
- [ ] Confirm all monitoring alerts are configured
- [ ] Test rollback procedure (document only, not executed)

### Within 7 Days of Deployment
- [ ] Perform actual database backup (pg_dump)
- [ ] Verify backup integrity (sha256 checksum)
- [ ] Test Point-in-Time Recovery (PITR) in isolated environment
- [ ] Review security logs for anomalies
- [ ] Update documentation with any deployment-specific notes
- [ ] Schedule certificate expiry monitoring (90-day certs, alert at 30 days)
- [ ] Conduct team briefing on operational procedures
- [ ] Verify all contact information in Incident Response Guide is current

## Weekly Operational Tasks

### Monitoring Checks
- [ ] Review Prometheus dashboard for error rates
- [ ] Check disk usage on PostgreSQL container
- [ ] Verify backup completion (daily pg_dump)
- [ ] Check certificate expiry days remaining
- [ ] Review audit log sample entries

### Maintenance
- [ ] Rotate logs if approaching disk capacity
- [ ] Verify health check endpoints still respond
- [ ] Check for new Docker/security updates
- [ ] Review rate limiting effectiveness
- [ ] Confirm ORBIT INSTA integration still functional

### Report
- [ ] Submit weekly operational status to Engineering Lead
- [ ] Document any incidents or anomalies
- [ ] Update risk register if applicable

## Monthly Operational Tasks

### Certificate Management
- [ ] Check certificate expiry (30-day alert threshold)
- [ ] If < 30 days: schedule certificate rotation
- [ ] If < 7 days: emergency rotation procedure
- [ ] Rotate certificates following KEY_ROTATION.md

### Dependency Review
- [ ] `dotnet list package --include-transitive --vulnerable` — verify no new vulnerabilities
- [ ] Review OpenIddict version (7.10.1 current stable)
- [ ] EF Core patch level verification
- [ ] Npgsql version check

### Dependency Review
- [ ] `dotnet list package --include-transitive --deprecated` — verify no new deprecated packages
- [ ] Polly.Extensions.Http status (transitive from OpenIddict 7.10.1)
- [ ] Any package upgrades needed

### Report
- [ ] Submit monthly operational status to Engineering Lead
- [ ] Update implementation status (IMPLEMENTATION_STATUS.md)
- [ ] Plan upcoming maintenance window
- [ ] Review and update this checklist

## Quarterly Operational Tasks

### Full Health Assessment
- [ ] Complete `dotnet build` from clean state
- [ ] Full vulnerability scan `dotnet list package --include-transitive --vulnerable`
- [ ] Full deprecated package scan
- [ ] Performance benchmark (latency, throughput)
- [ ] Disk growth analysis (projected vs actual)
- [ ] Backup/restore time measurement (RTO verification)
- [ ] Certificate rotation rehearsal (documented procedure)

### Security Assessment
- [ ] CORS configuration review (confirm allowlist still correct)
- [ ] Rate limit threshold review (adjusted if traffic patterns changed)
- [ ] Database permission audit (runtime role capabilities)
- [ ] Audit log integrity verification
- [ ] Secrets management review (no secrets in source code, Git, or images)
- [ ] HSTS and HTTPS enforcement verification

### Report
- [ ] Submit quarterly assessment to Engineering Lead
- [ ] Update IMPLEMENTATION_STATUS.md with current state
- [ ] Plan quarterly maintenance window
- [ ] Assess need for any dependency upgrades
- [ ] Document lessons learned from incidents
- [ ] Assess ORBIT INSTA integration readiness for next phase

## Incident Trigger Checklist

### When to Activate Incident Response
- [ ] `/health` endpoint returns non-200 status
- [ ] `/connect/token` fails for valid client credentials
- [ ] Error rate exceeds 5% over 5 minutes
- [ ] 95th percentile latency exceeds 2 seconds
- [ ] PostgreSQL container health check fails
- [ ] OAuth scope authorization failures increase
- [ ] Rate limiting 429 responses increase unexpectedly
- [ ] CORS misconfiguration detected (unapproved origin accessing API)
- [ ] Audit log entries show credential or token exposure
- [ ] Certificate expiry within 30 days
- [ ] Database backup failure detected
- [ ] ORBIT INSTA adapter errors in production
- [ ] Feature flag ORBIT_TRUST_ENABLED causing unexpected behavior

### Immediate Actions
1. Classify severity (SEV-1 through SEV-4)
2. Page on-call engineer
3. Check relevant metrics and logs
4. Execute containment procedures (per Incident Response Guide)
5. Communicate status to team and stakeholders
6. Begin root cause analysis
7. Execute recovery procedures
8. Complete post-incident review

## Emergency Contacts

| Role | Name | Phone | Email |
|------|------|-------|-------|
| On-Call Engineer | [Rotation] | +1-xxx-xxx-xxxx | oncall@orbit.example.com |
| Engineering Lead | [Name] | +1-xxx-xxx-xxxx | lead@orbit.example.com |
| Security Lead | [Name] | +1-xxx-xxx-xxxx | security@orbit.example.com |
| DevOps Lead | [Name] | +1-xxx-xxx-xxxx | devops@orbit.example.com |
| Product Manager | [Name] | +1-xxx-xxx-xxxx | product@orbit.example.com |
| Database Administrator | [Name] | +1-xxx-xxx-xxxx | dba@orbit.example.com |

## Quick Reference: One-Command Health Check

```bash
#!/bin/bash
# oncall-health-check.sh
# Run when paged for ORBIT TRUST incident

FAILURES=0
API_URL="http://localhost:8080"  # or production URL

# 1. Health check
if curl -sf "$API_URL/health" >/dev/null 2>&1; then
    echo "✓ Health check PASS"
else
    echo "✗ Health check FAIL"
    ((FAILURES++))
fi

# 2. Readiness check
if curl -sf "$API_URL/health/ready" >/dev/null 2>&1; then
    echo "✓ Readiness check PASS"
else
    echo "✗ Readiness check FAIL"
    ((FAILURES++))
fi

# 3. OAuth token (with valid secret)
TOKEN_RESPONSE=$(curl -s -X POST "$API_URL/connect/token" \
  -d "grant_type=client_credentials&client_id=orbit-insta-service&client_secret=<valid-secret>" 2>/dev/null)
if echo "$TOKEN_RESPONSE" | jq -e .access_token >/dev/null 2>&1; then
    echo "✓ OAuth token PASS"
else
    echo "✗ OAuth token FAIL"
    ((FAILURES++))
fi

# 4. Rate limiting test (should get 429 after 10 requests)
for i in $(seq 1 15); do
  HTTP_CODE=$(curl -s -o /dev/null -w "%{http_code}" -X POST "$API_URL/connect/token" \
    -d "grant_type=client_credentials&client_id=orbit-insta-service&client_secret=wrong")
  if [ "$HTTP_CODE" = "429" ]; then
    echo "✓ Rate limiting PASS (429 at request $i)"
    break
  fi
done

# 5. Database connectivity (if Docker available)
if docker ps | grep -q orbittrust-postgres; then
  if docker exec orbittrust-postgres-1 pg_isready -U munimg -d orbit_trust >/dev/null 2>&1; then
    echo "✓ Database PASS"
  else
    echo "✗ Database FAIL"
    ((FAILURES++))
  fi
fi

# Summary
if [ $FAILURES -eq 0 ]; then
    echo "✓ All health checks passed"
    exit 0
else
    echo "✗ $FAILURES health check(s) failed"
    exit 1
fi
```