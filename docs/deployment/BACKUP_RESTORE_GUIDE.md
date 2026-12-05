# ORBIT TRUST — Backup, Restore and Operational Readiness Guide

## Overview

This guide covers backup strategies, restore procedures, and operational readiness for ORBIT TRUST production deployments.

## Backup Strategy

### Backup Types

| Backup Type | Frequency | Retention | Scope |
|-------------|-----------|-----------|-------|
| Full Database | Daily (2 AM) | 30 days | All tables, schemas, sequences |
| Incremental WAL | Continuous | 7 days | Point-in-time recovery |
| Certificates | On change | 90 days | TLS, OpenIddict signing/encryption |
| Configuration | On change | 90 days | Docker Compose, env files, secrets |
| Audit Logs | Continuous | 1 year | Security events, API access |

### Backup Storage

| Tier | Location | Encryption | Access |
|------|----------|------------|--------|
| Primary | Cloud object storage (S3/GCS/Azure Blob) | AES-256 | Automated |
| Secondary | Cross-region replication | AES-256 | Disaster recovery |
| Tertiary | Offline/air-gapped | AES-256 | Legal/compliance |

## Database Backup

### Automated Daily Backup

```bash
#!/bin/bash
# /opt/scripts/db-backup.sh
# Runs daily at 2:00 AM via cron

set -euo pipefail

DATE=$(date +%Y%m%d_%H%M%S)
BACKUP_DIR="/backups/orbit-trust/db"
DB_CONTAINER="orbittrust-postgres-1"
DB_USER="orbit_trust_app"
DB_NAME="orbit_trust"
RETENTION_DAYS=30

mkdir -p "$BACKUP_DIR"

# Full logical backup
docker exec "$DB_CONTAINER" pg_dump \
  -U "$DB_USER" \
  -d "$DB_NAME" \
  --no-owner \
  --no-privileges \
  --if-exists \
  --clean \
  | gzip > "$BACKUP_DIR/orbit_trust_${DATE}.sql.gz"

# Verify backup
if ! gzip -t "$BACKUP_DIR/orbit_trust_${DATE}.sql.gz"; then
    echo "ERROR: Backup verification failed" >&2
    exit 1
fi

# Calculate checksum
sha256sum "$BACKUP_DIR/orbit_trust_${DATE}.sql.gz" > "$BACKUP_DIR/orbit_trust_${DATE}.sql.gz.sha256"

# Cleanup old backups
find "$BACKUP_DIR" -name "orbit_trust_*.sql.gz" -mtime +$RETENTION_DAYS -delete
find "$BACKUP_DIR" -name "*.sha256" -mtime +$RETENTION_DAYS -delete

echo "Backup completed: orbit_trust_${DATE}.sql.gz"
```

### Point-in-Time Recovery (WAL Archiving)

```bash
# Enable WAL archiving in postgresql.conf
# archive_mode = on
# archive_command = 'cp %p /var/lib/postgresql/archive/%f'
# wal_level = replica
# max_wal_senders = 3
# wal_keep_segments = 64

# Restore to point in time:
# 1. Restore base backup
# 2. Create recovery.signal file
# 3. Set restore_command = 'cp /var/lib/postgresql/archive/%f %p'
# 4. Set recovery_target_time = '2026-12-04 10:30:00'
# 5. Start PostgreSQL
```

### Backup Verification

```bash
#!/bin/bash
# /opt/scripts/verify-backup.sh
# Runs weekly to verify backup integrity

BACKUP_DIR="/backups/orbit-trust/db"
LATEST=$(ls -t "$BACKUP_DIR"/orbit_trust_*.sql.gz | head -1)

echo "Verifying: $LATEST"

# Test decompression
gunzip -t "$LATEST" && echo "✓ Compression OK" || { echo "✗ Compression FAILED"; exit 1; }

# Test SQL syntax (dry run)
gunzip -c "$LATEST" | head -100 | grep -E "^(CREATE|INSERT|COPY)" && echo "✓ SQL structure OK" || echo "⚠ Could not verify SQL structure"

# Verify checksum
if [ -f "${LATEST}.sha256" ]; then
    sha256sum -c "${LATEST}.sha256" && echo "✓ Checksum OK" || { echo "✗ Checksum MISMATCH"; exit 1; }
fi

echo "Verification complete"
```

## Certificate Backup

```bash
#!/bin/bash
# /opt/scripts/cert-backup.sh
# Runs on certificate change

CERT_DIR="/app/certs"
BACKUP_DIR="/backups/orbit-trust/certs"
GPG_RECIPIENT="security@orbit.example.com"

mkdir -p "$BACKUP_DIR"
DATE=$(date +%Y%m%d_%H%M%S)

# Backup certificates (encrypted)
tar -czf - -C "$CERT_DIR" . | \
  gpg --encrypt --recipient "$GPG_RECIPIENT" \
  --output "/backups/orbit-trust/certs/certs_${DATE}.tar.gz.gpg"

# Verify decryption
gpg --decrypt "/backups/orbit-trust/certs/certs_${DATE}.tar.gz.gpg" | tar -tzf - >/dev/null \
  && echo "Certificate backup verified" || exit 1
```

## Configuration Backup

```bash
#!/bin/bash
# /opt/scripts/config-backup.sh

CONFIG_FILES=(
    "docker-compose.yml"
    "docker-compose.prod.yml"
    ".env.production"
    "secrets/db_password.txt"
    "secrets/openiddict_cert_password.txt"
)

BACKUP_DIR="/backups/orbit-trust/config"
DATE=$(date +%Y%m%d_%H%M%S)

mkdir -p "$BACKUP_DIR"

for file in "${CONFIG_FILES[@]}"; do
    if [ -f "$file" ]; then
        cp "$file" "$BACKUP_DIR/$(basename "$file").${DATE}"
    fi
done

# Encrypt config backup
tar -czf - -C "$BACKUP_DIR" . | \
  gpg --symmetric --cipher-algo AES256 \
  --output "$BACKUP_DIR/config_${DATE}.tar.gz.gpg" \
  --passphrase-file /run/secrets/backup_encryption_key

# Cleanup plaintext
find "$BACKUP_DIR" -name "*.${DATE}" -delete
```

## Restore Procedures

### Database Restore (Full)

```bash
#!/bin/bash
# restore-db.sh <backup_file>

set -euo pipefail

BACKUP_FILE="$1"
DB_CONTAINER="orbittrust-postgres-1"
DB_USER="orbit_trust_app"
DB_NAME="orbit_trust"

if [ ! -f "$BACKUP_FILE" ]; then
    echo "Backup file not found: $BACKUP_FILE" >&2
    exit 1
fi

echo "WARNING: This will REPLACE all data in $DB_NAME"
read -p "Continue? (yes/no): " CONFIRM
[ "$CONFIRM" = "yes" ] || exit 1

# Stop API to prevent writes
docker compose stop api

# Drop and recreate database
docker exec "$DB_CONTAINER" psql -U "$DB_USER" -c "DROP DATABASE IF EXISTS $DB_NAME;"
docker exec "$DB_CONTAINER" psql -U "$DB_USER" -c "CREATE DATABASE $DB_NAME;"

# Restore
gunzip -c "$BACKUP_FILE" | docker exec -i "$DB_CONTAINER" psql -U "$DB_USER" -d "$DB_NAME"

# Verify
docker exec "$DB_CONTAINER" psql -U "$DB_USER" -d "$DB_NAME" -c "SELECT COUNT(*) FROM consent_records;"

# Restart API
docker compose start api

echo "Database restored successfully"
```

### Point-in-Time Recovery

```bash
# 1. Stop all services
docker compose down

# 2. Restore base backup (from daily backup)
gunzip -c /backups/orbit-trust/db/orbit_trust_20261204_020000.sql.gz | \
  docker exec -i orbittrust-postgres-1 psql -U orbit_trust_app -d orbit_trust

# 3. Create recovery configuration
cat > /var/lib/postgresql/data/recovery.signal <<EOF
EOF

cat > /var/lib/postgresql/data/postgresql.auto.conf <<EOF
restore_command = 'cp /var/lib/postgresql/archive/%f %p'
recovery_target_time = '2026-12-04 10:30:00'
recovery_target_action = 'promote'
EOF

# 3. Start PostgreSQL (will replay WAL to target time)
docker compose up -d postgres

# 4. Wait for promotion, then start API
docker compose up -d api
```

### Certificate Restore

```bash
#!/bin/bash
# restore-certs.sh <backup_file.gpg>

BACKUP_FILE="$1"
CERT_DIR="/app/certs"
GPG_RECIPIENT="security@orbit.example.com"

if [ ! -f "$BACKUP_FILE" ]; then
    echo "Backup file not found" >&2
    exit 1
fi

# Decrypt and extract
gpg --decrypt "$BACKUP_FILE" | tar -xzf - -C "$CERT_DIR"

# Verify
ls -la "$CERT_DIR"/*.pfx

# Restart API to pick up new certificates
docker compose restart api
```

## Operational Readiness Checklist

### Pre-Deployment

- [ ] All secrets stored in secret manager
- [ ] Certificates generated and stored
- [ ] Database user created with least privileges
- [ ] Database migrations tested on staging
- [ ] Docker images built and pushed to registry
- [ ] Reverse proxy configured (TLS, rate limiting)
- [ ] Monitoring alerts configured
- [ ] Backup scripts tested and scheduled
- [ ] Runbook documented and accessible

### Post-Deployment Verification

```bash
#!/bin/bash
# post-deploy-check.sh

API_URL="https://api.orbit-trust.example.com"

check() {
    local name="$1"
    local cmd="$2"
    echo -n "$name: "
    if eval "$cmd" >/dev/null 2>&1; then
        echo "✓ PASS"
        return 0
    else
        echo "✗ FAIL"
        return 1
    fi
}

FAILURES=0

check "Health endpoint" "curl -sf $API_URL/health >/dev/null" || ((FAILURES++))
check "Token endpoint" "curl -sf -X POST $API_URL/connect/token -d 'grant_type=client_credentials&client_id=orbit-insta-service&client_secret=$SECRET' | jq -e .access_token >/dev/null" || ((FAILURES++))
check "Consents write" "curl -sf -X POST $API_URL/api/consents -H 'Authorization: Bearer $TOKEN' -d 'userId=test&productCode=TEST&purpose=test&consentText=test' >/dev/null" || ((FAILURES++))
check "Consents read" "curl -sf '$API_URL/api/consents?userId=test&productCode=TEST' -H 'Authorization: Bearer $TOKEN' >/dev/null" || ((FAILURES++))
check "Privacy write" "curl -sf -X POST $API_URL/api/privacy-requests -H 'Authorization: Bearer $TOKEN' -d 'userId=test&requestType=access&details=test' >/dev/null" || ((FAILURES++))
check "Rate limiting" "curl -sf -X POST $API_URL/connect/token -d 'grant_type=client_credentials&client_id=orbit-insta-service&client_secret=wrong' -w '%{http_code}' | grep -q 429" || ((FAILURES++))
check "CORS headers" "curl -sf -H 'Origin: https://orbitinsta.in' -H 'Access-Control-Request-Method: POST' -X OPTIONS $API_URL/api/consents | grep -i 'access-control-allow-origin' >/dev/null" || ((FAILURES++))
check "Security headers" "curl -sfI $API_URL/health | grep -i 'x-content-type-options: nosniff' >/dev/null" || ((FAILURES++))
check "Database connectivity" "docker exec orbittrust-postgres-1 pg_isready -U orbit_trust_app -d orbit_trust >/dev/null" || ((FAILURES++))
check "Certificate validity" "openssl x509 -in /app/certs/signing.crt -checkend 2592000 -noout" || ((FAILURES++))

if [ $FAILURES -eq 0 ]; then
    echo "✓ All checks passed"
    exit 0
else
    echo "✗ $FAILURES checks failed"
    exit 1
fi
```

### Health Monitoring

```yaml
# Prometheus alerting rules (alerting.yml)
groups:
  - name: orbit-trust
    rules:
      - alert: OrbitTrustDown
        expr: up{job="orbit-trust-api"} == 0
        for: 1m
        labels:
          severity: critical
        annotations:
          summary: "ORBIT TRUST API is down"
          
      - alert: OrbitTrustHighLatency
        expr: histogram_quantile(0.95, rate(http_request_duration_seconds_bucket[5m])) > 1
        for: 5m
        labels:
          severity: warning
        annotations:
          summary: "ORBIT TRUST API high latency"
          
      - alert: OrbitTrustHighErrorRate
        expr: rate(http_requests_total{status=~"5.."}[5m]) > 0.05
        for: 2m
        labels:
          severity: critical
        annotations:
          summary: "ORBIT TRUST API high error rate"
          
      - alert: OrbitTrustDatabaseDown
        expr: pg_up{job="postgres"} == 0
        for: 1m
        labels:
          severity: critical
        annotations:
          summary: "PostgreSQL is down"
          
      - alert: OrbitTrustCertificateExpiring
        expr: ssl_certificate_expiration_days{job="orbit-trust-api"} < 30
        for: 1h
        labels:
          severity: warning
        annotations:
          summary: "Certificate expiring within 30 days"
```

## Maintenance Windows

| Activity | Frequency | Window | Duration | Notification |
|----------|-----------|--------|----------|--------------|
| Database vacuum/analyze | Weekly | Sun 03:00-04:00 | 60 min | None |
| Certificate renewal check | Daily | 06:00 | 5 min | Alert if <30 days |
| Security patch review | Monthly | 1st Sat 02:00 | 60 min | Team notification |
| Backup verification | Weekly | Sun 05:00 | 30 min | On failure |
| Log rotation | Daily | 00:00 | 5 min | None |
| Certificate rotation | 90 days | Scheduled | 30 min | Team + stakeholders |

## Disaster Recovery Plan

### RTO/RPO Targets

| Component | RTO | RPO |
|-----------|-----|-----|
| API Service | 15 min | 0 (stateless) |
| Database | 1 hour | 24 hours (daily backup) |
| Certificates | 30 min | 0 (versioned) |
| Full Stack | 2 hours | 24 hours |

### Recovery Priority

1. **Database** - Source of truth, hardest to recreate
2. **Certificates** - Required for token validation
3. **API Service** - Can be rebuilt from images
4. **Configuration** - Version controlled
5. **Monitoring** - Recreate from code

## Incident Response

### Severity Levels

| Level | Definition | Response Time | Escalation |
|-------|------------|---------------|------------|
| SEV-1 | Complete outage, data loss | 15 min | On-call + Lead + Security |
| SEV-2 | Partial outage, degraded performance | 30 min | On-call + Lead |
| SEV-3 | Minor issue, workaround exists | 2 hours | On-call |
| SEV-4 | Cosmetic, no user impact | Next business day | Team |

### Communication Templates

```markdown
# SEV-1 Template
**INCIDENT: [SEV-1] ORBIT TRUST Outage**
- **Impact**: Complete API outage
- **Start**: [timestamp]
- **Status**: Investigating
- **Lead**: [on-call engineer]
- **Updates**: Every 15 min in #incidents
```

## Appendix: Useful Commands

```bash
# View API logs
docker compose logs -f api --tail=100

# View PostgreSQL logs
docker compose logs -f postgres --tail=100

# Execute SQL
docker exec orbittrust-postgres-1 psql -U orbit_trust_app -d orbit_trust -c "SELECT * FROM consent_records LIMIT 10;"

# Check disk space
docker exec orbittrust-postgres-1 df -h /var/lib/postgresql/data

# View API metrics
curl http://localhost:8080/metrics

# Force certificate reload
docker compose restart api

# Scale API (if using swarm/k8s)
docker service scale orbittrust-api=3
```