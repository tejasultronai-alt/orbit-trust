# ORBIT TRUST — Incident Response Guide

## Overview
This guide provides procedures for responding to incidents affecting ORBIT TRUST services.

## Incident Response Team

| Role | Name | Contact | Availability |
|------|------|---------|--------------|
| On-Call Engineer | [Rotation] | +1-xxx-xxx-xxxx | 24/7 |
| Engineering Lead | [Name] | +1-xxx-xxx-xxxx | Business hours |
| Security Lead | [Name] | +1-xxx-xxx-xxxx | Business hours |
| Product Manager | [Name] | +1-xxx-xxx-xxxx | Business hours |
| DevOps Lead | [Name] | +1-xxx-xxx-xxxx | Business hours |

## Communication Channels

| Channel | Purpose | Timing |
|---------|---------|--------|
| `#orbit-trust-incidents` (Slack) | Real-time incident coordination | Immediate |
| `#orbit-trust` (Slack) | Status updates (post-resolution) | Within 15 min |
| Email | Stakeholder notification | Within 30 min |
| Status Page | Public status updates | Within 5 min |
| Incident Bridge (Zoom/Teams) | Detailed discussion | As needed |

## Incident Response Process

### Phase 1: Detection & Identification
1. Alert triggered (Prometheus, customer report, monitoring)
2. On-call engineer paged (if severity ≥ warning)
3. Verify the incident (check logs, metrics, health endpoints)
4. Classify severity (SEV-1 through SEV-4)
5. Determine scope (affected services, data, users)

### Phase 2: Containment
1. Execute containment procedures based on incident type
2. Preserve evidence (logs, snapshots, screenshots)
3. Communicate status to team and stakeholders
4. Decision: disable feature flag, rollback, or continue investigation

### Phase 3: Eradication
1. Identify root cause
2. Apply fix or workaround
3. Verify the fix resolves the incident
4. Clean up any temporary measures

### Phase 4: Recovery
1. Restore affected services
2. Verify functionality (health checks, OAuth flow, database)
3. Monitor for recurrence (15-min checks for 1 hour)
4. Gradual traffic re-enablement

### Phase 5: Post-Incident Review
1. Root cause analysis (within 24 hours)
2. Timeline documentation
3. Impact assessment
4. Preventive measures identification
5. Documentation updates
6. Stakeholder communication

## Incident Types & Procedures

### SEV-1: API Complete Outage

**Symptoms:**
- `/health` endpoint returning non-200
- All OAuth token requests failing
- API containers crashed or not running
- Database connectivity lost

**Containment:**
```bash
# Check container status
docker compose ps

# Check API logs
docker compose logs api | tail -100

# Check PostgreSQL status
docker compose exec postgres pg_isready -U munimg -d orbit_trust

# If Docker Compose is broken, consider:
# - Restart individual service
# - Restart Docker Desktop (if applicable)
# - Fallback to host-level PostgreSQL if configured
```

**Eradication:**
1. Identify cause (code defect, infrastructure, certificate expiry)
2. Apply fix (code redeploy, restart service, rotate certificate)
3. Verify OAuth token flow works

**Recovery:**
```bash
# Restart API service
docker compose restart api

# Verify health
curl http://localhost:8080/health

# Verify OAuth
curl -X POST http://localhost:8080/connect/token \
  -d "grant_type=client_credentials&client_id=orbit-insta-service&client_secret=<secret>"
```

**Post-Incident:** Review certificate expiry, connection string configuration, resource limits.

---

### SEV-2: Degraded Performance

**Symptoms:**
- Error rate > 5%
- Latency > 2s p95
- OAuth functional but slow
- API responding but slow

**Containment:**
1. Check metrics: `histogram_quantile(0.95, rate(http_request_duration_seconds_bucket[5m]))`
2. Check resource utilization (CPU, memory, disk)
3. Check for throttling (rate limiting triggered incorrectly)
4. Review recent deployments

**Eradication:**
1. If rate limiting too strict: adjust limits in Program.cs
2. If resource exhaustion: increase container resources, optimize queries
3. If database lock contention: review query patterns, add indexing
4. If certificate issues: rotate certificates (follow KEY_ROTATION.md)

**Recovery:**
1. Redeploy with fixes
2. Monitor for 30 minutes
3. Verify error rate < 2%, latency < 1s p95

---

### SEV-3: OAuth / Token Failures

**Symptoms:**
- `/connect/token` returning 401/400
- Valid client credentials rejected
- Scope authorization failures
- Token validation errors

**Containment:**
1. Check if ORBIT_TRUST_ENABLED flag affects behavior
2. Verify OpenIddict configuration is correct
3. Check certificate validity (not expired)
4. Verify client secret matches OpenIddict store
5. Review recent changes to OpenIddict configuration

**Eradication:**
1. If certificate expired: rotate certificates (KEY_ROTATION.md)
2. If client secret mismatch: regenerate via OpenIddict Application Manager
3. If scope policies changed: review authorization policies in Program.cs
4. If database issues: check PostgreSQL status, connection string

**Recovery:**
1. Test token endpoint with valid credentials
2. Test protected endpoint with valid token
3. Verify ORBIT INSTA adapter behavior (feature flag)

**Example Troubleshooting Flow:**
```bash
# 1. Check health
curl http://localhost:8080/health

# 2. Check token endpoint (with correct secret)
curl -X POST http://localhost:8080/connect/token \
  -d "grant_type=client_credentials&client_id=orbit-insta-service&client_secret=<correct-secret>"

# 3. Check with wrong secret (should fail)
curl -X POST http://localhost:8080/connect/token \
  -d "grant_type=client_credentials&client_id=orbit-insta-service&client_secret=wrong"

# 4. Check protected endpoint
TOKEN=$(curl -s -X POST http://localhost:8080/connect/token \
  -d "grant_type=client_credentials&client_id=orbit-insta-service&client_secret=<correct-secret>" | jq -r .access_token)
curl -H "Authorization: Bearer $TOKEN" http://localhost:8080/api/consents

# 5. Check ORBIT TRUST_ENABLED flag
# If false, ORBIT INSTA uses D1 behavior; set to true for ORBIT TRUST flow
```

---

### SEV-4: Configuration / Minor Issues

**Symptoms:**
- CORS misconfiguration (documented)
- Rate limiting parameters need adjustment
- Feature flag ORBIT_TRUST_ENABLED=false needs changing
- Minor logging configuration

**Containment:**
1. Identify the configuration issue
2. Apply fix (environment variable, config file change)
3. Redeploy or restart affected service

**Recovery:**
1. Verify fix
2. Document the change
3. Close incident

**Example: Change ORBIT_TRUST_ENABLED flag**
```bash
# In ORBIT INSTA environment .env file:
ORBIT_TRUST_ENABLED=true

# Or in Docker Compose environment:
# ORBIT_TRUST_ENABLED=true

# Then redeploy ORBIT INSTA
# npm run build
# # Or via Cloudflare Workers dashboard
```

---

## Escalation Matrix

| Severity | Initial Response | 30-min Check | 1-hour Check | Stakeholder Notice |
|----------|-----------------|--------------|--------------|-------------------|
| SEV-1 | On-call paged | Immediate update | Full status | All stakeholders |
| SEV-2 | On-call paged | Status update | Full status | Engineering team |
| SEV-3 | Team channel | Status update | Engineering lead | Team lead |
| SEV-4 | Team channel | N/A | N/A | As needed |

## Documentation Requirements

All incidents must be documented with:
- Incident ID (format: ORBIT-TRUST-YYYYMMDD-XXXX)
- Severity level
- Detection time and first responder
- Timeline of actions taken
- Root cause analysis
- Resolution details
- Preventive measures
- Stakeholder communication record

## Contact Template

```
**INCIDENT: [SEV-X] ORBIT TRUST [Component]**
- **Impact**: [Description of impact]
- **Start**: [YYYY-MM-DD HH:MM TZ]
- **Status**: Investigating/Resolved/Recovered
- **Lead**: [On-call engineer name]
- **Updated**: Every 15 min in #orbit-trust-incidents
- **Escalation**: [If needed] to Engineering Lead at +1-xxx-xxx-xxxx
```

## Quick Reference Card

```
|| Incident Type || Lead || Contact || Timeline ||
|| SEV-1: API Outage || On-call Engineer || +1-xxx-xxx-xxxx || 15 min ||
|| SEV-2: Degraded || On-call Engineer || +1-xxx-xxx-xxxx || 30 min ||
|| SEV-3: OAuth Failures || Security Lead || +1-xxx-xxx-xxxx || 2 hours ||
|| SEV-4: Config Issue || Team Lead || N/A || Next business day ||
```

## After-Action Checklist

- [ ] Root cause analysis completed
- [ ] Timeline documented
- [ ] Impact assessed
- [ ] Preventive measures identified
- [ ] Documentation updated
- [ ] Stakeholders notified
- [ ] Incident status closed in tracking system
- [ ] Lessons learned team meeting (if SEV-1/SEV-2)