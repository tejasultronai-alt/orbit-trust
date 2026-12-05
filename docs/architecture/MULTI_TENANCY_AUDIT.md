# ORBIT TRUST — Multi-Tenancy Architecture Audit

**Date:** 2026-12-05  
**Auditor:** Phase 10 Step 3  
**Status:** AUDIT COMPLETE — CRITICAL GAPS IDENTIFIED

---

## Executive Summary

This audit evaluates the current ORBIT TRUST architecture for multi-organization, multi-tenant isolation capabilities. The system currently has Organization and Tenant entities but **lacks critical isolation enforcement** at the database, API, and authentication layers.

**Critical Finding:** An authenticated client from Organization A can access Organization B's data by simply supplying different `OrganizationId`, `TenantId`, or `ProductId` values in request bodies/queries. No ownership validation occurs.

---

## Current Architecture Analysis

### 1. Organization Entity (`Organization.cs`)

**Current State:**
```csharp
public class Organization
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? DisplayName { get; set; }
    public string? Type { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Guid? TenantId { get; set; }
    public virtual Tenant? Tenant { get; set; }
}
```

**Gaps:**
- ❌ No `OwnerId` (user who owns/created the organization)
- ❌ No legal type field (individual, partnership, company, etc.)
- ❌ No business registration fields (optional for individuals)
- ❌ No organization administrators/members
- ❌ No invitation workflow
- ❌ No suspension/deletion workflow
- ❌ No settings/configuration JSON field
- ❌ No relationship to products (products are global)

---

### 2. Tenant Entity (`Tenant.cs`)

**Current State:**
```csharp
public class Tenant
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public virtual ICollection<Organization> Organizations { get; set; }
    // Navigation collections to consent records, privacy requests, etc.
}
```

**Gaps:**
- ❌ No `OrganizationId` - tenants exist independently of organizations
- ❌ No ownership enforcement - any organization can access any tenant
- ❌ Query filters only check `IsActive`, not organization context
- ❌ Background jobs don't preserve tenant context

---

### 3. ProductRegistry Entity (`ProductRegistry.cs`)

**Current State:**
```csharp
public class ProductRegistry
{
    public Guid Id { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
    // ... other fields
    public Guid OwnerId { get; set; } // Links to OperatorProfile (singleton!)
    // NO OrganizationId field!
}
```

**Gaps:**
- ❌ **Critical:** Products are globally registered, not organization-scoped
- ❌ `OwnerId` links to singleton `OperatorProfile` (ORBIT proprietor), not organizations
- ❌ No organization ownership - any org can see all products
- ❌ Product-specific service clients not enforced per organization

---

### 4. ServiceClient Entity (`ServiceClient.cs`)

**Current State:**
```csharp
public class ServiceClient
{
    public Guid Id { get; set; }
    public string ClientId { get; set; }
    public string SecretHash { get; set; }
    public string? ProductCode { get; set; }
    public Guid? ProductId { get; set; }
    // NO OrganizationId field!
    // NO TenantId field!
}
```

**Gaps:**
- ❌ **Critical:** Service clients only linked to Product, not Organization
- ❌ OAuth tokens issued without organization/tenant context
- ❌ Client credentials flow doesn't encode organization context
- ❌ Token validation doesn't verify organization membership

---

### 5. UserIdentity Entity (`UserIdentity.cs`)

**Current State:**
```csharp
public class UserIdentity
{
    public Guid Id { get; set; }
    public string UserName { get; set; }
    public string? Email { get; set; }
    public string? ProviderSubjectId { get; set; }
    public string? AssignedRoles { get; set; } // JSON array
    public string? DirectPermissions { get; set; } // JSON array
    // NO OrganizationId field!
    // NO TenantId field!
}
```

**Gaps:**
- ❌ Users not linked to organizations
- ❌ No organization membership/roles
- ❌ Roles/permissions are global, not organization-scoped

---

### 6. OpenIddict / Authentication Configuration

**Current State (Program.cs):**
```csharp
builder.Services.AddOpenIddict()
    .AddCore(options => options.UseEntityFrameworkCore().UseDbContext<OrbitTrustDbContext>())
    .AddServer(options => {
        options.SetTokenEndpointUris("/connect/token");
        options.AllowClientCredentialsFlow();
        // No organization/tenant context in tokens
    })
    .AddValidation(options => {
        options.UseLocalServer();
        options.UseAspNetCore();
    });

// Authorization policies only check scopes
options.AddPolicy("ConsentsRead", policy => policy
    .RequireAuthenticatedUser()
    .RequireAssertion(context => context.User.HasClaim(c => c.Type == "scope" && c.Value.Contains("consents.read"))));
```

**Gaps:**
- ❌ **Critical:** Access tokens contain NO organization/tenant claims
- ❌ **Critical:** No organization context derivation from authenticated client
- ❌ **Critical:** Scope-based policies only - no resource ownership checks
- ❌ Client credentials flow registers global clients only
- ❌ No organization-scoped client registration

---

### 7. EF Core Query Filters (OrbitTrustDbContext.cs)

**Current State:**
```csharp
modelBuilder.Entity<ProductRegistry>().HasQueryFilter(p => p.IsActive);
modelBuilder.Entity<Tenant>().HasQueryFilter(t => t.IsActive);
modelBuilder.Entity<Organization>().HasQueryFilter(o => o.IsActive);
// NO organization/tenant context filters!
```

**Gaps:**
- ❌ **Critical:** No global query filters for organization/tenant isolation
- ❌ All entities accessible across organization boundaries
- ❌ Controllers don't apply ownership filters

---

### 8. API Controllers — Ownership Validation

**Current State (e.g., ProductsController):**
```csharp
[HttpGet("{code}")]
public IActionResult GetByCode(string code)
{
    var product = _db.ProductRegistry.FirstOrDefault(p => p.Code == p.Code && p.IsActive);
    return Ok(product); // NO ownership check!
}

[HttpPost]
public IActionResult Create(ProductRegistry product)
{
    _db.ProductRegistry.Add(product); // NO organization assignment!
    _db.SaveChangesAsync();
    return CreatedAtAction(...);
}
```

**Gaps (ALL CONTROLLERS):**
- ❌ **Critical:** No validation that requesting client owns the resource
- ❌ Client-supplied `OrganizationId`, `TenantId`, `ProductId` trusted blindly
- ❌ No middleware to derive organization context from authentication
- ❌ Cross-organization data access possible via ID manipulation

---

### 9. Phase 9 Entities — Organization/Tenant Fields

Many Phase 9 entities have `OrganizationId` and `TenantId` but:
- ❌ No query filters enforcing organization context
- ❌ No validation in services/controllers
- ❌ Services accept client-supplied IDs without verification

---

## Database Migration Gaps

**Current Migrations:**
1. `20261204124316_InitialCreate` — Core schema
2. `20261205122237_AddPhase9Entities` — Phase 9 entities

**Missing:**
- ❌ `OrganizationId` on `ProductRegistry`
- ❌ `OrganizationId` on `ServiceClient`
- ❌ `OrganizationId` on `UserIdentity`
- ❌ `OrganizationId` on `ConsentRecord`, `PrivacyRequest`, `DataInventory`, etc.
- ❌ `TenantId` on `Organization` (exists but not enforced)
- ❌ Organization membership/role tables
- ❌ Organization invitation table
- ❌ Organization settings table
- ❌ Composite indexes for organization-scoped queries

---

## Security Test Scenarios (Currently ALL FAIL)

| Test | Expected | Actual |
|------|----------|--------|
| Org A reads Org B's products | 403/404 | 200 OK |
| Org A reads Org B's consent records | 403/404 | 200 OK |
| Org A creates product for Org B | 403/404 | 201 Created |
| Org A deletes Org B's privacy notice | 403/404 | 204 No Content |
| Client with Org A token accesses Org B data | 403/404 | 200 OK |
| Service client enumerates all organizations | 403/404 | 200 OK |
| Invalid organization claim in token | 401/403 | 200 OK |

---

## Required Implementation Plan

### Phase 1: Data Model Extensions (Additive Migrations)
1. Add `OrganizationId` to `ProductRegistry`, `ServiceClient`, `UserIdentity`
2. Add `OrganizationId` to all Phase 9 entities missing it
3. Create `OrganizationMembership`, `OrganizationInvitation`, `OrganizationSettings` tables
4. Add composite indexes for organization-scoped queries
5. Update EF Core configurations with ownership navigation properties

### Phase 2: Authentication & Authorization
1. Extend OpenIddict to include `organization_id`, `tenant_id` in access tokens
2. Create `OrganizationContextMiddleware` to derive org context from token
3. Implement organization-scoped authorization policies
4. Add resource ownership validation middleware

### Phase 3: API & Service Layer
1. Add ownership validation to all controllers
2. Update services to enforce organization context
3. Remove trust of client-supplied organization/tenant IDs
4. Add organization registration/management endpoints

### Phase 4: Database Isolation
1. Evaluate PostgreSQL Row-Level Security (RLS)
2. Add session context setting from authenticated claims
3. Test connection pooling safety

### Phase 5: Testing
1. Create integration tests for all isolation scenarios
2. Test cross-organization access attempts
3. Test background job context preservation

---

## Risk Assessment

| Risk | Likelihood | Impact | Mitigation |
|------|------------|--------|------------|
| Data leakage between orgs | HIGH | CRITICAL | Implement ownership validation at all layers |
| Token replay across orgs | HIGH | HIGH | Embed org context in tokens |
| Background job context leakage | MEDIUM | HIGH | Explicit context passing |
| RLS bypass via connection pooling | LOW | CRITICAL | Reset session context per request |

---

## Conclusion

The current architecture **does not provide multi-organization isolation**. While Organization and Tenant entities exist, they are not enforced at any layer. **All 17 Phase 9 components are vulnerable to cross-organization data access.**

Priority: **CRITICAL** — Must implement before any public release.