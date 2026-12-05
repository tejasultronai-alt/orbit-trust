# ORBIT TRUST — Monitoring Guide

## Overview
This guide describes the monitoring setup for ORBIT TRUST production deployments.

## Prometheus Metrics

### Exposed Metrics Endpoint
```
GET /metrics
```

### Key Metrics

| Metric | Type | Description | Alert Threshold |
|--------|------|-------------|-----------------|
| `up{job="orbit-trust-api"}` | Gauge | API service status (1 = up, 0 = down) | N/A |
| `up{job="postgres"}` | Gauge | PostgreSQL service status | N/A |
| `http_requests_total` | Counter | Total HTTP requests served | N/A |
| `http_requests_duration_seconds_bucket` | Histogram | Request duration distribution | N/A |
| `http_requests_duration_seconds_sum` | Histogram | Sum of request durations | N/A |
| `http_requests_duration_seconds_count` | Histogram | Request count | N/A |
| `http_requests_total{status="5.."}` | Counter | 5xx error count | >5% of total → critical |
| `http_requests_total{status="4.."}` | Counter | 4xx error count | >10% of total → warning |
| `process_cpu_seconds_total` | Counter | CPU time in seconds | N/A |
| `process_resident_memory_bytes` | Gauge | Resident memory bytes | N/A |
| `orbit_trust_oauth_token_renews_total` | Counter | Token renewal counter | N/A |
| `orbit_trust_oauth_token_renew_fails_total` | Counter | Token renewal failure counter | N/A |

### Alerting Rules

```yaml
groups:
  - name: orbit-trust
    rules:
      - alert: OrbitTrustAPIDown
        expr: up{job="orbit-trust-api"} == 0
        for: 1m
        severity: critical
        annotations:
          summary: "ORBIT TRUST API is down"
          description: "The ORBIT TRUST API service has been down for more than 1 minute."

      - alert: OrbitTrustHighErrorRate
        expr: rate(http_requests_total{status=~"5.."}[5m]) / rate(http_requests_total[5m]) > 0.05
        for: 5m
        severity: critical
        annotations:
          summary: "ORBIT TRUST API high error rate"
          description: "5xx error rate exceeds 5% over 5 minutes."

      - alert: OrbitTrustModerateErrorRate
        expr: rate(http_requests_total{status=~"4.."}[5m]) / rate(http_requests_total[5m]) > 0.10
        for: 5m
        severity: warning
        annotations:
          summary: "ORBIT TRUST API moderate error rate"
          description: "4xx error rate exceeds 10% over 5 minutes."

      - alert: OrbitTrustHighLatency
        expr: histogram_quantile(0.95, rate(http_requests_duration_seconds_bucket[5m])) > 2
        for: 5m
        severity: warning
        annotations:
          summary: "ORBIT TRUST API high latency"
          description: "95th percentile request latency exceeds 2 seconds."

      - alert: OrbitTrustDatabaseDown
        expr: pg_up{job="postgres"} == 0
        for: 1m
        severity: critical
        annotations:
          summary: "PostgreSQL is down"
          description: "The PostgreSQL service has been down for more than 1 minute."

      - alert: OrbitTrustCertificateExpiring
        expr: ssl_certificate_expiration_days{job="orbit-trust-api"} < 30
        for: 1h
        severity: warning
        annotations:
          summary: "Certificate expiring within 30 days"
          description: "Production OpenIddict certificate expires in less than 30 days. Schedule rotation."
```

## Health Endpoints

### Liveness Check
```
GET /health
```
- Returns: `OK` (simple liveness probe)
- Purpose: Container orchestration (Kubernetes, Docker Swarm) service status check
- Does not verify database connectivity

### Readiness Check
```
GET /health/ready
```
- Returns: JSON status with database connectivity check
- Purpose: Kubernetes pod readiness gate
- Verifies: PostgreSQL connection, OpenIddict storage accessibility

**Expected Readiness Response:**
```json
{
  "status": "ready",
  "database": "connected",
  "openiddict": "validated",
  "timestamp": "2026-12-04T10:30:00Z"
}
```

## Structured Logging

### Log Format
All ORBIT TRUST logs are structured JSON for SIEM integration (ELK, Splunk, Datadog).

### Log Fields

| Field | Type | Description |
|-------|------|-------------|
| `timestamp` | ISO 8601 string | Request/event timestamp |
| `correlation_id` | string | X-Correlation-Id header value |
| `level` | string | Log level (Information, Warning, Error, Critical) |
| `message` | string | Log message |
| `service` | string | Service name (orbit-trust-api, postgres) |
| `method` | string | HTTP method or operation |
| `path` | string | Request path or operation description |
| `status_code` | integer | HTTP response status code |
| `duration_ms` | float | Execution duration in milliseconds |
| `client_ip` | string | Hashed IP (SHA-256, first 16 chars) or "local" |
| `user_agent` | string | User-Agent header value |
| `scopes` | string | OAuth2 scope(s) from validated token, or "none" |
| `client_id` | string | Validated JWT `sub` claim or "anonymous" |

### Log Examples

**Successful consent creation:**
```json
{
  "timestamp": "2026-12-04T10:30:15.123Z",
  "correlation_id": "a1b2c3d4e5f6g7h8",
  "level": "Information",
  "message": "Consent created via ORBIT INSTA",
  "service": "orbit-trust-api",
  "method": "POST",
  "path": "/api/consents",
  "status_code": 200,
  "duration_ms": 45.2,
  "client_ip": "abc123def4567890",
  "user_agent": "Mozilla/5.0 ORBIT-Insta/1.0",
  "scopes": "consents.write",
  "client_id": "orbit-insta-service"
}
```

**Failed token endpoint (invalid credentials):**
```json
{
  "timestamp": "2026-12-04T10:30:20.456Z",
  "correlation_id": "z9y8x7w6v5u4t3s2",
  "level": "Warning",
  "message": "Token endpoint: invalid client credentials",
  "service": "orbit-trust-api",
  "method": "POST",
  "path": "/connect/token",
  "status_code": 401,
  "duration_ms": 12.8,
  "client_ip": "local",
  "user_agent": "curl/7.81.0",
  "scopes": "none",
  "client_id": "anonymous"
}
```

### Log Destinations
- **Development**: Console output (`Console.WriteLine`)
- **Production**: Structured log sink (Seq, ELK, Splunk, Datadog)
- **Security**: No raw credentials, tokens, or PII in logs

## Metrics Collection Setup

### Docker Swarm / Kubernetes
```yaml
# Prometheus scrape configuration
- job_name: "orbit-trust-api"
  static_configs:
    - targets: ["host.docker.internal:8080"]
  metrics_path: "/metrics"
  scheme: "http"

- job_name: "postgres-exporter"
  static_configs:
    - targets: ["postgres:9187"]
```

### Docker Compose
```yaml
# Add to docker-compose.yml
api:
  # ... existing config ...
  environment:
    - ASPNETCORE_HOSTINGSTARTUPASSEMBLY=Orbit.Trust.Api
  # Enable .NET diagnostics
  env_as_environment_variables: true
```

### .NET OpenTelemetry
Add to Program.cs:
```csharp
builder.Services.AddOpenTelemetry()
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddRuntimeInstrumentation()
        .AddPrometheusExporter());
```

Then expose the metrics endpoint:
```csharp
app.MapMetrics();
```

## Disk Monitoring

### PostgreSQL Data Directory
```
df -h /var/lib/postgresql/data
```
- Monitor disk usage growth
- WAL files can grow significantly with high write activity
- Set up disk alert at 80% usage

### Certificate Directory
```bash
du -sh /app/certs/
```
- Monitor certificate file sizes
- Typically small (2-3 KB for PFX files)

## Alert Escalation

| Severity | Response Time | Escalation Path |
|----------|--------------|-----------------|
| critical | 15 minutes | On-call → Engineering Lead → Security Lead |
| warning | 30 minutes | On-call → Engineering Lead |
| info | 2 hours | Team channel (#orbit-trust) |

## Incident Classification

### SEV-1: Complete Outage
- API completely unresponsive
- Database connection failed
- OAuth token issuance failed for all clients
- **Response**: 15 min, On-call + Lead + Security

### SEV-2: Degraded Performance
- Error rate > 5%
- Latency > 2s p95
- OAuth functional but slow
- **Response**: 30 min, On-call + Lead

### SEV-3: Minor Issue
- Error rate < 5%
- Latency < 2s p95
- Non-critical feature impaired
- **Response**: 2 hours, On-call

### SEV-4: Cosmetic/Documentation
- No user impact
- Documentation or configuration issue
- **Response**: Next business day, Team

## Post-Incident Review

Within 24 hours of SEV-1/SEV-2 resolution:
1. Root cause analysis
2. Timeline documentation
3. Impact assessment
4. Preventive measures
5. Stakeholder update
6. Documentation updates

## Maintenance Windows

| Activity | Frequency | Window | Duration | Notification |
|----------|-----------|--------|----------|--------------|
| Security patch review | Monthly | 1st Sat 02:00 | 60 min | Team notification |
| Security patch application | Monthly | 1st Sat 03:00 | 60 min | Team notification |
| Log rotation | Daily | 00:00 | 5 min | None |
| Backup verification | Weekly | Sun 05:00 | 30 min | On failure |
| Certificate renewal check | Daily | 06:00 | 5 min | Alert if <30 days |
| Dependency review | Quarterly | 1st Mon 02:00 | 30 min | Team notification |

## API Metrics Labels

All Prometheus metrics should include these labels:
- `api_version` - "v1" (current)
- `environment` - "production" or "development"
- `service` - "orbit-trust-api"

Example:
```
http_requests_total{api_version="v1",environment="production",method="POST",path="/api/consents",status="200"} 1542
```