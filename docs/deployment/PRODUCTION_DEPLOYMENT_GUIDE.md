# ORBIT TRUST — Production Deployment Guide

## Prerequisites

- Docker 24+ and Docker Compose 2.20+
- PostgreSQL 16+ (managed or containerized)
- TLS certificates for HTTPS
- OpenIddict signing/encryption certificates (RSA 2048+)
- HashiCorp Vault, Azure Key Vault, or AWS Secrets Manager for secrets

## Architecture Overview

```
┌─────────────────┐     ┌──────────────────┐     ┌─────────────────┐
│   Reverse       │     │   ORBIT Trust    │     │   PostgreSQL    │
│   Proxy         │────▶│   API            │────▶│   16            │
│   (nginx/       │     │   (Docker        │     │   (Docker       │
│   Traefik/      │     │   Container)     │     │   Container)    │
│   Cloudflare)   │     │                  │     │                 │
└─────────────────┘     └──────────────────┘     └─────────────────┘
                              │
                              ▼
                        ┌──────────────────┐
                        │   Secret         │
                        │   Manager        │
                        │   (Vault/        │
                        │   Key Vault)     │
                        └──────────────────┘
```

## Step 1: Prepare Secrets

### 1.1 Generate Production Certificates

```bash
# Signing certificate (RSA 2048, 1 year)
openssl req -x509 -newkey rsa:2048 -keyout signing.key -out signing.crt -days 365 -nodes -subj "/CN=orbit-trust-signing"
openssl pkcs12 -export -out signing.pfx -inkey signing.key -in signing.crt -passout pass:<secure-password>

# Encryption certificate (RSA 2048, 1 year)
openssl req -x509 -newkey rsa:2048 -keyout encryption.key -out encryption.crt -days 365 -nodes -subj "/CN=orbit-trust-encryption"
openssl pkcs12 -export -out encryption.pfx -inkey encryption.key -in encryption.crt -passout pass:<secure-password>
```

### 1.2 Store Secrets in Secret Manager

```bash
# HashiCorp Vault
vault kv put secret/orbit-trust/certs \
  signing_pfx=@signing.pfx \
  encryption_pfx=@encryption.pfx \
  cert_password=<secure-password>

# Azure Key Vault
az keyvault secret set --vault-name orbit-trust-kv --name "signing-pfx" --file signing.pfx
az keyvault secret set --vault-name orbit-trust-kv --name "encryption-pfx" --file encryption.pfx
az keyvault secret set --vault-name orbit-trust-kv --name "cert-password" --value <secure-password>

# AWS Secrets Manager
aws secretsmanager create-secret --name orbit-trust/certs --secret-string file://certs.json
```

### 1.3 Configure ORBIT INSTA Client Secret

```bash
# Generate client secret
openssl rand -base64 32

# Store in secret manager
vault kv put secret/orbit-trust/clients/orbit-insta-service \
  client_id=orbit-insta-service \
  client_secret=<generated-secret>
```

## Step 2: Configure Environment

Create `.env.production`:

```env
# Application
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://+:8080

# Database
DefaultConnection__Host=postgres
DefaultConnection__Port=5432
DefaultConnection__Database=orbit_trust
DefaultConnection__Username=orbit_trust_app
DefaultConnection__Password=<from-secret-manager>

# OpenIddict Certificates
OPENIDDICT_SIGNING_CERT_PATH=/app/certs/signing.pfx
OPENIDDICT_ENCRYPTION_CERT_PATH=/app/certs/encryption.pfx
OPENIDDICT_CERT_PASSWORD_FILE=/run/secrets/openiddict_cert_password

# CORS
Cors__AllowedOrigins__0=https://app.example.com
Cors__AllowedOrigins__1=https://www.example.com

# Rate Limiting (optional overrides)
RateLimiting__TokenEndpoint__PermitLimit=10
RateLimiting__TokenEndpoint__WindowMinutes=1
```

## Step 3: Database Setup

### 2.1 Create Production Database User

```sql
-- Run as postgres superuser
CREATE USER orbit_trust_app WITH PASSWORD '<secure-password>';
CREATE DATABASE orbit_trust OWNER orbit_trust_app;
GRANT ALL PRIVILEGES ON DATABASE orbit_trust TO orbit_trust_app;

-- Application role (restricted permissions)
CREATE ROLE orbit_trust_runtime;
GRANT USAGE ON SCHEMA public TO orbit_trust_runtime;
GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA public TO orbit_trust_runtime;
GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA public TO orbit_trust_runtime;
ALTER DEFAULT PRIVILEGES IN SCHEMA public GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO orbit_trust_runtime;
ALTER DEFAULT PRIVILEGES IN SCHEMA public GRANT USAGE, SELECT ON SEQUENCES TO orbit_trust_runtime;
GRANT orbit_trust_runtime TO orbit_trust_app;
```

### 2.2 Run Migrations

```bash
# Using EF Core CLI
dotnet ef database update \
  --project src/backend/src/Orbit.Trust.Infrastructure \
  --startup-project src/backend/src/Orbit.Trust.Api \
  --connection "Host=prod-db;Port=5432;Database=orbit_trust;Username=orbit_trust_app;Password=<pwd>"
```

## Step 4: Deploy with Docker Compose

### 3.1 Prepare Production Compose File

```yaml
# docker-compose.prod.yml
services:
  postgres:
    image: postgres:16
    restart: unless-stopped
    environment:
      POSTGRES_USER: orbit_trust_app
      POSTGRES_PASSWORD_FILE: /run/secrets/db_password
      POSTGRES_DB: orbit_trust
    volumes:
      - postgres_data:/var/lib/postgresql/data
    networks:
      - orbittrust-network
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U orbit_trust_app -d orbit_trust"]
      interval: 10s
      timeout: 5s
      retries: 5

  api:
    image: orbittrust-api:latest
    restart: unless-stopped
    depends_on:
      postgres:
        condition: service_healthy
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ASPNETCORE_URLS=http://+:8080
      - DefaultConnection__Host=postgres
      - DefaultConnection__Port=5432
      - DefaultConnection__Database=orbit_trust
      - DefaultConnection__Username=orbit_trust_app
      - DefaultConnection__Password_FILE=/run/secrets/db_password
      - OPENIDDICT_SIGNING_CERT_PATH=/app/certs/signing.pfx
      - OPENIDDICT_ENCRYPTION_CERT_PATH=/app/certs/encryption.pfx
      - OPENIDDICT_CERT_PASSWORD_FILE=/run/secrets/openiddict_cert_password
    ports:
      - "8080:8080"
    volumes:
      - ./certs:/app/certs:ro
    secrets:
      - db_password
      - openiddict_cert_password
    healthcheck:
      test: ["CMD", "curl", "-f", "http://localhost:8080/health"]
      interval: 30s
      timeout: 10s
      retries: 3
    networks:
      - orbittrust-network
    deploy:
      resources:
        limits:
          cpus: '1.0'
          memory: 1G
        reservations:
          cpus: '0.5'
          memory: 512M

volumes:
  postgres_data:

secrets:
  db_password:
    file: ./secrets/db_password.txt
  openiddict_cert_password:
    file: ./secrets/openiddict_cert_password.txt

networks:
  orbittrust-network:
    driver: bridge
```

### 3.2 Deploy

```bash
# Build image
docker compose -f docker-compose.yml -f docker-compose.prod.yml build

# Deploy
docker compose -f docker-compose.yml -f docker-compose.prod.yml up -d

# Verify
docker compose ps
curl http://localhost:8080/health
```

## Step 5: Configure Reverse Proxy (nginx)

```nginx
# /etc/nginx/sites-available/orbit-trust
server {
    listen 443 ssl http2;
    server_name api.orbit-trust.example.com;

    ssl_certificate /etc/nginx/ssl/orbit-trust.crt;
    ssl_certificate_key /etc/nginx/ssl/orbit-trust.key;
    ssl_protocols TLSv1.2 TLSv1.3;
    ssl_ciphers HIGH:!aNULL:!MD5;

    # Security headers
    add_header X-Content-Type-Options nosniff;
    add_header X-Frame-Options DENY;
    add_header X-XSS-Protection "1; mode=block";
    add_header Strict-Transport-Security "max-age=31536000; includeSubDomains" always;

    location / {
        proxy_pass http://localhost:8080;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_set_header X-Correlation-Id $request_id;
    }

    # Rate limiting for token endpoint
    location /connect/token {
        limit_req zone=token burst=5 nodelay;
        proxy_pass http://localhost:8080;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
    }
}

# Rate limit zones (in http block)
# limit_req_zone $binary_remote_addr zone=token:10m rate=10r/m;
```

## Step 6: Verify Deployment

```bash
# Health check
curl -k https://api.orbit-trust.example.com/health

# Token endpoint
curl -k -X POST https://api.orbit-trust.example.com/connect/token \
  -d "grant_type=client_credentials" \
  -d "client_id=orbit-insta-service" \
  -d "client_secret=<secret>"

# Test protected endpoint
curl -k -H "Authorization: Bearer <access_token>" \
  https://api.orbit-trust.example.com/api/consents \
  -d "userId=user1&productCode=ORBIT&purpose=test&consentText=test"

# Check logs
docker compose logs -f api
```

## Step 7: Monitoring Setup

### Prometheus Metrics

Add to `Program.cs`:

```csharp
builder.Services.AddOpenTelemetry()
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddRuntimeInstrumentation()
        .AddPrometheusExporter());
```

### Health Checks

```bash
# Liveness
curl -k https://api.orbit-trust.example.com/health

# Readiness (includes DB check)
curl -k https://api.orbit-trust.example.com/health/ready
```

## Step 8: Backup Configuration

### Automated Backup Script

```bash
#!/bin/bash
# /opt/scripts/backup-orbit-trust.sh

DATE=$(date +%Y%m%d_%H%M%S)
BACKUP_DIR="/backups/orbit-trust"
DB_CONTAINER="orbittrust-postgres-1"

mkdir -p $BACKUP_DIR

# Database backup
docker exec $DB_CONTAINER pg_dump -U orbit_trust_app orbit_trust | gzip > $BACKUP_DIR/orbit_trust_$DATE.sql.gz

# Certificate backup (encrypted)
tar -czf - /app/certs | gpg --symmetric --cipher-algo AES256 --output $BACKUP_DIR/certs_$DATE.tar.gz.gpg

# Retain last 30 days
find $BACKUP_DIR -name "*.gz" -mtime +30 -delete
find $BACKUP_DIR -name "*.gpg" -mtime +30 -delete
```

### Cron Schedule

```cron
# Daily at 2 AM
0 2 * * * /opt/scripts/backup-orbit-trust.sh
```

## Step 9: Post-Deployment Verification

Run the verification script:

```bash
#!/bin/bash
# verify-deployment.sh

API_URL="https://api.orbit-trust.example.com"

echo "=== Health Check ==="
curl -sf "$API_URL/health" | jq .

echo "=== Token Endpoint ==="
TOKEN_RESPONSE=$(curl -sf -X POST "$API_URL/connect/token" \
  -d "grant_type=client_credentials" \
  -d "client_id=orbit-insta-service" \
  -d "client_secret=$CLIENT_SECRET")
echo "$TOKEN_RESPONSE" | jq .

ACCESS_TOKEN=$(echo "$TOKEN_RESPONSE" | jq -r .access_token)

echo "=== Consents API (Write) ==="
curl -sf -X POST "$API_URL/api/consents" \
  -H "Authorization: Bearer $ACCESS_TOKEN" \
  -d "userId=test-user&productCode=TEST&purpose=deployment-test&consentText=test" | jq .

echo "=== Consents API (Read) ==="
curl -sf "$API_URL/api/consents?userId=test-user&productCode=TEST" \
  -H "Authorization: Bearer $ACCESS_TOKEN" | jq .

echo "=== Privacy API ==="
curl -sf -X POST "$API_URL/api/privacy-requests" \
  -H "Authorization: Bearer $ACCESS_TOKEN" \
  -d "userId=test-user&requestType=access&details=deployment-test" | jq .

echo "=== Rate Limiting Test ==="
for i in {1..15}; do
  curl -sf -X POST "$API_URL/connect/token" \
    -d "grant_type=client_credentials" \
    -d "client_id=orbit-insta-service" \
    -d "client_secret=wrong" \
    -w "Status: %{http_code}\n" -o /dev/null
done

echo "=== All Checks Passed ==="
```

## Rollback Procedure

See [ROLLBACK_GUIDE.md](ROLLBACK_GUIDE.md) for detailed rollback procedures.