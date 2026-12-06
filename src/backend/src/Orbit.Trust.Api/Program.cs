using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Orbit.Trust.Infrastructure;
using Orbit.Trust.Application;
using Orbit.Trust.Application.Services;
using Orbit.Trust.Identity;
using Orbit.Trust.OpenIddict;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "ORBIT TRUST API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// Configure CORS - explicit allowlist, no wildcard with credentials
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()?
    .Where(origin => !string.IsNullOrWhiteSpace(origin))
    .ToArray() ?? Array.Empty<string>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ProductionPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
              .WithHeaders("Authorization", "Content-Type", "X-Correlation-Id")
              .AllowCredentials();
    });

    options.AddPolicy("DevelopmentPolicy", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Configure rate limiting
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // Token endpoint: stricter limit
    options.AddFixedWindowLimiter("TokenEndpoint", opt =>
    {
        opt.PermitLimit = 10;
        opt.Window = TimeSpan.FromMinutes(1);
        opt.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 5;
    });

    // General API endpoint: moderate limit
    options.AddFixedWindowLimiter("GeneralApi", opt =>
    {
        opt.PermitLimit = 100;
        opt.Window = TimeSpan.FromMinutes(1);
        opt.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 20;
    });

    // Consents API: moderate limit
    options.AddFixedWindowLimiter("ConsentsApi", opt =>
    {
        opt.PermitLimit = 100;
        opt.Window = TimeSpan.FromMinutes(1);
        opt.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 20;
    });

    // Privacy API: moderate limit
    options.AddFixedWindowLimiter("PrivacyApi", opt =>
    {
        opt.PermitLimit = 50;
        opt.Window = TimeSpan.FromMinutes(1);
        opt.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 10;
    });
});

// Configure PostgreSQL database connection.
// Supports ConnectionStrings:DefaultConnection and component-based Docker settings,
// including password-file secrets.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    var host = builder.Configuration["DefaultConnection:Host"];
    var database = builder.Configuration["DefaultConnection:Database"];
    var username = builder.Configuration["DefaultConnection:Username"];
    var password = builder.Configuration["DefaultConnection:Password"];
    var passwordFile = builder.Configuration["DefaultConnection:Password_FILE"];
    var portValue = builder.Configuration["DefaultConnection:Port"];

    if (string.IsNullOrWhiteSpace(password) && !string.IsNullOrWhiteSpace(passwordFile))
    {
        if (!File.Exists(passwordFile))
        {
            throw new FileNotFoundException(
                "Database password secret file was not found.",
                passwordFile);
        }

        password = File.ReadAllText(passwordFile).Trim();
    }

    if (!string.IsNullOrWhiteSpace(host) &&
        !string.IsNullOrWhiteSpace(database) &&
        !string.IsNullOrWhiteSpace(username) &&
        !string.IsNullOrWhiteSpace(password))
    {
        if (!int.TryParse(portValue, out var port))
        {
            port = 5432;
        }

        var connectionBuilder = new Npgsql.NpgsqlConnectionStringBuilder
        {
            Host = host,
            Port = port,
            Database = database,
            Username = username,
            Password = password
        };

        connectionString = connectionBuilder.ConnectionString;
    }
}

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string 'DefaultConnection' is not configured. " +
        "Set ConnectionStrings__DefaultConnection or the DefaultConnection__Host, " +
        "DefaultConnection__Port, DefaultConnection__Database, " +
        "DefaultConnection__Username and DefaultConnection__Password settings.");
}
builder.Services.AddDbContext<OrbitTrustDbContext>(options =>
    options.UseNpgsql(connectionString));

// Configure OpenIddict signing/encryption certificates
X509Certificate2? signingCertificate = null;
X509Certificate2? encryptionCertificate = null;

if (builder.Environment.IsDevelopment())
{
    signingCertificate = null;
    encryptionCertificate = null;
}
else
{
    var certPath = builder.Configuration["OPENIDDICT_SIGNING_CERT_PATH"] ?? "/app/certs/signing.pfx";
    var encCertPath = builder.Configuration["OPENIDDICT_ENCRYPTION_CERT_PATH"] ?? "/app/certs/encryption.pfx";
    var certPasswordFile = builder.Configuration["OPENIDDICT_CERT_PASSWORD_FILE"]
        ?? "/run/secrets/openiddict_cert_password";
    var certPassword = builder.Configuration["OPENIDDICT_CERT_PASSWORD"]
        ?? Environment.GetEnvironmentVariable("OPENIDDICT_CERT_PASSWORD");

    if (string.IsNullOrWhiteSpace(certPassword) && File.Exists(certPasswordFile))
    {
        certPassword = File.ReadAllText(certPasswordFile).Trim();
    }

    if (string.IsNullOrEmpty(certPassword))
    {
        throw new InvalidOperationException("Production certificate password must be configured via secret or environment variable.");
    }

    if (!File.Exists(certPath) || !File.Exists(encCertPath))
    {
        throw new InvalidOperationException($"Production certificates not found at {certPath} and {encCertPath}");
    }

    signingCertificate = X509CertificateLoader.LoadPkcs12FromFile(certPath, certPassword, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet | X509KeyStorageFlags.Exportable);
    encryptionCertificate = X509CertificateLoader.LoadPkcs12FromFile(encCertPath, certPassword, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet | X509KeyStorageFlags.Exportable);
}

// Orbit.Trust OAuth 2.0 / OpenID Connect configuration via OpenIddict 7.10.1
builder.Services.AddOpenIddict()

    .AddCore(options =>
    {
        options.UseEntityFrameworkCore()
            .UseDbContext<OrbitTrustDbContext>()
            .ReplaceDefaultEntities<Guid>();
    })

    .AddServer(options =>
    {
        options.SetTokenEndpointUris("/connect/token");
        options.AllowClientCredentialsFlow();
        options.SetAccessTokenLifetime(TimeSpan.FromHours(2));
        options.UseAspNetCore().EnableTokenEndpointPassthrough();

        if (builder.Environment.IsDevelopment())
        {
            options.AddDevelopmentEncryptionCertificate().AddDevelopmentSigningCertificate();
        }
        else
        {
            if (signingCertificate != null) options.AddSigningCertificate(signingCertificate);
            if (encryptionCertificate != null) options.AddEncryptionCertificate(encryptionCertificate);
        }
    })

    .AddValidation(options =>
    {
        options.UseLocalServer();
        options.UseAspNetCore();
    });

// Add DbContext with scoped lifetime
builder.Services.AddScoped<OrbitTrustDbContext>();

// Register Phase 9 Application Services
builder.Services.AddScoped<IOperatorProfileService, OperatorProfileService>();
builder.Services.AddScoped<IProcessingActivityService, ProcessingActivityService>();
builder.Services.AddScoped<IPrivacyNoticeRegistryService, PrivacyNoticeRegistryService>();
builder.Services.AddScoped<IConsentLedgerService, ConsentLedgerService>();
builder.Services.AddScoped<IDataPrincipalRequestService, DataPrincipalRequestService>();
builder.Services.AddScoped<IBusinessCustomerService, BusinessCustomerService>();
builder.Services.AddScoped<IDataProcessingAgreementService, DataProcessingAgreementService>();
builder.Services.AddScoped<ISubprocessorRegistryService, SubprocessorRegistryService>();
builder.Services.AddScoped<ISecurityIncidentService, SecurityIncidentService>();
builder.Services.AddScoped<IGovernmentRequestService, GovernmentRequestService>();
builder.Services.AddScoped<ILegalRequirementService, LegalRequirementService>();
builder.Services.AddScoped<IComplianceEvidenceService, ComplianceEvidenceService>();
builder.Services.AddScoped<IAdminAuditLogService, AdminAuditLogService>();
builder.Services.AddScoped<IRetentionPolicyService, RetentionPolicyService>();

// Configure authorization policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ConsentsRead", policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
        context.User.HasClaim(c => c.Type == "scope" && c.Value.Contains("consents.read"))));
    options.AddPolicy("ConsentsWrite", policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
        context.User.HasClaim(c => c.Type == "scope" && c.Value.Contains("consents.write"))));
    options.AddPolicy("PrivacyRead", policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
        context.User.HasClaim(c => c.Type == "scope" && c.Value.Contains("privacy.read"))));
    options.AddPolicy("PrivacyWrite", policy => policy.RequireAuthenticatedUser().RequireAssertion(context =>
        context.User.HasClaim(c => c.Type == "scope" && c.Value.Contains("privacy.write"))));
});

var app = builder.Build();

// Seed database with initial data if running in development
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<OrbitTrustDbContext>();
        OrbitTrustSeed.SeedAsync(context).GetAwaiter().GetResult();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Apply CORS policy based on environment
app.UseCors(app.Environment.IsDevelopment() ? "DevelopmentPolicy" : "ProductionPolicy");

// Apply rate limiting
app.UseRateLimiter();

// Enable authentication and authorization middleware
app.UseAuthentication();
app.UseAuthorization();

// Security headers middleware
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["Permissions-Policy"] = "geolocation=(), microphone=(), camera=()";
    await next();
});

// Audit logging middleware
app.Use(async (context, next) =>
{
    var correlationId = context.Request.Headers["X-Correlation-Id"].FirstOrDefault() ?? Guid.NewGuid().ToString("N");
    context.Response.Headers["X-Correlation-Id"] = correlationId;

    var startTime = DateTime.UtcNow;
    var originalBody = context.Response.Body;

    try
    {
        await next();
    }
    finally
    {
        var duration = DateTime.UtcNow - startTime;
        var auditEntry = new
        {
            Timestamp = startTime,
            CorrelationId = correlationId,
            Method = context.Request.Method,
            Path = context.Request.Path,
            StatusCode = context.Response.StatusCode,
            DurationMs = duration.TotalMilliseconds,
            ClientId = context.User?.FindFirst("sub")?.Value ?? "anonymous",
            Scopes = context.User?.FindFirst("scope")?.Value ?? "none",
            ClientIp = GetClientIp(context),
            UserAgent = context.Request.Headers["User-Agent"].FirstOrDefault()
        };

        // Log audit entry (in production, write to structured log sink)
        if (!app.Environment.IsDevelopment() || context.Response.StatusCode >= 400)
        {
            var auditJson = JsonSerializer.Serialize(auditEntry);
            Console.WriteLine($"[AUDIT] {auditJson}");
        }
    }
});

// Audit logging helper
static string GetClientIp(HttpContext context)
{
    // Check X-Forwarded-For header (from trusted reverse proxy)
    var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
    if (!string.IsNullOrEmpty(forwardedFor))
    {
        var ips = forwardedFor.Split(',');
        if (ips.Length > 0)
            return HashIp(ips[0].Trim());
    }

    // Check X-Real-IP header
    var realIp = context.Request.Headers["X-Real-IP"].FirstOrDefault();
    if (!string.IsNullOrEmpty(realIp))
        return HashIp(realIp);

    // Fallback to connection remote IP
    return HashIp(context.Connection.RemoteIpAddress?.ToString() ?? "unknown");
}

static string HashIp(string ip)
{
    if (string.IsNullOrEmpty(ip) || ip == "unknown" || ip == "::1" || ip == "127.0.0.1")
        return "local";

    using var sha256 = SHA256.Create();
    var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(ip));
    return Convert.ToHexString(hash)[..16]; // First 16 chars for correlation
}

// Consents API - protected with bearer token validation
app.MapPost("/api/consents", async (HttpContext context, OrbitTrustDbContext dbContext) =>
{
    var userId = context.User?.FindFirst("sub")?.Value;

    if (userId == null)
    {
        context.Response.StatusCode = 401;
        return Results.Unauthorized();
    }

    var productCode = context.Request.Query["productCode"].ToString();
    var purpose = context.Request.Query["purpose"].ToString();

    var consent = new Orbit.Trust.Domain.ConsentRecord
    {
        Id = Guid.NewGuid(),
        UserId = userId,
        ProductCode = productCode,
        Purpose = purpose,
        NoticeVersion = "1.0",
        GivenAt = DateTime.UtcNow,
        IpAddressHash = HashIp(GetClientIp(context)),
        AuditTrail = $"Created via ORBIT TRUST, scope: consents.write",
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };

    dbContext.ConsentRecord.Add(consent);
    await dbContext.SaveChangesAsync();

    return Results.Ok(new { id = consent.Id, grantedAt = consent.GivenAt });
})
.RequireAuthorization("ConsentsWrite")
.RequireRateLimiting("ConsentsApi")
.WithName("CreateConsent");

// Consent lookup
app.MapGet("/api/consents", async (HttpContext context, OrbitTrustDbContext dbContext) =>
{
    var userId = context.User?.FindFirst("sub")?.Value;

    if (userId == null)
    {
        context.Response.StatusCode = 401;
        return Results.Unauthorized();
    }

    var productCode = context.Request.Query["productCode"].ToString();

    var consents = dbContext.ConsentRecord
        .Where(c => c.UserId == userId && c.ProductCode == productCode)
        .ToList();

    return Results.Ok(consents);
})
.RequireAuthorization("ConsentsRead")
.RequireRateLimiting("ConsentsApi")
.WithName("GetConsents");

// Privacy requests
app.MapPost("/api/privacy-requests", async (HttpContext context, OrbitTrustDbContext dbContext) =>
{
    var userId = context.User?.FindFirst("sub")?.Value;

    if (userId == null)
    {
        context.Response.StatusCode = 401;
        return Results.Unauthorized();
    }

    var requestType = context.Request.Query["requestType"].ToString();
    var details = context.Request.Query["details"].ToString();

    var requestId = $"OIT-PR-{DateTime.UtcNow:yyyyMMdd}-{new Random().Next(1000000):D7}";

    var privacyRequest = new Orbit.Trust.Domain.PrivacyRequest
    {
        Id = Guid.NewGuid(),
        RequestId = requestId,
        UserId = userId,
        ProductCode = context.Request.Query["productCode"].ToString(),
        RequestType = requestType,
        RequestDetails = details,
        Status = "REQUESTED",
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };

    dbContext.PrivacyRequest.Add(privacyRequest);
    await dbContext.SaveChangesAsync();

    return Results.Ok(new { id = privacyRequest.Id, requestId = privacyRequest.RequestId, status = privacyRequest.Status });
})
.RequireAuthorization("PrivacyWrite")
.RequireRateLimiting("PrivacyApi")
.WithName("SubmitPrivacyRequest");

// Token endpoint with rate limiting
app.MapPost("/connect/token", () => Results.Ok())
    .RequireRateLimiting("TokenEndpoint")
    .WithName("TokenEndpoint");

// Health endpoint
app.MapGet("/health", () => "OK").WithName("GetHealth");

app.Run();