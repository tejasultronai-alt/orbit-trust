using Microsoft.Extensions.Logging;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace SamplePrivacyApp;

/// <summary>
/// Test mode for SamplePrivacyApp - allows running individual operations
/// for debugging and verification purposes.
/// </summary>
public class TestMode
{
    private readonly HttpClient _httpClient;
    private readonly ILogger _logger;
    private readonly OrbitTrustConfig _config;
    private string? _accessToken;

    public TestMode(HttpClient httpClient, ILogger logger, OrbitTrustConfig config)
    {
        _httpClient = httpClient;
        _logger = logger;
        _config = config;
    }

    public async Task RunAsync(string[] args)
    {
        if (args.Length == 0)
        {
            PrintUsage();
            return;
        }

        var command = args[0].ToLowerInvariant();

        // Always need to connect and authenticate first
        await ConnectAsync();
        await AuthenticateAsync();

        switch (command)
        {
            case "health":
                await TestHealthAsync();
                break;
            case "token":
                await TestTokenAsync();
                break;
            case "privacy-notice":
                await TestPrivacyNoticeAsync();
                break;
            case "purposes":
                await TestConsentPurposesAsync();
                break;
            case "consent-create":
                await TestCreateConsentAsync();
                break;
            case "consent-get":
                if (args.Length < 2)
                {
                    Console.WriteLine("Usage: consent-get <consent-id>");
                    return;
                }
                await TestGetConsentAsync(Guid.Parse(args[1]));
                break;
            case "consent-withdraw":
                if (args.Length < 2)
                {
                    Console.WriteLine("Usage: consent-withdraw <consent-id>");
                    return;
                }
                await TestWithdrawConsentAsync(Guid.Parse(args[1]));
                break;
            case "dp-request":
                await TestDataPrincipalRequestAsync();
                break;
            case "dp-status":
                if (args.Length < 2)
                {
                    Console.WriteLine("Usage: dp-status <request-id>");
                    return;
                }
                await TestGetRequestStatusAsync(Guid.Parse(args[1]));
                break;
            case "audit":
                await TestAuditEventAsync();
                break;
            case "evidence":
                await TestComplianceEvidenceAsync();
                break;
            case "export":
                await TestExportReportAsync();
                break;
            case "full":
                await RunFullTestAsync();
                break;
            default:
                Console.WriteLine($"Unknown command: {command}");
                PrintUsage();
                break;
        }
    }

    private void PrintUsage()
    {
        Console.WriteLine();
        Console.WriteLine("SamplePrivacyApp Test Mode");
        Console.WriteLine("==========================");
        Console.WriteLine();
        Console.WriteLine("Usage: SamplePrivacyApp test <command> [args]");
        Console.WriteLine();
        Console.WriteLine("Commands:");
        Console.WriteLine("  health              - Test API health endpoint");
        Console.WriteLine("  token               - Test OAuth token acquisition");
        Console.WriteLine("  privacy-notice      - Test privacy notice creation");
        Console.WriteLine("  purposes            - Test consent purpose configuration");
        Console.WriteLine("  consent-create      - Test consent recording");
        Console.WriteLine("  consent-get <id>    - Test consent retrieval");
        Console.WriteLine("  consent-withdraw <id> - Test consent withdrawal");
        Console.WriteLine("  dp-request          - Test Data Principal request submission");
        Console.WriteLine("  dp-status <id>      - Test Data Principal request status");
        Console.WriteLine("  audit               - Test audit event creation");
        Console.WriteLine("  evidence            - Test compliance evidence retrieval");
        Console.WriteLine("  export              - Test evidence report export");
        Console.WriteLine("  full                - Run all tests in sequence");
        Console.WriteLine();
        Console.WriteLine("Environment variables:");
        Console.WriteLine("  ORBIT_API_URL       - API base URL (default: http://localhost:8080)");
        Console.WriteLine("  ORBIT_CLIENT_ID     - Client ID (default: sample-privacy-app)");
        Console.WriteLine("  ORBIT_CLIENT_SECRET - Client secret (default: dev-secret-change-in-production)");
        Console.WriteLine("  ORBIT_ORG_ID        - Organization ID (default: 00000000-0000-0000-0000-000000000001)");
    }

    private async Task ConnectAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/health");
            response.EnsureSuccessStatusCode();
            var health = await response.Content.ReadFromJsonAsync<JsonElement>();
            Console.WriteLine($"✓ Connected to ORBIT TRUST: {health.GetProperty("status").GetString()}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ Failed to connect: {ex.Message}");
            throw;
        }
    }

    private async Task AuthenticateAsync()
    {
        try
        {
            var tokenRequest = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("grant_type", "client_credentials"),
                new KeyValuePair<string, string>("client_id", _config.ClientId),
                new KeyValuePair<string, string>("client_secret", _config.ClientSecret),
                new KeyValuePair<string, string>("scope", "consents.read consents.write privacy.read privacy.write audit.read")
            });

            var response = await _httpClient.PostAsync("/connect/token", tokenRequest);
            response.EnsureSuccessStatusCode();

            var tokenResponse = await response.Content.ReadFromJsonAsync<JsonElement>();
            _accessToken = tokenResponse.GetProperty("access_token").GetString();
            var tokenType = tokenResponse.GetProperty("token_type").GetString();

            _httpClient.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue(tokenType ?? "Bearer", _accessToken);

            Console.WriteLine($"✓ Authenticated (token expires in {tokenResponse.GetProperty("expires_in").GetInt32()}s)");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ Authentication failed: {ex.Message}");
            throw;
        }
    }

    private async Task TestHealthAsync()
    {
        var response = await _httpClient.GetAsync("/health");
        response.EnsureSuccessStatusCode();
        var health = await response.Content.ReadFromJsonAsync<JsonElement>();
        PrintJson(health);
    }

    private async Task TestTokenAsync()
    {
        Console.WriteLine($"Token: {_accessToken?[..Math.Min(20, _accessToken.Length)]}...");
    }

    private async Task TestPrivacyNoticeAsync()
    {
        var privacyNotice = new
        {
            organizationId = _config.OrganizationId,
            productCode = _config.ProductCode,
            version = "1.0.0",
            title = "Test Privacy Notice",
            description = "Test privacy notice for verification",
            effectiveDate = DateTimeOffset.UtcNow,
            dataController = new { name = "Test Org", contactEmail = "test@example.com" },
            purposes = new[] { new { code = "test", description = "Test purpose", legalBasis = "consent" } },
            dataCategories = new[] { "test" },
            retentionPeriods = new[] { new { category = "test", periodDays = 30 } },
            thirdPartySharing = Array.Empty<object>(),
            dataSubjectRights = new[] { "access" },
            contactEmail = "test@example.com",
            language = "en"
        };

        var response = await _httpClient.PostAsJsonAsync("/api/privacy/notices", privacyNotice);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        PrintJson(result);
    }

    private async Task TestConsentPurposesAsync()
    {
        var purposes = new[]
        {
            new { code = "test-purpose", name = "Test Purpose", description = "Test", legalBasis = "consent", categories = new[] { "test" }, retentionDays = 30, required = false }
        };

        foreach (var purpose in purposes)
        {
            var response = await _httpClient.PostAsJsonAsync("/api/consents/purposes", purpose);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            PrintJson(result);
        }
    }

    private async Task TestCreateConsentAsync()
    {
        var consentRequest = new
        {
            userId = Guid.NewGuid(),
            productCode = _config.ProductCode,
            purpose = "test-purpose",
            granted = true,
            legalBasis = "consent",
            metadata = new { source = "test-mode" }
        };

        var response = await _httpClient.PostAsJsonAsync("/api/consents", consentRequest);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        PrintJson(result);
    }

    private async Task TestGetConsentAsync(Guid consentId)
    {
        var response = await _httpClient.GetAsync($"/api/consents/{consentId}");
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        PrintJson(result);
    }

    private async Task TestWithdrawConsentAsync(Guid consentId)
    {
        var withdrawalRequest = new { reason = "Test withdrawal", withdrawnBy = "user" };
        var response = await _httpClient.PostAsJsonAsync($"/api/consents/{consentId}/withdraw", withdrawalRequest);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        PrintJson(result);
    }

    private async Task TestDataPrincipalRequestAsync()
    {
        var request = new
        {
            userId = Guid.NewGuid(),
            organizationId = _config.OrganizationId,
            requestType = "access",
            description = "Test data access request",
            metadata = new { source = "test-mode" }
        };

        var response = await _httpClient.PostAsJsonAsync("/api/privacy/requests", request);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        PrintJson(result);
    }

    private async Task TestGetRequestStatusAsync(Guid requestId)
    {
        var response = await _httpClient.GetAsync($"/api/privacy/requests/{requestId}");
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        PrintJson(result);
    }

    private async Task TestAuditEventAsync()
    {
        var auditEvent = new
        {
            organizationId = _config.OrganizationId,
            eventType = "test_event",
            category = "test",
            severity = "information",
            userId = Guid.NewGuid(),
            resourceType = "test",
            resourceId = "test-123",
            description = "Test audit event",
            metadata = new { source = "test-mode" },
            correlationId = Guid.NewGuid().ToString(),
            timestamp = DateTimeOffset.UtcNow
        };

        var response = await _httpClient.PostAsJsonAsync("/api/audit/events", auditEvent);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        PrintJson(result);
    }

    private async Task TestComplianceEvidenceAsync()
    {
        var response = await _httpClient.GetAsync($"/api/compliance/evidence?organizationId={_config.OrganizationId}&limit=5");
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        PrintJson(result);
    }

    private async Task TestExportReportAsync()
    {
        var reportRequest = new
        {
            organizationId = _config.OrganizationId,
            startDate = DateTimeOffset.UtcNow.AddDays(-30),
            endDate = DateTimeOffset.UtcNow,
            includeConsents = true,
            includeDataPrincipalRequests = true,
            includeAuditEvents = true,
            includePrivacyNotices = true,
            format = "json"
        };

        var response = await _httpClient.PostAsJsonAsync("/api/compliance/evidence/export", reportRequest);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        PrintJson(result);
    }

    private async Task RunFullTestAsync()
    {
        Console.WriteLine("\n=== Running Full Test Suite ===\n");
        
        await TestHealthAsync();
        await TestTokenAsync();
        await TestPrivacyNoticeAsync();
        await TestConsentPurposesAsync();
        await TestCreateConsentAsync();
        // Note: consent-get/withdraw need IDs from previous steps
        await TestDataPrincipalRequestAsync();
        await TestAuditEventAsync();
        await TestComplianceEvidenceAsync();
        await TestExportReportAsync();
        
        Console.WriteLine("\n=== Full Test Suite Complete ===");
    }

    private void PrintJson(JsonElement element)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        Console.WriteLine(JsonSerializer.Serialize(element, options));
    }
}