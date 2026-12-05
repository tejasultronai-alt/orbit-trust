# ORBIT TRUST — API Contracts

## 1. Base URL and Versioning

- **Base URL**: `https://orbit-trust.munimg.com/api/v1`
- **API Version**: v1 (initial release; v2 planned after initial release based on feedback)
- **API Prefix**: All endpoints under `/api/v1/`
- **OpenAPI/Swagger**: Available at `/api/v1/swagger` or `/swagger`

**API clients MUST include the following headers**:
- `Authorization: Bearer <jwt>` — OAuth 2.0 access token
- `X-Correlation-ID: <uuid>` — Request tracing (UUID v4)
- `X-Product-Code: <code>` — Product identifier (e.g., "munimg-sales")
- `X-Tenant-ID: <id>` — Tenant identifier (UUID)

## 2. Health Endpoints

### GET /api/v1/healthz

- **Summary**: Check service health
- **Responses**:
  - `200 OK` — Service operational
  - `503 Service Unavailable` — Degraded (database disconnected, etc.)

### GET /api/v1/health/ready

- **Summary**: Check if service is ready to accept requests
- **Details**: PostgreSQL connectivity, migration state, disk space
- **Responses**:
  - `200 OK` — Ready
  - `503 Service Unavailable` — Not ready

## 3. Product Registry

### GET /api/v1/products

- **Summary**: List all active products
- **Responses**:
  - `200 OK` — `{ products: [...] }`
  - `401 Unauthorized` — Missing/invalid token
  - `403 Forbidden` — Insufficient scope

### GET /api/v1/products/{product_code}

- **Summary**: Get product details by code
- **Responses**:
  - `200 OK` — Product details
  - `404 Not Found` — Product not found or inactive

## 4. Tenant Management

### GET /api/v1/tenants

- **Summary**: List tenants for a product (product-scoped)
- **Responses**: As defined by authorization

### GET /api/v1/tenants/{tenant_id}

- **Summary**: Get tenant details
- **Responses**: As defined by authorization

## 5. Consent Purpose Management

### GET /api/v1/consent-purposes

- **Summary**: List all consent purposes per product/tenant
- **Responses**:
  - `200 OK` — `{ purposes: [...] }`
  - Each purpose includes: `id`, `name`, `description`, `lawful_basis`, `is_consent`, `product_code`, `tenant_id`

### POST /api/v1/consent-purposes

- **Summary**: Register a new consent purpose (admin)
- **Request Body**:
  ```json
  {
    "name": "invoice-processing",
    "description": "Invoice processing purpose",
    "lawful_basis": "consent",
    "is_consent": true,
    "product_code": "munimg-sales",
    "tenant_id": "tenant-uuid"
  }
  ```
- **Responses**: `201 Created`, `401`, `403`, `409` (duplicate)

## 6. Consent Notice Management

### GET /api/v1/notices

- **Summary**: List all active notices with version, product codes, tenant scopes
- **Responses**:
  - `200 OK` — `{ notices: [...] }`
  - Each notice includes: `notice_id`, `version`, `product_code`, `tenant_id`, `effective_from`, `is_current`, `processing_purposes`, `lawful_bases`

### GET /api/v1/notices/{notice_id}

- **Summary**: Get notice details by ID
- **Responses**:
  - `200 OK` — Notice details
  - `404 Not Found` — Notice not found

### POST /api/v1/notices

- **Summary**: Register a new notice version (admin)
- **Request Body**: As defined in the DATABASE_DESIGN.md notice entity
- **Responses**: `201 Created`, `401`, `403`, `409` (version conflict)

## 7. Consent Management

### POST /api/v1/consents

- **Summary**: Create a consent receipt
- **Request Body**:
  ```json
  {
    "product_code": "munimg-sales",
    "tenant_id": "tenant-uuid",
    "user_id": "user-uuid",
    "purpose": "invoice-processing",
    "basis": "consent",
    "notice_version": "v1.0",
    "ip_address": "string (raw, will be hashed)",
    "user_agent": "string (raw, will be hashed)",
    "expires_at": "optional datetime (UTC)"
  }
  ```
- **Responses**:
  - `201 Created` — `{ consent_id: "uuid" }`
  - `400 Bad Request` — Validation failure (invalid purpose, notice version not found, etc.)
  - `401 Unauthorized` — Missing/invalid token
  - `403 Forbidden` — Client not authorized to create consent for this product/tenant
  - `409 Conflict` — Consent already exists for this user+notice+product+tenant

### DELETE /api/v1/consents/{consent_id}

- **Summary**: Withdraw consent
- **Request Body** (optional):
  ```json
  {
    "action_on_consent_based_data": "stopped_or_retained",
    "retention_basis": "statutory_hold | legitimate_purpose | none"
  }
  ```
- **Responses**:
  - `200 OK` — `{ status: "withdrawn", action_on_consent_based_data: "stopped_or_retained", retention_basis: "statutory_hold" }`
  - `401 Unauthorized`
  - `403 Forbidden` — Client not authorized to withdraw this consent
  - `404 Not Found` — Consent not found

### GET /api/v1/consents/{user_id}

- **Summary**: Check user's consent status per product
- **Responses**:
  - `200 OK` — `{ consents: [{ consent_id, purpose, basis, notice_version, withdrawn_at, active: boolean }] }`
  - `401 Unauthorized`
  - `403 Forbidden` — User's consent data not visible to this client

## 8. Data Subject Rights Requests

### POST /api/v1/rights-requests

- **Summary**: Submit a new rights request
- **Request Body**:
  ```json
  {
    "product_code": "munimg-sales",
    "tenant_id": "tenant-uuid",
    "user_id": "user-uuid",
    "request_type": "erasure",
    "contact_method": "email",
    "stated_purpose": "optional string",
    "consent_withdrawal": false
  }
  ```
- **Responses**:
  - `201 Created` — `{ request_id: "OI-PR-XXXXXXXX", status: "REQUESTED", verification: {...}, impact_preview_url: "...", status_url: "...", cancellation_url: "..." }`
  - `400 Bad Request` — Validation failure (invalid request type, missing fields, etc.)
  - `401 Unauthorized` — Missing/invalid token
  - `403 Forbidden` — Client not authorized to submit request for this product/tenant/user

### GET /api/v1/rights-requests/{request_id}

- **Summary**: Check request status
- **Responses**:
  - `200 OK` — Full request details including status, verification, impact preview, etc.
  - `401 Unauthorized`
  - `403 Forbidden` — Request not visible to this client

### PUT /api/v1/rights-requests/{request_id}

- **Summary**: Update request status (admin only)
- **Request Body**:
  ```json
  { "status": "AUTHORIZED" }
  ```
- **Responses**: `200 OK`, `401`, `403`, `404`, `400` (invalid status transition)

### DELETE /api/v1/rights-requests/{request_id}

- **Summary**: Cancel request (before authorization)
- **Responses**: `200 OK`, `401`, `403`, `404`, `400` (cannot cancel in AUTHORIZED/COMPLETED state)

### POST /api/v1/rights-requests/{request_id}/verify-otp

- **Summary**: Verify OTP for identity verification
- **Request Body**:
  ```json
  { "otp_code": "123456" }
  ```
- **Responses**: `200 OK` (status → IDENTITY_VERIFIED), `400` (invalid OTP, max attempts exceeded), `401`, `403`

### POST /api/v1/rights-requests/{request_id}/preview

- **Summary**: Get impact preview for erasure request
- **Responses**: 
  - `200 OK` — Full impact preview (erasable vs retained categories, legal retention disclosure, ownership transfer requirements)
  - `400`, `401`, `403` as appropriate

### POST /api/v1/rights-requests/{request_id}/authorize

- **Summary**: Authorize erasure/deletion request (3 independent checks)
- **Request Body**:
  ```json
  {
    "confirmation_phrase": "DELETE MY ACCOUNT PERMANENTLY",
    "confirmation_checkbox": true,
    "fresh_verification": {
      "method": "otp",
      "otp_code": "123456"
    }
  }
  ```
- **Responses**:
  - `200 OK` — `{ status: "AUTHORIZED", authorized_at: "2026-12-04T14:30:00Z" }`
  - `400` — Invalid confirmation phrase, checkbox not checked, or OTP expired/invalid
  - `401`, `403` as appropriate

### POST /api/v1/rights-requests/{request_id}/execute

- **Summary**: Execute controlled deletion orchestration (only after AUTHORIZED)
- **Responses**:
  - `200 OK` — `{ status: "PROCESSING" | "COMPLETED" | "PARTIALLY_RETAINED" | "FAILED_REQUIRES_REVIEW" }`
  - `400` — Request not in AUTHORIZED state
  - `401`, `403` as appropriate

## 9. Grievance Case Management

### POST /api/v1/grievances

- **Summary**: Submit a new grievance
- **Request Body**:
  ```json
  {
    "product_code": "munimg-sales",
    "tenant_id": "tenant-uuid",
    "user_id": "user-uuid | null",
    "category": "data_processing",
    "description": "free text",
    "requested_resolution": "optional string"
  }
  ```
- **Responses**: `201 Created`, `400`, `401`, `403`

### GET /api/v1/grievances/{grievance_id}

- **Summary**: Check grievance status
- **Responses**: `200 OK`, `401`, `403`, `404`

### GET /api/v1/grievances

- **Summary**: List grievances (product-scoped, admin role required)
- **Responses**: `200 OK`, `401`, `403`

## 10. Retention Policy Management

### GET /api/v1/retention/policy/{category}

- **Summary**: Get retention policy for a data category
- **Responses**: `200 OK`, `404` (no policy configured)

### POST /api/v1/retention/coordinate

- **Summary**: Coordinate retention erasure across products
- **Request Body**: As defined in the architecture audit plan
- **Responses**: `200 OK`, `400`, `401`, `403`

### POST /api/v1/retention/restore-fy

- **Summary**: Request restoration of a historical Financial Year
- **Request Body**:
  ```json
  {
    "tenant_id": "tenant-uuid",
    "fy_code": "2021-22",
    "archive_reference": "customer-held-backup-uuid or path",
    "requested_by": "user-uuid",
    "purpose": "business-continuation"
  }
  ```
- **Responses**: `200 OK`, `400`, `401`, `403`

### GET /api/v1/retention/fy-status/{fy_code}

- **Summary**: Check FY restoration status
- **Responses**: `{ status, restored_at, expires_at, days_remaining }`

### POST /api/v1/retention/confirm-restoration

- **Summary**: Confirm restoration after 15-day expiry
- **Request Body**: `{ confirmation_phrase: "I understand this is temporary access" }`
- **Responses**: `200 OK`

## 11. Processor/Vendor Registry

### GET /api/v1/processors

- **Summary**: List all registered processors with DPA status
- **Responses**: `200 OK`, `401`, `403`

### POST /api/v1/processors

- **Summary**: Register a new processor
- **Responses**: `201 Created`, `400`, `401`, `403`

### GET /api/v1/processors/{processor_id}

- **Summary**: Get processor details
- **Responses**: `200 OK`, `404`, `401`, `403`

### PUT /api/v1/processors/{processor_id}

- **Summary**: Update DPA status
- **Responses**: `200 OK`, `400`, `401`, `403`, `404`

## 12. Audit Evidence

### GET /api/v1/audit/evidence/{request_id}

- **Summary**: Get audit evidence for a rights request
- **Responses**: `200 OK`, `401`, `403`, `404`

### POST /api/v1/audit/evidence

- **Summary**: Upload audit evidence (admin only)
- **Request Body**: Multipart/form-data with evidence files and metadata
- **Responses**: `201 Created`, `400`, `401`, `403`, `404`

## 13. Security and OAuth Endpoints

### POST /api/v1/oauth/token

- **Summary**: OAuth 2.0 Client Credentials Token Endpoint
- **Grant type**: `client_credentials`
- **Request Body** (form-urlencoded or JSON):
  ```json
  {
    "client_id": "munimg-sales/v1",
    "client_secret": "••••••••" (hashed comparison),
    "scope": "orbit-trust:consent.read orbit-trust:consent.write"
  }
  ```
- **Responses**:
  - `200 OK` — `{ access_token, token_type, expires_in, refresh_token, scope }`
  - `400` — Invalid client credentials or scope
  - `401` — Authentication failed

### POST /api/v1/oauth/revoke

- **Summary**: Revoke access or refresh token
- **Request Body**:
  ```json
  { "token": "••••••••••••", "token_type_hint": "access_token" | "refresh_token" }
  ```
- **Responses**: `200 OK`, `400`, `401`

### GET /api/v1/oauth/introspect

- **Summary**: Token introspection endpoint
- **Responses**: Token metadata (active, scope, client_id, user_id) without exposing the token value

## 14. Error Response Format

All error responses follow a consistent format:

```json
{
  "error": "ERR_CODE",         // Machine-readable error code
  "message": "Human readable message",  // NOT logged raw; safe for consumption
  "correlation_id": "correlation-uuid", // For tracing
  "timestamp_utc": "2026-12-04T14:30:00Z" // ISO8601 UTC
}
```

**HTTP status code mapping**:
- 400: Bad request / validation failure
- 401: Unauthenticated
- 403: Forbidden / insufficient scope
- 404: Not found
- 409: Conflict / duplicate record
- 422: Unprocessable entity / business rule failure
- 429: Too many requests / rate limit exceeded
- 500: Internal server error
- 503: Service unavailable

## 15. Pagination (for list endpoints)

Endpoints that return lists support pagination via standard parameters:

- `page`: 1-based page number (default: 1)
- `pageSize`: Number of items per page (default: 20, max: 100)
- `sortBy`: Field to sort by (optional)
- `sortDesc`: Sort descending (optional, default: false)

**Response wrapper**:
```json
{
  "items": [...],
  "totalCount": 123,
  "page": 1,
  "pageSize": 20,
  "totalPages": 7,
  "hasNext": true,
  "hasPrevious": false
}
```

## 16. Filtering (for list endpoints)

List endpoints support OData-style filtering via query parameters:

- `filter[field_name]`: Equal to value
- `filter[field_name][gt]`: Greater than
- `filter[field_name][lt]`: Less than
- `filter[field_name][gte]`: Greater than or equal
- `filter[field_name][lte]`: Less than or equal
- `filter[field_name][contains]`: Contains (case-insensitive substring)
- `filter[field_name][null]`: Is null

**Example**: `GET /api/v1/consents?filter[user_id]=uuid&filter[status]=active`

## 17. OpenAPI / Swagger Documentation

- **URL**: `GET /api/v1/swagger` or `GET /swagger`
- **Format**: OpenAPI 3.1 JSON/YAML
- **Includes**: All endpoints, request/response models, error schemas, authentication schemes
- **UI**: Available at `GET /api/v1/swagger/ui` or `GET /swagger-ui`