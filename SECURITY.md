# Security Policy

## Supported Versions

| Version | Supported |
|---------|-----------|
| 1.x.x   | ✅ Yes    |
| < 1.0   | ❌ No     |

## Reporting a Vulnerability

We take security vulnerabilities seriously. If you discover a security vulnerability in ORBIT TRUST, please report it responsibly.

### Reporting Process

1. **Do not open a public issue** for security vulnerabilities
2. **Email** the details to: security@orbit-trust.example.com
3. **Include** the following information:
   - Description of the vulnerability
   - Steps to reproduce
   - Potential impact
   - Suggested fix (if any)
   - Your contact information

### What to Expect

1. **Acknowledgment** within 48 hours
2. **Initial assessment** within 5 business days
3. **Regular updates** on progress
4. **Coordinated disclosure** timeline agreed upon

### Responsible Disclosure Timeline

| Severity | Target Fix Time | Disclosure Delay |
|----------|-----------------|------------------|
| Critical | 7 days          | 30 days          |
| High     | 14 days         | 30 days          |
| Medium   | 30 days         | 60 days          |
| Low      | 60 days         | 90 days          |

## Security Features

### Authentication & Authorization
- OAuth 2.0 Client Credentials with OpenIddict 7.10.1
- RS256 JWT tokens with 2-hour expiry
- Scope-based authorization (4 policies)
- Service client credentials with PBKDF2-SHA256 hashing

### Rate Limiting
- Token endpoint: 10 req/min
- Consents API: 100 req/min
- Privacy API: 50 req/min
- 429 responses with Retry-After header

### CORS Security
- Explicit allowlist (no wildcard with credentials)
- Configurable via `Cors:AllowedOrigins`
- Methods: GET, POST, PUT, DELETE, OPTIONS
- Headers: Authorization, Content-Type, X-Correlation-Id

### Audit Logging
- Structured JSON for SIEM integration
- Correlation IDs propagated through all requests
- SHA-256 IP pseudonymization (raw IP never logged)
- No sensitive data in logs (no tokens, secrets, PII)

### Database Security
- Migration role vs Runtime role separation
- Migration role: CREATE, ALTER, DROP
- Runtime role: SELECT, INSERT, UPDATE, DELETE only
- Parameterized queries only (EF Core)

### Data Protection
- SHA-256 IP hashing in audit logs
- Service client secrets hashed with PBKDF2-SHA256
- Encrypted evidence exports (AES-256-GCM)
- SHA-256 manifest for evidence integrity
- Time-limited evidence storage (30-day default)

### Multi-Organization Isolation
- Organization-scoped global query filters
- Composite indexes with OrganizationId
- Ownership validation on all write operations
- No cross-organization data access

### Cryptography
- RS256 for JWT signing (OpenIddict)
- PBKDF2-SHA256 for secret hashing (OpenIddict)
- AES-256-GCM for evidence encryption
- SHA-256 for evidence manifests
- X509 certificates for production TLS

## Vulnerability Management

### Dependency Scanning
- Automated NuGet vulnerability scanning in CI
- `dotnet list package --include-transitive --vulnerable` in CI
- Dependabot alerts enabled
- Monthly dependency review

### Secret Management
- No secrets in source code
- Environment variables for configuration
- Docker secrets for production certificates
- Key rotation documented (90-day cycle)

### Penetration Testing
- Annual third-party penetration test
- Internal security reviews per release
- OWASP Top 10 coverage in test suite

## Compliance

### DPDP Act 2023 Compliance
- Section 12: Security safeguards implemented
- Section 12(2): Breach notification within 72 hours
- Rule 7: Breach notification procedure implemented
- Rule 8: Retention and erasure with legal hold

### GDPR Readiness (Future)
- Data subject rights workflows (access, rectification, erasure, portability)
- DPIA workflow (Rule 10)
- DPO appointment tracking (Rule 11)
- Cross-border transfer tracking (Rule 12)

## Secure Development Practices

### Code Review Requirements
- All PRs require review
- Security-focused review for auth/authz changes
- No merge without CI passing
- Security-focused review for crypto changes

### Secure Coding Standards
- Parameterized queries only (EF Core)
- Input validation on all endpoints
- Output encoding for HTML/JS contexts
- No sensitive data in logs
- No hardcoded secrets

### Dependency Management
- Pin dependency versions
- Automated vulnerability scanning
- Monthly dependency updates
- License compatibility verification

## Incident Response

### Phases
1. **Detection** - Monitoring, alerts, reports
2. **Analysis** - Triage, impact assessment
3. **Containment** - Isolate, prevent spread
4. **Eradication** - Remove threat
4. **Recovery** - Restore services, verify
5. **Lessons Learned** - Post-incident review

### Communication
- Internal: Security team, leadership
- External: Affected users, regulators (if required)
- Public: Coordinated disclosure if public impact

## Contact

Security Team: security@orbit-trust.example.com
PGP Key: Available on request

## Bug Bounty

We do not currently operate a formal bug bounty program. However, we recognize and acknowledge responsible security researchers in our [Hall of Fame](https://github.com/tejasultronai-alt/orbit-trust/blob/main/SECURITY_HALL_OF_FAME.md) (when established).

## Compliance Certifications

ORBIT TRUST is **not certified** under any compliance framework (SOC 2, ISO 27001, etc.). The software implements security controls aligned with common frameworks but certification is the responsibility of the deploying organization.

---

**Last Updated**: December 2026
**Version**: 1.0
