# ORBIT TRUST — Phase 5: Security Hardening

## IP Address Handling

### Current Implementation
The existing implementation uses SHA-256 hashing for IP addresses:
```csharp
// Example from existing code
var ipHash = SHA256.HashData(Encoding.UTF8.GetBytes(ipAddress));
```

### Risk Evaluation
An unkeyed hash of an IP address can be vulnerable to enumeration because IP address space is limited (IPv4: 2^32, IPv6: 2^128 but often sparsely populated). An attacker could:
- Pre-compute hashes of common IP ranges
- Correlate observed hash values with known IP addresses
- Perform brute-force attacks against the relatively small IPv4 space

### Recommended Approach
Where pseudonymous correlation is genuinely required, evaluate keyed HMAC-SHA-256 with a separately stored secret and key rotation:

```csharp
// Keyed HMAC-SHA-256 for pseudonymous IP correlation
private static readonly string _hmacKey = Environment.GetEnvironmentVariable("ORBIT_IP_HMAC_KEY");

// If key is configured, use keyed hash; otherwise fall back to simple hash
public static string HashIpAddress(string ipAddress)
{
    if (!string.IsNullOrEmpty(_hmacKey))
    {
        using var hmac = new System.Security.Cryptography.HMACSHA256(Convert.FromBase64String(_hmacKey));
        var hash = hmac.ComputeData(System.Text.Encoding.UTF8.GetBytes(ipAddress));
        return Convert.ToBase64String(hash);
    }

    // Fallback to SHA-256
    using var sha256 = System.Security.Cryptography.SHA256.Create();
    var hash = sha256.ComputeData(System.Text.Encoding.UTF8.GetBytes(ipAddress));
    return Convert.ToBase64String(hash);
}
```

### Retention Policy Documentation
- Raw IP addresses: **Never retained** in logs or database
- Hashed IP addresses: Retained for pseudonymous correlation per privacy policy period
- Log redaction: All logs containing hashed IPs must have the hashing key referenced but not exposed
- Key rotation: HMAC key rotated quarterly, with previous keys retained for de-hashing historical data only under approved access controls

### Documented Policy
- IP addresses are **never stored in raw form** in the ORBIT Trust database or logs
- SHA-256 hashing is applied at the point of entry (middleware/logging pipeline)
- Hashed values are the only IP-related data stored for audit/tracking purposes
- If keyed HMAC is configured via `ORBIT_IP_HMAC_KEY` environment variable, it provides stronger pseudonymous correlation
- No IP address data (hashed or raw) is shared with third parties

## Other Security Checks

### Authorization Policies
| Policy | Status | Action |
|--------|--------|--------|
| Product isolation — prevent cross-product access | ❌ Not implemented | Implement [Authorize(Policy = "ProductX")] or similar |
| Tenant isolation — prevent cross-tenant access | ❌ Not implemented | Implement policy-based authorization |
| Consent record access control | ⚠️ Basic design present | Add policy requirements |
| Privacy request access control | ⚠️ Basic design present | Add policy requirements |

### Audit Log Integrity
- ❌ Not implemented
- Required: Append-only audit log with tamper-evident properties
- Required: Signed audit entries using ORBIT TRUST signing credentials
- Required: Audit log retention policy (minimum 12 months)

### Sensitive-Data Redaction
- ❌ Not implemented
- Required: Regex-based redaction for credit card, Aadhaar, PAN, passport numbers in logs
- Required: Environment-based redaction configuration (different for dev/prod)
- Required: Structured logging with automatic field redaction

### Database Permissions
- ❌ Not audited
- Required: Principle of least privilege for ORBIT Trust database user
- Required: No db_owner role for application database access
- Required: Granular EXECUTE, SELECT, INSERT, DELETE only on required tables
- Required: Row-level security policies enforced at database level

### Error Response Sanitization
- ❌ Not configured
- Required: Custom problem details that don't expose stack traces or internal details
- Required: Generic error messages for production, detailed only in Development environment
- Required: HTTP status code mapping (400, 401, 403, 404, 409, 429, 500)

### Rate Limiting
- ❌ Not implemented
- Required: Middleware-based rate limiting on API endpoints
- Required: Different limits for authenticated vs unauthenticated clients
- Required: Token endpoint abuse protection (max 10 tokens/min per client)
- Required: IP-based throttling complementing authenticated rate limiting

### Token Endpoint Abuse Protection
- ❌ Not configured (Phase 2 pending)
- Required: Rate limiting on `/connect/token` endpoint
- Required: Maximum token issuance per client ID
- Required: Disabled client token rejection
- Required: Client credential attempt tracking and alerting

### CORS Restrictions
- ⚠️ Configured per security architecture — verify production restrictions
- Required: restrict to specific origins, not `*` in production
- Required: `supportsCredentials` only with explicit origin
- Required: `Access-Control-Allow-Origin` header set per-origin

### HTTPS Transport Security
- ✅ Development: Not configured (HTTP acceptable)
- ⚠️ Production: Must enforce HTTPS
- Constraint: Do NOT disable TLS requirements to work around reverse proxy misconfiguration
- Required: Proper reverse proxy (Cloudflare, IIS, Kestrel) before considering TLS relaxation
- Required: HSTS header configuration for production

### Product and Tenant Isolation
- ✅ Designed in DbContext query filters
- ✅ Present in model (query filters on tenantId and productCode)
- ⚠️ Need to verify API endpoint implementations respect isolation
- Required: Authorization policies that enforce product/tenant scoping
- Required: Cross-product access tests

### Cross-Product and Cross-Tenant Access Tests
- ❌ Not implemented
- Required: Unit tests verifying that Product A's data cannot be accessed via Product B's API endpoints
- Required: Integration tests with isolated test database
- Required: Authorized user as Product X cannot access Product Y's consent records
- Required: Unauthenticated requests rejected across all products

## Key Management (Revisited from Phase 2)

### Development
- Development-only signing and encryption credentials
- Never reuse development credentials in production
- Use `OpenIddictConstants.Parameters.SigningKey` and `OpenIddictConstants.Parameters.EncryptionKey` with development keys
- HMAC key for IP hashing generated from `ORBIT_IP_HMAC_KEY` env var (optional)

### Production
- Persistent signing and encryption credentials
- Secure secret/certificate storage (Azure Key Vault, AWS Secrets Manager, etc.)
- Documented key rotation procedure
- **No private key in Git**
- **No hardcoded production credentials**
- HMAC key from `ORBIT_IP_HMAC_KEY` environment variable, not in code

## Security Hardening Summary

| Control | Status | Priority |
|---------|--------|----------|
| Keyed HMAC-SHA-256 for IP correlation | ❌ Pending (evaluate) | High |
| Raw IP never stored in logs/DB | ✅ Already implemented | Verified |
| Authorization policies | ❌ Pending | High |
| Audit log integrity | ❌ Pending | High |
| Sensitive-data redaction | ❌ Pending | High |
| Database permissions (least privilege) | ❌ Pending | High |
| Error response sanitization | ❌ Pending | High |
| Rate limiting | ❌ Pending | High |
| Token endpoint abuse protection | ❌ Pending (Phase 2) | High |
| CORS production restrictions | ⚠️ Verify | Medium |
| HTTPS enforcement (production) | ⚠️ Required | High |
| Cross-product/tenant access tests | ❌ Pending | High |
| HMAC key management via environment | ⚠️ Optional | Medium |

**Target**: Implement all high-priority controls before production deployment.

## Required Actions

1. **Implement keyed HMAC-SHA-256** for IP addresses with optional `ORBIT_IP_HMAC_KEY` environment variable
2. **Add authorization policies** for product and tenant isolation
3. **Implement audit log** with signed entries using ORBIT TRUST OpenIddict credentials
4. **Implement sensitive-data redaction** for logs (credit card, Aadhaar, PAN, passport)
5. **Configure database permissions** using least-privilege principle
6. **Add error response sanitization** with production/generic messages
7. **Implement rate limiting** on API endpoints and token endpoint
8. **Configure CORS** restrictions for production origins only
9. **Enforce HTTPS** in production with HSTS
10. **Write cross-product/tenant access tests**

## Remaining Risks

- SHA-256 alone provides pseudonymous correlation but is vulnerable to brute-force against IPv4 space
- Without keyed HMAC, an attacker with access to the database could pre-compute hashes of suspected IP ranges
- Authorization policy gaps could allow cross-product or cross-tenant data access
- Missing audit log integrity means no tamper-evidence for security incidents