# ORBIT TRUST — Security Architecture

## 1. Authentication

### 1.1 Human User Authentication

- **Protocol**: OpenID Connect (OIDC) built on OAuth 2.0 Authorization Code flow with PKCE
- **Identity Provider**: External IdP (Azure AD, Google Workspace, or self-hosted Keycloak)
- **Token validation**: Access tokens validated against the IdP's JWKS endpoint
- **Token expiration**: Access tokens short-lived (15-30 minutes); refresh tokens rotated on use
- **Session management**: Server-side session cookies; `HttpOnly`, `Secure`, `SameSite=Strict`
- **MFA**: Optional administrator MFA via the identity provider; Orbit Trust does not implement custom MFA
- **Never logged**: Passwords, tokens, or sensitive personal information in any application log

### 1.2 Service-to-Service Authentication (Machine-to-Machine)

- **Protocol**: OAuth 2.0 Client Credentials Flow
- **Credential storage**: API client credentials stored as hashed secrets in PostgreSQL
- **Rotation**: Supported via API endpoint; old credentials valid for grace period (48 hours)
- **Revocation**: Immediate invalidation on revocation; revoked_at timestamp recorded
- **Scope granting**: Each service identity granted exactly the scopes it needs (least-privilege)
- **Identity header**: `Authorization: Bearer <jwt>` where JWT contains `sub` (service identity), `aud` (Orbit Trust API), `scopes`, `product_code`, `tenant_id`

### 1.3 Token Handling

- Access tokens: Bearer tokens in `Authorization` header
- Refresh tokens: Opaque or encrypted; stored securely, used for token rotation
- Token introspection: `GET /api/v1/introspect` for server-side token validation
- Revocation endpoints: `POST /api/v1/oauth/revoke` for both access and refresh tokens
- Caching: Token validation results cached for 1 minute to reduce IdP load

## 2. Authorization

### 2.1 Role-Based Access Control (RBAC)

- **Roles**: Super Admin, Product Admin, Tenant Admin, Operator, Viewer
- **Permission matrix** (granted per role):

| Resource | Super Admin | Product Admin | Tenant Admin | Operator | Viewer |
|---|---|---|---|---|---|
| `ConsentRecord.*` | All CRUD | Product+tenant CRUD | Tenant own CRUD | Read own | None |
| `PrivacyRequest.*` | All CRUD | Product+tenant CRUD | Tenant own CRUD | Read own | None |
| `DataInventory.*` | All CRUD | Product CRUD | Tenant view | Read own | None |
| `DataProcessor.*` | All CRUD | Product CRUD | Tenant view | Read own | None |
| `RetentionPolicy.*` | All CRUD | Product CRUD | Tenant view | Read own | None |
| `AuditEvent.*` | Read all | None | None | None | None |
| `Organization.*` | All CRUD | Product CRUD | Tenant own CRUD | Read own | None |
| `ServiceClient.*` | All CRUD | Product+tenant CRUD | Product+tenant CRUD | None | None |
| `ConsentPurpose.*` | All CRUD | Product CRUD | Product CRUD | None | None |

### 2.2 Permission-Based Authorization

- **Permissions** are checked against the authenticated client's granted scopes
- Scopes format: `orbit-trust/resource_action:product_code` or `orbit-trust/resource_action:`
- Wildcard scopes: `orbit-trust:` grants access across all resources (Super Admin only)
- Deny-by-default: If a scope is not explicitly granted, access is denied

### 2.3 Product-Specific Access Scopes

Each ORBIT product is granted a scoped set of permissions through its service identity. For example:

- `munimg-sales/v1` → `consent.read`, `consent.write`, `rights-request.read`, `rights-request.write`
- `munimg-purchasing/v1` → `consent.read`, `consent.write`, `retention.read`, `retention.write`
- `munimg-identity-access/v1` → `user.read`, `user.write`, `device.revoke`, `token.revoke`

Product administrators must not access other products' records without explicitly authorized platform-level permissions.

### 2.4 Organization and Tenant Isolation

- **Tenant context** derived from the authenticated JWT's `tid` (tenant ID) claim or `X-Tenant-ID` header
- **Product context** derived from the authenticated JWT's `product_code` claim or `X-Product-Code` header
- **Cross-tenant data prevention**: Database RLS policies + application-level checks
- **Cross-product data prevention**: Application enforces that a product's service identity can only access its own product code

**Never trust a ProductId or TenantId supplied by an untrusted request body as proof of authorization.**
Derive authorized product and tenant context from verified identity and access claims.

### 2.5 Administrator and Super Admin Access

- **Super Admin**: Full access across all products and tenants. Rarely created; typically a platform-level account.
- **Product Admin**: Access limited to their product's data across all tenants. Cannot access other products without explicit cross-product permission.
- **Tenant Admin**: Access limited to their tenant's data across all products. Cannot access other tenants without explicit permission.
- All admin actions produce `AuditEvent` with `actor_id`, `resource_type`, `resource_id`, and `redacted_metadata`.

## 3. Password and Secret Management

### 3.1 API Client Credentials

- **Stored as**: Hashed secret (PBKDF2 or Argon2) in `ApiClientCredential.secret_hash` column
- **Never stored as plain text** in code, configuration, or logs
- **Rotation**: Supported via API; old credentials valid for grace period
- **Revocation**: Immediate invalidation; `revoked_at` timestamp set
- **Client assertion**: JWS (JSON Web Signature) for mutual TLS or client-cert based authentication where applicable

### 3.2 Refresh Tokens

- **Stored as**: Hashed values in `RefreshToken` table (if applicable) or in identity-access service
- **Single-use**: Each refresh token can only be used once; subsequent uses rejected
- **Rotation**: On refresh, old token invalidated, new token issued
- **Expiration**: Short-lived (30 days max); automatically expired via database job
- **Never logged**: Refresh token values in any application log

### 3.3 Consent and Personal Data

- **IP address**: Stored as SHA-256 hash, not raw IP
- **User agent**: Stored as SHA-256 hash, not raw agent string
- **No raw personal data** in application logs (structured logging with redaction)
- **Audit events**: `redacted_metadata` field contains only non-PII

## 4. CORS Configuration

- **Default**: `origins = []` (no wildcards); credentials mode = `include` only for registered origins
- **Registered origins** (configured via `OrbitTrustedCorsOrigins` environment variable, comma-separated):
  - `https://munimg-dashboard.example.com`
  - `https://app.orbitinsta.in`
- **Methods**: `GET, HEAD, POST, PUT, DELETE, OPTIONS`
- **Headers**: `Authorization, Content-Type, X-Correlation-ID, X-Product-Code, X-Tenant-ID`
- **Exposed headers**: `X-Correlation-ID, X-Product-Code`
- **Preflight max age**: 3600 seconds
- **Development**: `AllowAnyOrigin` only via explicit `ASPNETCORE_ENVIRONMENT=Development` flag and feature flag; never in default configuration

**No unrestricted CORS**: `Allow-Origin: *` is never used in production configuration.

## 5. Input Validation

- **Model validation**: DataAnnotations + FluentValidation on all API request models
- **Schema validation**: OpenAPI 3.1 schemas describe valid request/response contracts
- **Length limits**: All string fields have max length constraints at database and API level
- **Format validation**: Email, UUID, URL, enum values validated at API boundary
- **Sensitive pattern rejection**: PAN, Aadhaar, passport numbers rejected in free-text fields
- **No dangerous characters**: SQL injection, XSS, and command injection patterns filtered
- **Rate limiting**: Per-IP and per-client-scopes (see Section 7)

## 6. Exception Handling

- **Global exception middleware**: All unhandled exceptions produce a consistent error response
- **Error response format**:
  ```json
  {
    "error": "string (machine-readable error code)",
    "message": "string (human-readable description, not logged raw)",
    "correlation_id": "UUID",
    "timestamp_utc": "ISO8601"
  }
  ```
- **HTTP status codes**:
  - 400: Bad request (validation failure)
  - 401: Unauthenticated (missing/invalid token)
  - 403: Forbidden (insufficient scope/role)
  - 404: Not found
  - 409: Conflict (duplicate record, idempotency conflict)
  - 422: Unprocessable entity (validation business rule failure)
  - 429: Too many requests (rate limit exceeded)
  - 500: Internal server error (generic message, detailed logged securely)
  - 503: Service unavailable (degraded mode)
- **Never exposed**: Stack traces, database connection strings, password hashes, or raw PII in error responses

## 7. Rate Limiting

- **Per-client scope**: Rate limits based on the authenticated client's `client_id` and `scopes`
- **Endpoints**: Default 100 requests/minute per client; write endpoints 50/minute
- **Headers**: `X-RateLimit-Limit`, `X-RateLimit-Remaining`, `X-RateLimit-Reset`
- **Retry-After**: Included in 429 response
- **Implementation**: Middleware using `MemoryCache` or distributed (Redis) in production
- **Burst allowance**: 1.5x normal limit for 5 seconds, then back to normal

## 8. Logging and Data Minimisation

- **Structured logging**: JSON format with correlation ID, event type, log level
- **Redacted fields**: `password`, `token`, `ssn`, `email`, `ip_address`, `user_agent` never appear in plain text
- **Log levels**: 
  - `Information`: Request correlation, request path (no query params), response status
  - `Warning`: Rate limit approach, validation failure (redacted)
  - `Error`: Exception details (correlation ID only, no stack trace in production)
  - `Critical`: Unhandled errors (full details to secure channel, user-facing generic message)
- **Sensitive data**: Any field containing PII must be redacted before logging
- **Retention**: Log retention configured per compliance requirement (default 30 days), audit events retained per statutory requirement

## 9. Transport Security

- **HTTPS everywhere**: TLS 1.3 minimum; TLS 1.2 fallback only for legacy integrations with explicit approval
- **HSTS**: `max-age=31536000; includeSubDomains` on all API endpoints
- **Certificate management**: Managed via secret store (Azure Key Vault, AWS ACM, or HashiCorp Vault)
- **Certificate rotation**: Automated via secret store; Orbit Trust does not manage TLS certs directly

## 10. Session and Token Expiration

- **Access tokens**: 15-30 minutes TTL; refreshed via client credentials flow
- **Refresh tokens**: 30 days TTL; rotation on use; revocation on logout/revocation
- **Authentication session**: IdP-managed; Orbit Trust trusts the IdP session
- **Inactivity timeout**: 20 minutes of no activity; re-authentication required
- **Token revocation**: Immediate via `POST /api/v1/oauth/revoke`; propagated to all services

## 11. Tenant Isolation Summary

| Layer | Isolation Mechanism |
|---|---|
| **Database** | Row-Level Security policies; `tenant_id` foreign key on all mutable tables; EF Core query filters |
| **Application** | Every query scoped by `tenant_id` from authenticated JWT + `X-Tenant-ID` header; never trusted from request body |
| **API** | `X-Tenant-ID` header validated against JWT `tid` claim; mismatch → 403 Forbidden |
| **API** | `X-Product-Code` header validated against JWT `product_code` claim; mismatch → 403 Forbidden |
| **Audit** | Every event includes `product_id` and `tenant_id`; RLS restricts cross-tenant visibility |
| **SDK** | SDK configured with product_code and tenant_id at construction; all API calls scoped accordingly |
| **Adapter** | Product adapter authenticated via dedicated service identity; adapter cannot access other products' data |

## 12. Security Decision Records (SDRs)

1. **SDR-001**: OAuth 2.0 Client Credentials Flow — Chosen over custom authentication because it is an established, maintained standard with library support in OpenIddict.
2. **SDR-002**: Hashed API Client Secrets — Chosen over plaintext storage because it allows credential rotation without immediate invalidation and satisfies the "no plaintext secrets" constraint.
3. **SDR-003**: SHA-256 for IP/User-Agent — Chosen over plain storage because it provides privacy protection while retaining sufficient data for fraud detection.
4. **SDR-004**: RLS over Application-Level Checks — RLS provides defense-in-depth; application-level checks remain the primary enforcement mechanism.
5. **SDR-005**: No CORS Wildcard — Chosen to prevent accidental data leakage to unknown origins; explicit origin list is the default.