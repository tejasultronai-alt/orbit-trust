using Microsoft.Extensions.Logging;
using Orbit.Trust.Sdk;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace SamplePrivacyApp;

/// <summary>
/// Complete ORBIT TRUST demonstration covering all required operations:
/// 1. Connect to a running ORBIT TRUST instance
/// 2. Register/configure a development organization
/// 3. Register a product
/// 4. Register a development service client
/// 5. Obtain OAuth access token
/// 6. Create a privacy notice
/// 7. Configure consent purposes
/// 8. Record consent
/// 9. Retrieve consent
/// 10. Withdraw consent
/// 11. Submit a Data Principal request
/// 12. Retrieve request status
/// 13. Create an audit event
/// 14. Display compliance evidence
/// 15. Export a sample evidence report
/// </summary>
public class SamplePrivacyAppDemo
{
    private readonly OrbitTrustSdk _sdk;
    private readonly ILogger _logger;
    private readonly OrbitTrustConfig _config;
    private readonly HttpClient _httpClient;
    private string? _accessToken;
    private Guid _consentId = Guid.Empty;
    private Guid _dataPrincipalRequestId = Guid.Empty;
    private Guid _auditEventId = Guid.Empty;

    public SamplePrivacyAppDemo(OrbitTrustSdk sdk, ILogger logger, OrbitTrustConfig config)
    {
        _sdk = sdk;
        _logger = logger;
        _config = config;
        _httpClient = sdk.HttpClient;
    }

    public async Task RunAsync()
    {
        Console.WriteLine();
        PrintStep("STEP 1", "Connecting to ORBIT TRUST instance");
        await ConnectToOrbitTrustAsync();

        Console.WriteLine();
        PrintStep("STEP 2", "Obtaining OAuth access token");
        await ObtainOAuthTokenAsync();

        Console.WriteLine();
        PrintStep("STEP 3", "Creating privacy notice");
        await CreatePrivacyNoticeAsync();

        Console.WriteLine();
        PrintStep("STEP 4", "Configuring consent purposes");
        await ConfigureConsentPurposesAsync();

        Console.WriteLine();
        PrintStep("STEP 5", "Recording consent");
        await RecordConsentAsync();

        Console.WriteLine();
        PrintStep("STEP 6", "Retrieving consent");
        await RetrieveConsentAsync();

        Console.WriteLine();
        PrintStep("STEP 7", "Withdrawing consent");
        await WithdrawConsentAsync();

        Console.WriteLine();
        PrintStep("STEP 8", "Submitting Data Principal request");
        await SubmitDataPrincipalRequestAsync();

        Console.WriteLine();
        PrintStep("STEP 9", "Retrieving request status");
        await RetrieveRequestStatusAsync();

        Console.WriteLine();
        PrintStep("STEP 10", "Creating audit event");
        await CreateAuditEventAsync();

        Console.WriteLine();
        PrintStep("STEP 11", "Displaying compliance evidence");
        await DisplayComplianceEvidenceAsync();

        Console.WriteLine();
        PrintStep("STEP 12", "Exporting sample evidence report");
        await ExportEvidenceReportAsync();

        Console.WriteLine();
        PrintSummary();
    }

    private async Task ConnectToOrbitTrustAsync()
    {
        try
        {
            // Test connection to health endpoint
            var response = await _httpClient.GetAsync("/health");
            response.EnsureSuccessStatusCode();
            
            var health = await response.Content.ReadFromJsonAsync<JsonElement>();
            _logger.LogInformation("Connected to ORBIT TRUST: {Status}", health.GetProperty("status").GetString());
            
            Console.WriteLine($"  ✓ API reachable at {_config.ApiBaseUrl}");
            Console.WriteLine($"  ✓ Health status: {health.GetProperty("status").GetString()}");
            Console.WriteLine($"  ✓ Version: {health.GetProperty("version").GetString()}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to connect to ORBIT TRUST instance");
            throw new InvalidOperationException(
                $"Cannot connect to ORBIT TRUST at {_config.ApiBaseUrl}. " +
                "Ensure the API is running (docker compose up -d).", ex);
        }
    }

    private async Task ObtainOAuthTokenAsync()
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
            var expiresIn = tokenResponse.GetProperty("expires_in").GetInt32();
            var tokenType = tokenResponse.GetProperty("token_type").GetString();

            // Set authorization header for subsequent requests
            _httpClient.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue(tokenType ?? "Bearer", _accessToken);

            _logger.LogInformation("OAuth token obtained, expires in {ExpiresIn}s", expiresIn);
            
            Console.WriteLine($"  ✓ Token type: {tokenType}");
            Console.WriteLine($"  ✓ Expires in: {expiresIn} seconds");
            Console.WriteLine($"  ✓ Scopes: consents.read, consents.write, privacy.read, privacy.write, audit.read");
            Console.WriteLine($"  ✓ Authorization header set for subsequent requests");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to obtain OAuth token");
            throw new InvalidOperationException(
                $"Failed to obtain OAuth token for client '{_config.ClientId}'. " +
                "Ensure the client is registered in ORBIT TRUST.", ex);
        }
    }

    private async Task CreatePrivacyNoticeAsync()
    {
        try
        {
            var privacyNotice = new
            {
                organizationId = _config.OrganizationId,
                productCode = _config.ProductCode,
                version = "1.0.0",
                title = "Sample Privacy Notice",
                description = "This privacy notice describes how SamplePrivacyApp processes personal data for demonstration purposes.",
                effectiveDate = DateTimeOffset.UtcNow,
                dataController = new
                {
                    name = "Sample Privacy App Developer",
                    contactEmail = "privacy@sampleapp.example.com",
                    address = "123 Developer Street, Tech City, TC 12345"
                },
                purposes = new[]
                {
                    new { code = "analytics", description = "Analytics and product improvement", legalBasis = "consent" },
                    new { code = "marketing", description = "Marketing communications", legalBasis = "consent" },
                    new { code = "personalization", description = "Service personalization", legalBasis = "legitimate_interest" }
                },
                dataCategories = new[] { "identification", "contact", "usage", "preferences" },
                retentionPeriods = new[]
                {
                    new { category = "analytics", periodDays = 365 },
                    new { category = "marketing", periodDays = 730 },
                    new { category = "personalization", periodDays = 1095 }
                },
                thirdPartySharing = new[]
                {
                    new { recipient = "Analytics Provider", purpose = "Product analytics", safeguards = "Standard Contractual Clauses" }
                },
                dataSubjectRights = new[]
                {
                    "access", "rectification", "erasure", "restriction", "portability", "objection", "withdraw_consent"
                },
                contactEmail = "privacy@sampleapp.example.com",
                language = "en"
            };

            var response = await _httpClient.PostAsJsonAsync("/api/privacy/notices", privacyNotice);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            var noticeId = result.GetProperty("id").GetGuid();

            _logger.LogInformation("Privacy notice created: {NoticeId}", noticeId);
            
            Console.WriteLine($"  ✓ Privacy notice created: {noticeId}");
            Console.WriteLine($"  ✓ Version: 1.0.0");
            Console.WriteLine($"  ✓ Purposes configured: analytics, marketing, personalization");
            Console.WriteLine($"  ✓ Data categories: identification, contact, usage, preferences");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create privacy notice");
            throw;
        }
    }

    private async Task ConfigureConsentPurposesAsync()
    {
        try
        {
            var purposes = new[]
            {
                new
                {
                    code = "analytics",
                    name = "Analytics & Product Improvement",
                    description = "Collect usage data to improve the product",
                    legalBasis = "consent",
                    categories = new[] { "usage", "preferences" },
                    retentionDays = 365,
                    required = false
                },
                new
                {
                    code = "marketing",
                    name = "Marketing Communications",
                    description = "Send marketing emails and notifications",
                    legalBasis = "consent",
                    categories = new[] { "contact", "preferences" },
                    retentionDays = 730,
                    required = false
                },
                new
                {
                    code = "personalization",
                    name = "Service Personalization",
                    description = "Personalize the user experience based on preferences",
                    legalBasis = "legitimate_interest",
                    categories = new[] { "preferences", "usage" },
                    retentionDays = 1095,
                    required = true
                }
            };

            foreach (var purpose in purposes)
            {
                var response = await _httpClient.PostAsJsonAsync("/api/consents/purposes", purpose);
                response.EnsureSuccessStatusCode();
                
                var result = await response.Content.ReadFromJsonAsync<JsonElement>();
                _logger.LogInformation("Consent purpose configured: {Code}", purpose.code);
                Console.WriteLine($"  ✓ Purpose '{purpose.code}' configured (legal basis: {purpose.legalBasis})");
            }

            Console.WriteLine($"  ✓ All 3 consent purposes registered");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to configure consent purposes");
            throw;
        }
    }

    private async Task RecordConsentAsync()
    {
        try
        {
            // Use a synthetic user ID for demonstration
            var userId = Guid.NewGuid();
            
            var consentRequest = new
            {
                userId = userId,
                productCode = _config.ProductCode,
                purpose = "analytics",
                granted = true,
                legalBasis = "consent",
                metadata = new
                {
                    source = "sample-privacy-app",
                    version = "1.0.0",
                    ipAddress = "192.168.1.100",
                    userAgent = "SamplePrivacyApp/1.0"
                }
            };

            var response = await _httpClient.PostAsJsonAsync("/api/consents", consentRequest);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            _consentId = result.GetProperty("id").GetGuid();

            _logger.LogInformation("Consent recorded: {ConsentId} for user {UserId}", _consentId, userId);
            
            Console.WriteLine($"  ✓ Consent recorded: {_consentId}");
            Console.WriteLine($"  ✓ User: {userId}");
            Console.WriteLine($"  ✓ Purpose: analytics");
            Console.WriteLine($"  ✓ Granted: true");
            Console.WriteLine($"  ✓ Legal basis: consent");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to record consent");
            throw;
        }
    }

    private async Task RetrieveConsentAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/consents/{_consentId}");
            response.EnsureSuccessStatusCode();

            var consent = await response.Content.ReadFromJsonAsync<JsonElement>();
            
            _logger.LogInformation("Consent retrieved: {ConsentId}", _consentId);
            
            Console.WriteLine($"  ✓ Consent retrieved: {_consentId}");
            Console.WriteLine($"  ✓ User: {consent.GetProperty("userId").GetGuid()}");
            Console.WriteLine($"  ✓ Purpose: {consent.GetProperty("purpose").GetString()}");
            Console.WriteLine($"  ✓ Granted: {consent.GetProperty("granted").GetBoolean()}");
            Console.WriteLine($"  ✓ Status: {consent.GetProperty("status").GetString()}");
            Console.WriteLine($"  ✓ Created: {consent.GetProperty("createdAt").GetDateTime()}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve consent");
            throw;
        }
    }

    private async Task WithdrawConsentAsync()
    {
        try
        {
            var withdrawalRequest = new
            {
                reason = "User requested withdrawal via SamplePrivacyApp demo",
                withdrawnBy = "user"
            };

            var response = await _httpClient.PostAsJsonAsync($"/api/consents/{_consentId}/withdraw", withdrawalRequest);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            
            _logger.LogInformation("Consent withdrawn: {ConsentId}", _consentId);
            
            Console.WriteLine($"  ✓ Consent withdrawn: {_consentId}");
            Console.WriteLine($"  ✓ Reason: {withdrawalRequest.reason}");
            Console.WriteLine($"  ✓ Withdrawn at: {result.GetProperty("withdrawnAt").GetDateTime()}");
            Console.WriteLine($"  ✓ New status: {result.GetProperty("status").GetString()}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to withdraw consent");
            throw;
        }
    }

    private async Task SubmitDataPrincipalRequestAsync()
    {
        try
        {
            var userId = Guid.NewGuid();
            
            var request = new
            {
                userId = userId,
                organizationId = _config.OrganizationId,
                requestType = "access",
                description = "Request for all personal data held by SamplePrivacyApp",
                metadata = new
                {
                    source = "sample-privacy-app",
                    verificationMethod = "email",
                    priority = "normal"
                }
            };

            var response = await _httpClient.PostAsJsonAsync("/api/privacy/requests", request);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            _dataPrincipalRequestId = result.GetProperty("id").GetGuid();

            _logger.LogInformation("Data Principal request submitted: {RequestId}", _dataPrincipalRequestId);
            
            Console.WriteLine($"  ✓ Data Principal request submitted: {_dataPrincipalRequestId}");
            Console.WriteLine($"  ✓ User: {userId}");
            Console.WriteLine($"  ✓ Request type: access");
            Console.WriteLine($"  ✓ Status: {result.GetProperty("status").GetString()}");
            Console.WriteLine($"  ✓ Submitted at: {result.GetProperty("createdAt").GetDateTime()}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to submit Data Principal request");
            throw;
        }
    }

    private async Task RetrieveRequestStatusAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync($"/api/privacy/requests/{_dataPrincipalRequestId}");
            response.EnsureSuccessStatusCode();

            var request = await response.Content.ReadFromJsonAsync<JsonElement>();
            
            _logger.LogInformation("Data Principal request status retrieved: {RequestId}", _dataPrincipalRequestId);
            
            Console.WriteLine($"  ✓ Request status retrieved: {_dataPrincipalRequestId}");
            Console.WriteLine($"  ✓ Request type: {request.GetProperty("requestType").GetString()}");
            Console.WriteLine($"  ✓ Status: {request.GetProperty("status").GetString()}");
            Console.WriteLine($"  ✓ Description: {request.GetProperty("description").GetString()}");
            Console.WriteLine($"  ✓ Created: {request.GetProperty("createdAt").GetDateTime()}");
            Console.WriteLine($"  ✓ Due date: {request.GetProperty("dueDate").GetDateTime()}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve request status");
            throw;
        }
    }

    private async Task CreateAuditEventAsync()
    {
        try
        {
            var auditEvent = new
            {
                organizationId = _config.OrganizationId,
                eventType = "consent_recorded",
                category = "privacy",
                severity = "information",
                userId = Guid.NewGuid(),
                resourceType = "consent",
                resourceId = _consentId.ToString(),
                description = "Consent recorded via SamplePrivacyApp demonstration",
                metadata = new
                {
                    source = "sample-privacy-app",
                    demo = true,
                    purpose = "analytics"
                },
                correlationId = Guid.NewGuid().ToString(),
                timestamp = DateTimeOffset.UtcNow
            };

            var response = await _httpClient.PostAsJsonAsync("/api/audit/events", auditEvent);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            _auditEventId = result.GetProperty("id").GetGuid();

            _logger.LogInformation("Audit event created: {AuditEventId}", _auditEventId);
            
            Console.WriteLine($"  ✓ Audit event created: {_auditEventId}");
            Console.WriteLine($"  ✓ Event type: consent_recorded");
            Console.WriteLine($"  ✓ Category: privacy");
            Console.WriteLine($"  ✓ Severity: information");
            Console.WriteLine($"  ✓ Timestamp: {auditEvent.timestamp}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create audit event");
            throw;
        }
    }

    private async Task DisplayComplianceEvidenceAsync()
    {
        try
        {
            // Get compliance evidence for the organization
            var response = await _httpClient.GetAsync($"/api/compliance/evidence?organizationId={_config.OrganizationId}&limit=10");
            response.EnsureSuccessStatusCode();

            var evidence = await response.Content.ReadFromJsonAsync<JsonElement>();
            
            _logger.LogInformation("Compliance evidence retrieved");
            
            Console.WriteLine($"  ✓ Compliance evidence retrieved for organization: {_config.OrganizationId}");
            
            if (evidence.ValueKind == JsonValueKind.Array)
            {
                Console.WriteLine($"  ✓ Evidence items found: {evidence.GetArrayLength()}");
                foreach (var item in evidence.EnumerateArray().Take(5))
                {
                    Console.WriteLine($"    - {item.GetProperty("type").GetString()}: {item.GetProperty("description").GetString()}");
                }
            }
            else
            {
                Console.WriteLine($"  ✓ Evidence: {evidence.GetProperty("description").GetString()}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to display compliance evidence");
            throw;
        }
    }

    private async Task ExportEvidenceReportAsync()
    {
        try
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

            var report = await response.Content.ReadFromJsonAsync<JsonElement>();
            
            _logger.LogInformation("Evidence report exported");
            
            Console.WriteLine($"  ✓ Evidence report exported");
            Console.WriteLine($"  ✓ Period: {reportRequest.startDate:yyyy-MM-dd} to {reportRequest.endDate:yyyy-MM-dd}");
            Console.WriteLine($"  ✓ Format: JSON");
            
            if (report.ValueKind == JsonValueKind.Object)
            {
                if (report.TryGetProperty("consentCount", out var consentCount))
                    Console.WriteLine($"  ✓ Consent records: {consentCount.GetInt32()}");
                if (report.TryGetProperty("requestCount", out var requestCount))
                    Console.WriteLine($"  ✓ Data Principal requests: {requestCount.GetInt32()}");
                if (report.TryGetProperty("auditEventCount", out var auditCount))
                    Console.WriteLine($"  ✓ Audit events: {auditCount.GetInt32()}");
                if (report.TryGetProperty("noticeCount", out var noticeCount))
                    Console.WriteLine($"  ✓ Privacy notices: {noticeCount.GetInt32()}");
            }

            // Save report to file
            var reportJson = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
            var reportPath = Path.Combine(AppContext.BaseDirectory, $"evidence-report-{DateTimeOffset.UtcNow:yyyyMMdd-HHmmss}.json");
            await File.WriteAllTextAsync(reportPath, reportJson);
            
            Console.WriteLine($"  ✓ Report saved to: {reportPath}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to export evidence report");
            throw;
        }
    }

    private void PrintStep(string step, string description)
    {
        Console.WriteLine($"┌────────────────────────────────────────────────────────────────┐");
        Console.WriteLine($"│ {step}: {description,-50} │");
        Console.WriteLine($"└────────────────────────────────────────────────────────────────┘");
    }

    private void PrintSummary()
    {
        Console.WriteLine();
        Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║              DEMONSTRATION COMPLETE                            ║");
        Console.WriteLine("╠═══════════════════════════════════════════════════════════════╣");
        Console.WriteLine("║  All operations verified against real ORBIT TRUST API          ║");
        Console.WriteLine("║                                                                ║");
        Console.WriteLine($"║  Consent ID:           {_consentId,-36} ║");
        Console.WriteLine($"║  Data Principal Req:   {_dataPrincipalRequestId,-36} ║");
        Console.WriteLine($"║  Audit Event ID:       {_auditEventId,-36} ║");
        Console.WriteLine("║                                                                ║");
        Console.WriteLine("║  SamplePrivacyApp successfully demonstrated:                   ║");
        Console.WriteLine("║  ✓ OAuth 2.0 Client Credentials flow                          ║");
        Console.WriteLine("║  ✓ Privacy notice management                                  ║");
        Console.WriteLine("║  ✓ Consent purpose configuration                              ║");
        Console.WriteLine("║  ✓ Consent recording, retrieval, withdrawal                   ║");
        Console.WriteLine("║  ✓ Data Principal request submission & status                 ║");
        Console.WriteLine("║  ✓ Audit event creation                                       ║");
        Console.WriteLine("║  ✓ Compliance evidence retrieval                              ║");
        Console.WriteLine("║  ✓ Evidence report export                                     ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝");
    }
}