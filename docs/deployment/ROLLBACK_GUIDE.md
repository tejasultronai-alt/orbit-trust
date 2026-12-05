# ORBIT TRUST — Rollback Guide

## Overview

This guide describes procedures for rolling back ORBIT TRUST deployments in case of issues.

## Rollback Triggers

- Critical bug in production release
- Performance degradation
- Security vulnerability in deployed version
- Database migration failure
- Certificate/key issues

## Rollback Types

| Type | Scope | Downtime | Data Loss Risk |
|------|-------|----------|----------------|
| Application Rollback | API container only | ~30 seconds | None |
| Database Rollback | Schema + data | ~5 minutes | Possible (last migration) |
| Full Stack Rollback | All services | ~2 minutes | Possible |
| Certificate Rollback | TLS/OpenIddict keys | ~30 seconds | Token invalidation |

## Application Rollback (Most Common)

### Prerequisites

- Previous Docker image tagged and available
- Database compatible with previous version
- No breaking schema changes in current version

### Procedure

```bash
# 1. Identify previous stable image tag
docker images orbittrust-api --format "{{.Tag}}"
# Example output: latest, v1.2.3, v1.2.2

# 2. Tag current image for potential re-rollback
docker tag orbittrust-api:latest orbittrust-api:failed-$(date +%Y%m%d-%H%M%S)

# 3. Tag previous stable version as latest
docker tag orbittrust-api:v1.2.2 orbittrust-api:latest

# 4. Rolling restart
docker compose up -d --force-recreate api

# 4. Verify
curl http://localhost:8080/health
curl -X POST http://localhost:8080/connect/token \
  -d "grant_type=client_credentials&client_id=orbit-insta-service&client_secret=<secret>"
```

### Kubernetes Rollback (if using K8s)

```bash
kubectl rollout undo deployment/orbit-trust-api -n orbit-trust
kubectl rollout status deployment/orbit-trust-api -n orbit-trust
```

## Database Rollback

### When to Use

- Migration caused data corruption
- Migration broke application functionality
- Performance regression from schema change

### Prerequisites

- Backup taken before migration
- Migration is reversible (no destructive operations like DROP COLUMN)

### Procedure

```bash
# 1. Stop API to prevent new writes
docker compose stop api

# 2. Identify backup file
ls -la /backups/orbit-trust/
# orbit_trust_20261204_020000.sql.gz

# 3. Restore database
gunzip -c /backups/orbit-trust/orbit_trust_20261204_020000.sql.gz | \
  docker exec -i orbittrust-postgres-1 psql -U orbit_trust_app -d orbit_trust

# 4. Verify data integrity
docker exec orbittrust-postgres-1 psql -U orbit_trust_app -d orbit_trust -c "SELECT COUNT(*) FROM consent_records;"

# 5. Restart API
docker compose start api

# 6. Verify application
curl http://localhost:8080/health
```

### EF Core Migration Rollback (Alternative)

```bash
# If using EF Core migrations and migration is reversible
dotnet ef database update PreviousMigrationName \
  --project src/backend/src/Orbit.Trust.Infrastructure \
  --startup-project src/backend/src/Orbit.Trust.Api \
  --connection "Host=localhost;Port=5433;Database=orbit_trust;Username=munimg;Password=<pwd>"
```

## Certificate Rollback

### When to Use

- New certificate causes validation failures
- Certificate expired unexpectedly
- Private key compromised

### Procedure

```bash
# 1. Restore previous certificates
cp /app/certs/signing.pfx.backup /app/certs/signing.pfx
cp /app/certs/encryption.pfx.backup /app/certs/encryption.pfx

# 2. Restart API to pick up old certificates
docker compose restart api

# 3. Verify token validation
curl -X POST http://localhost:8080/connect/token \
  -d "grant_type=client_credentials&client_id=orbit-insta-service&client_secret=<secret>"

# 4. Note: All existing tokens become invalid (max 2 hour disruption)
```

## Full Stack Rollback

### When to Use

- Multiple service failures
- Infrastructure changes caused issues
- Complete environment rollback needed

### Procedure

```bash
# 1. Stop all services
docker compose down

# 2. Restore database from backup
gunzip -c /backups/orbit-trust/orbit_trust_20261204_020000.sql.gz | \
  docker exec -i orbittrust-postgres-1 psql -U orbit_trust_app -d orbit_trust

# 3. Restore previous Docker images
docker tag orbittrust-api:v1.2.2 orbittrust-api:latest
docker tag postgres:16 postgres:latest

# 4. Restore configuration
cp docker-compose.yml.backup docker-compose.yml
cp .env.production.backup .env.production

# 5. Start stack
docker compose up -d

# 6. Verify all services
docker compose ps
curl http://localhost:8080/health
```

## ORBIT INSTA Integration Rollback

### Feature Flag Rollback (Immediate)

```bash
# Disable ORBIT TRUST integration instantly
# In ORBIT INSTA environment:
ORBIT_TRUST_ENABLED=false

# Redeploy ORBIT INSTA (or restart if using feature flag)
# This immediately restores D1-based privacy functionality
```

### Adapter Rollback

```bash
# 1. Revert adapter to previous version
cd /path/to/orbit-insta
git checkout v1.2.2 -- src/adapter/orbit-trust.adapter.ts

# 2. Rebuild and deploy ORBIT INSTA
npm run build
# Deploy to Cloudflare Workers
```

## Verification After Rollback

Run the verification checklist:

```bash
#!/bin/bash
# verify-rollback.sh

echo "=== Post-Rollback Verification ==="

# 1. Health check
curl -sf http://localhost:8080/health && echo "✓ Health OK" || echo "✗ Health FAILED"

# 2. Token endpoint
TOKEN=$(curl -sf -X POST http://localhost:8080/connect/token \
  -d "grant_type=client_credentials&client_id=orbit-insta-service&client_secret=$SECRET" | jq -r .access_token)
[ -n "$TOKEN" ] && echo "✓ Token endpoint OK" || echo "✗ Token endpoint FAILED"

# 3. Consents API
curl -sf -X POST http://localhost:8080/api/consents \
  -H "Authorization: Bearer $TOKEN" \
  -d "userId=test&productCode=TEST&purpose=test&consentText=test" && echo "✓ Consents Write OK" || echo "✗ Consents Write FAILED"

curl -sf "http://localhost:8080/api/consents?userId=test&productCode=TEST" \
  -H "Authorization: Bearer $TOKEN" && echo "✓ Consents Read OK" || echo "✗ Consents Read FAILED"

# 4. Privacy API
curl -sf -X POST http://localhost:8080/api/privacy-requests \
  -H "Authorization: Bearer $TOKEN" \
  -d "userId=test&requestType=access&details=test" && echo "✓ Privacy Write OK" || echo "✗ Privacy Write FAILED"

# 5. Database connectivity
docker exec orbittrust-postgres-1 pg_isready -U orbit_trust_app -d orbit_trust && echo "✓ DB OK" || echo "✗ DB FAILED"

# 6. ORBIT INSTA feature flag
echo "ORBIT_TRUST_ENABLED=$(grep ORBIT_TRUST_ENABLED /path/to/orbit-insta/.env)"

echo "=== Rollback Verification Complete ==="
```

## Communication Plan

### Internal Notification

| Channel | Template | Timing |
|---------|----------|--------|
| Slack #incidents | "🔴 ROLLBACK INITIATED: ORBIT TRUST v1.2.3 → v1.2.2. Reason: [reason]. ETA: 5 min." | Immediate |
| Email stakeholders | Detailed rollback summary with impact assessment | Within 15 min |
| Status page | "Partial service degradation - rollback in progress" | Within 5 min |

### Post-Rollback

| Action | Owner | Timeline |
|--------|-------|----------|
| Root cause analysis | Engineering lead | 24 hours |
| Post-mortem document | Engineering lead | 48 hours |
| Preventive measures | Team | 1 week |
| Stakeholder update | Product manager | 1 week |

## Emergency Contacts

| Role | Name | Phone | Email |
|------|------|-------|-------|
| On-call Engineer | Rotation | +1-xxx-xxx-xxxx | oncall@orbit.example.com |
| Engineering Lead | [Name] | +1-xxx-xxx-xxxx | lead@orbit.example.com |
| DevOps Lead | [Name] | +1-xxx-xxx-xxxx | devops@orbit.example.com |
| Security Lead | [Name] | +1-xxx-xxx-xxxx | security@orbit.example.com |
| Product Manager | [Name] | +1-xxx-xxx-xxxx | product@orbit.example.com |

## Rollback Checklist

- [ ] Identify rollback type needed
- [ ] Verify backup/image availability
- [ ] Notify stakeholders
- [ ] Execute rollback procedure
- [ ] Verify health checks pass
- [ ] Verify OAuth flow works
- [ ] Verify ORBIT INSTA integration (or feature flag)
- [ ] Update status page
- [ ] Document incident
- [ ] Schedule root cause analysis