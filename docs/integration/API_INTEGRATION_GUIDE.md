# ORBIT TRUST — API Integration Guide

## Overview
This guide describes how to integrate with the ORBIT TRUST OAuth 2.0 authorization server.

## Base Information

| Property | Value |
|----------|-------|
| API Base URL | `https://api.orbit-trust.example.com` (production) / `http://localhost:8080` (development) |
| Token Endpoint | `/connect/token` |
| Token Grant Type | `client_credentials` |
| Token Type | RS256-signed JWT access tokens |
| Token Lifetime | 2 hours |
| Scope Prefix | `` (OpenIddict constant `OpenIddictConstants.Permissions.Prefixes.Scope`) |

## OAuth 2.0 Client Credentials Flow

### Step 1: Obtain Access Token

**HTTP Request:**
```
POST /connect/token
Content-Type: application/x-www-form-urlencoded
```

**Request Body:**
```
grant_type=client_credentials&client_id=orbit-insta-service&client_secret=<32-byte-base64-secret>
```

**Example (cURL):**
```bash
curl -X POST https://api.orbit-trust.example.com/connect/token \
  -d "grant_type=client_credentials" \
  -d "client_id=orbit-insta-service" \
  -d "client_secret=your-32-byte-base64-secret-here"
```

**Example (Python):**
```python
import requests

token_response = requests.post(
    "https://api.orbit-trust.example.com/connect/token",
    data={
        "grant_type": "client_credentials",
        "client_id": "orbit-insta-service",
        "client_secret": "your-32-byte-base64-secret-here"
    }
)

token_data = token_response.json()
access_token = token_data["access_token"]
expires_in = token_data.get("expires_in", 7200)  # default 2 hours
```

**Example (Node.js):**
```javascript
const formData = new URLSearchParams();
formData.append('grant_type', 'client_credentials');
formData.append('client_id', 'orbit-insta-service');
formData.append('client_secret', 'your-32-byte-base64-secret-here');

const response = await fetch('https://api.orbit-trust.example.com/connect/token', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/x-www-form-urlencoded',
  },
  body: formData,
});

const tokenData = await response.json();
const accessToken = tokenData.access_token;
```

### Step 2: Use Access Token for Protected Resources

**HTTP Request Pattern:**
```
GET /api/consents?userId={userId}&productCode={productCode}
Authorization: Bearer {access_token}
```

**Example (cURL):**
```bash
# First obtain token:
TOKEN=$(curl -s -X POST https://api.orbit-trust.example.com/connect/token \
  -d "grant_type=client_credentials&client_id=orbit-insta-service&client_secret=<secret>" | jq -r .access_token)

# Then use token:
curl -H "Authorization: Bearer $TOKEN" \
  "https://api.orbit-trust.example.com/api/consents?userId=user123&productCode=ORBIT"
```

**Example (Python):**
```python
# Obtain token (see Step 1)
# ...

# Use token for protected resource
headers = {"Authorization": f"Bearer {access_token}"}
response = requests.get(
    "https://api.orbit-trust.example.com/api/consents",
    params={"userId": "user123", "productCode": "ORBIT"},
    headers=headers
)

consents = response.json()
```

**Example (Node.js):**
```javascript
// Obtain token (see Step 1)
// ...

// Use token for protected resource
const token = await getAccessToken(); // from Phase 7 adapter

const response = await fetch(
  "https://api.orbit-trust.example.com/api/consents?userId=user123&productCode=ORBIT",
  {
    method: "GET",
    headers: {
      "Authorization": `Bearer ${token}`,
    },
  }
);

const consents = await response.json();
```

## Scope-Based Authorization

ORBIT TRUST uses OAuth2 scopes to control access. Four scopes are defined:

| Scope | Description | Required For |
|-------|-------------|--------------|
| `consents.read` | Read consent records | GET /api/consents |
| `consents.write` | Create/withdraw consent records | POST /api/consents, POST /api/consents/withdraw |
| `privacy.read` | Read privacy requests | GET /api/privacy-requests/status |
| `privacy.write` | Submit privacy requests | POST /api/privacy-requests |

### Scope Enforcement

Policies are enforced via OpenIddict middleware. Requests without valid tokens or without the required scope return **HTTP 401** or **HTTP 403**.

**Example Policy Enforcement:**
```csharp
// In Program.cs - ConsentsRead policy
options.AddPolicy("ConsentsRead", policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
    context.User.HasClaim(c => c.Type == "scope" && c.Value.Contains("consents.read"))));
```

**Access Scenarios:**

| Request | Required Scope | Result |
|---------|---------------|--------|
| GET /api/consents (no token) | N/A | 401 Unauthorized |
| GET /api/consents (valid token, no scope) | N/A | 401 Unauthorized |
| GET /api/consents (token with consents.read) | consents.read | 200 OK |
| GET /api/consents (token without consents.read) | consents.read | 403 Forbidden |
| POST /api/consents (no token) | N/A | 401 Unauthorized |
| POST /api/consents (token with consents.write) | consents.write | 201 Created |
| POST /api/consents (token without consents.write) | consents.write | 403 Forbidden |
| POST /connect/token (valid credentials) | N/A | 200 OK with access_token |
| POST /connect/token (invalid credentials) | N/A | 401 Unauthorized |

## Protected Endpoints

### GET /api/consents

**Description:** Retrieve consent records for a user and product.

**Query Parameters:**
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `userId` | string | Yes | The user/data principal ID |
| `productCode` | string | Yes | The product/service code |

**Successful Response (200):**
```json
[
  {
    "id": "guid-value",
    "userId": "user123",
    "productCode": "ORBIT",
    "purpose": "test-purpose",
    "noticeVersion": "1.0",
    "givenAt": "2026-12-04T10:30:00Z",
    "ipAddressHash": "abc123def4567890",
    "auditTrail": "Created via ORBIT INSTA, scope: consents.write",
    "createdAt": "2026-12-04T10:30:00Z",
    "updatedAt": "2026-12-04T10:30:00Z"
  }
]
```

**Error Responses:**
- 401: Missing or invalid token
- 403: Token lacks `consents.read` scope

---

### POST /api/consents

**Description:** Create a new consent record.

**Query/Request Body Parameters:**
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `productCode` | string | Yes | The product/service code |
| `purpose` | string | Yes | The consent purpose |
| `consentText` | string | Yes | The consent text/content |

**Successful Response (201):**
```json
{
  "id": "guid-value",
  "grantedAt": "2026-12-04T10:30:00Z"
}
```

**Error Responses:**
- 401: Missing or invalid token
- 403: Token lacks `consents.write` scope
- 429: Rate limit exceeded (100 requests/minute)

---

### POST /api/privacy-requests

**Description:** Submit a privacy rights request.

**Request Body Parameters:**
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `userId` | string | Yes | The user/data principal ID |
| `productCode` | string | Yes | The product/service code |
| `requestType` | string | Yes | Type of privacy request (e.g., "access", "rectification", "erasure") |
| `details` | string | Yes | Description/details of the request |

**Successful Response (200):**
```json
{
  "id": "guid-value",
  "requestId": "OIT-PR-20261204-1234567",
  "status": "REQUESTED"
}
```

**Error Responses:**
- 401: Missing or invalid token
- 403: Token lacks `privacy.write` scope
- 429: Rate limit exceeded (50 requests/minute)

---

### GET /api/privacy-requests/status

**Description:** Retrieve the status of a privacy request.

**Query Parameters:**
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `referenceCode` | string | Yes | The privacy request reference code (format: `OIT-PR-YYYYMMDD-XXXXXXX`) |

**Successful Response (200):**
```json
{
  "id": "guid-value",
  "requestId": "OIT-PR-20261204-1234567",
  "userId": "user123",
  "productCode": "ORBIT",
  "requestType": "access",
  "status": "APPROVED",
  "createdAt": "2026-12-04T10:30:00Z",
  "updatedAt": "2026-12-04T11:00:00Z",
  "resolutionDetails": "Access records provided to user"
}
```

**Error Responses:**
- 401: Missing or invalid token
- 403: Token lacks `privacy.read` scope
- 404: Privacy request not found

---

### POST /connect/token

**Description:** Obtain an OAuth2 access token using Client Credentials Grant.

**Request Body Parameters:**
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `grant_type` | string | Yes | Must be `client_credentials` |
| `client_id` | string | Yes | Must be `orbit-insta-service` |
| `client_secret` | string | Yes | The 32-byte Base64 secret registered in OpenIddict |

**Successful Response (200):**
```json
{
  "access_token": "eyJhbGciOiJSUzI1NiIs... (RS256 JWT)",
  "expires_in": 7200,  // seconds (2 hours)
  "token_type": "Bearer",
  "scope": "consents.read consents.write privacy.read privacy.write"
}
```

**Error Responses:**
- 400: Invalid request parameters
- 401: Invalid client credentials (wrong client_id or client_secret)
- 429: Rate limit exceeded (10 requests/minute)

---

### GET /health

**Description:** Liveness/readiness health check.

**Successful Response (200):**
```json
{
  "status": "OK"
}
```

**Error Responses:**
- 503: Service unhealthy (internal error, database disconnected)

---

### GET /health/ready

**Description:** Readiness check (includes database and OpenIddict validation).

**Successful Response (200):**
```json
{
  "status": "ready",
  "database": "connected",
  "openiddict": "validated",
  "timestamp": "2026-12-04T10:30:00Z"
}
```

**Error Responses:**
- 503: Not ready (database disconnected, OpenIddict storage inaccessible)

## Rate Limiting

ORBIT TRUST enforces per-endpoint rate limiting. Clients exceeding limits receive **HTTP 429** with a `Retry-After` header.

| Endpoint | Permit Limit | Window | Queue Limit | 429 Behavior |
|----------|-------------|--------|-------------|-------------|
| `/connect/token` | 10 | 1 minute | 5 | `Retry-After: 6` (seconds) |
| `/api/consents` | 100 | 1 minute | 20 | `Retry-After: 12` (seconds) |
| `/api/privacy-requests` | 50 | 1 minute | 10 | `Retry-After: 6` (seconds) |

**Rate Limit Headers (in 429 response):**
- `Retry-After`: Number of seconds to wait before retrying
- `X-RateLimit-Limit`: The permit limit
- `X-RateLimit-Remaining`: Remaining permits in current window
- `X-RateLimit-Reset`: Epoch seconds when the window resets

**Example 429 Response:**
```
HTTP/1.1 429 Too Many Requests
Retry-After: 6
X-RateLimit-Limit: 10
X-RateLimit-Remaining: 0
X-RateLimit-Reset: 1733187600
```

**Client Retry Guidance:**
1. Wait the number of seconds specified in `Retry-After` header
2. Reduce request frequency
3. Implement exponential backoff for retry attempts
4. Do not exceed the permit limit per window

## CORS Configuration

### Production
- **Allowed Origins:** `https://orbitinsta.in`, `https://www.orbitinsta.in`
- **Allowed Methods:** GET, POST, PUT, DELETE, OPTIONS
- **Allowed Headers:** Authorization, Content-Type, X-Correlation-Id
- **Credentials:** Allowed (for cookie-based or cross-origin scenarios)
- **Origin Validation:** Explicit allowlist only — no wildcard (`*`) with credentials

### Development
- **Allowed Origins:** `*` (all origins)
- **Allowed Methods:** GET, POST, PUT, DELETE, OPTIONS, all others
- **Allowed Headers:** All headers
- **Credentials:** Not applicable (development only)

**CORS Preflight (OPTIONS) Request:**
```
OPTIONS /api/consents
Origin: https://orbitinsta.in
Access-Control-Request-Method: POST
Access-Control-Request-Headers: Authorization, Content-Type
```

**Response (200 with CORS headers):**
```
Access-Control-Allow-Origin: https://orbitinsta.in
Access-Control-Allow-Methods: GET, POST, PUT, DELETE, OPTIONS
Access-Control-Allow-Headers: Authorization, Content-Type, X-Correlation-Id
Access-Control-Allow-Credentials: true
```

## API Error Code Summary

| Code | Meaning | Response Body Example |
|------|---------|----------------------|
| 400 | Bad Request | `{ "error": "invalid_request", "error_description": "Invalid grant type" }` |
| 401 | Unauthorized | `{ "error": "invalid_token", "error_description": "Access token missing or invalid" }` |
| 403 | Forbidden | `{ "error": "insufficient_scope", "error_description": "Token lacks required scope: consents.read" }` |
| 404 | Not Found | `{ "error": "not_found", "error_description": "Consent record not found" }` |
| 429 | Too Many Requests | `{ "error": "rate_limit_exceeded", "error_description": "Rate limit exceeded. Retry-After: 6" }` |
| 500 | Internal Server Error | `{ "error": "internal_error", "error_description": "An unexpected error occurred" }` |
| 503 | Service Unavailable | `{ "error": "service_unavailable", "error_description": "Service temporarily unavailable. Try again later." }` |

## SDK Integration (Orbit.Trust.Sdk)

The Orbit.Trust.Sdk provides typed client methods for common operations:

```csharp
// Using the SDK
var sdk = new OrbitTrustSdk(
    baseUrl: "https://api.orbit-trust.example.com",
    clientId: "orbit-insta-service",
    clientSecret: "your-32-byte-base64-secret"
);

// Create consent
var consent = await sdk.CreateConsentAsync(
    userId: "user123",
    productCode: "ORBIT",
    purpose: "test-purpose",
    consentText: "I consent to data processing."
);

// Get consents
var consents = await sdk.GetConsentsByUserAndProductAsync(
    userId: "user123",
    productCode: "ORBIT");

// Withdraw consent
var result = await sdk.WithdrawConsentAsync(
    userId: "user123",
    productCode: "ORBIT",
    consentId: "guid-value");
```

**SDK Methods:**
- `CreateConsentAsync(userId, productCode, purpose, consentText)` → `Task<ConsentResponse>`
- `GetConsentsByUserAndProductAsync(userId, productCode)` → `Task<ConsentListResponse>`
- `WithdrawConsentAsync(userId, productCode, consentId)` → `Task<WithdrawalResponse>`

**SDK Configuration:**
- Automatically obtains OAuth2 token using Client Credentials Grant
- Handles token caching and refresh (5-minute buffer before expiry)
- Applies correlation IDs to all requests
- Redacts sensitive data in request/response payloads
- Respects ORBIT_TRUST_ENABLED feature flag

**SDK Initialization:**
```csharp
var sdk = new OrbitTrustSdk(
    baseUrl: configuration["TRUST_API_BASE_URL"],
    clientId: configuration["TRUST_CLIENT_ID"],
    clientSecret: configuration["TRUST_CLIENT_SECRET"]
);
```

## SDK Consumer Testing

**Framework Ready:** The SDK method signatures are verified and ready for consumption.

**Integration Tests:** Require isolated test database with:
- ORBIT Trust database schema (23 tables, constraints, indexes)
- ORBIT INSTA service client registered (`orbit-insta-service`)
- Valid client secret in OpenIddict store
- OAuth2 token issuance functional

**Test Data Setup:**
```sql
-- Ensure service client exists
SELECT * FROM openiddict_applications WHERE client_id = 'orbit-insta-service';

-- Verify scopes are granted
SELECT * FROM openiddict_scopes WHERE name IN (
    'consents.read', 'consents.write', 'privacy.read', 'privacy.write'
);
```

## API Integration Checklist

Before going live, verify:

- [ ] OAuth2 client registered in OpenIddict (`orbit-insta-service`)
- [ ] Client secret securely stored (not in source code, not in frontend)
- [ ] Token endpoint tested with valid/invalid credentials
- [ ] Protected endpoints tested with valid access tokens
- [ ] Scope authorization tested (all 4 scopes: read/write for consents/privacy)
- [ ] Rate limiting behavior tested (429 responses, Retry-After header)
- [ ] CORS configuration tested (production origin allowed, unapproved rejected)
- [ ] Error handling tested (401, 403, 429, 503 response codes)
- [ ] ORBIT_TRUST_ENABLED feature flag tested (false = D1 mode, true = OAuth mode)
- [ ] Correlation IDs propagated through all API requests
- [ ] IP pseudonymization verified (SHA-256 hash, raw IP never logged)
- [ ] Audit logging verified (structured JSON output, no credentials in logs)
- [ ] Rate limit thresholds verified for expected traffic patterns
- [ ] Certificate validity verified (not expired, properly loaded from volume)
- [ ] ORBIT INSTA adapter compiled and builds successfully
- [ ] SDK method signatures verified against OpenApi specification

## SDK Consumer Checklist (C#)

```csharp
// Initialize SDK
var sdk = new OrbitTrustSdk(
    baseUrl: "https://api.orbit-trust.example.com",
    clientId: "orbit-insta-service",
    clientSecret: "<32-byte-base64-secret>"
);

// Test token acquisition
var tokenResult = await sdk.GetAccessTokenAsync();
Console.WriteLine($"Access token: {tokenResult.AccessToken}");
Console.WriteLine($"Expires in: {tokenResult.ExpiresIn} seconds");

// Test consent creation
var createResult = await sdk.CreateConsentAsync(
    userId: "test-user",
    productCode: "TEST",
    purpose: "integration-test",
    consentText: "Test consent for integration verification."
);
Console.WriteLine($"Consent created: {createResult.Id}");

// Test consent retrieval
var listResult = await sdk.GetConsentsByUserAndProductAsync(
    userId: "test-user",
    productCode: "TEST");
Console.WriteLine($"Consents retrieved: {listResult.Count}");

// Test consent withdrawal
var withdrawResult = await sdk.WithdrawConsentAsync(
    userId: "test-user",
    productCode: "TEST",
    consentId: createResult.Id);
Console.WriteLine($"Consent withdrawn: {withdrawResult.Success}");
```