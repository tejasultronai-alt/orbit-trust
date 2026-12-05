using Orbit.Trust.Sdk;
using Orbit.Trust.Sdk.Models;

/// <summary>
/// ORBIT INSTA integration adapter.
/// Provides server-side OAuth 2.0 client credentials flow and
/// consent/privacy request operations integrated with ORBIT TRUST.
/// </summary>
public class IntegrationAdapter
{
    private readonly OrbitTrustApiClient _apiClient;
    private readonly SdkConsentClient _consentClient;
    private readonly IConfiguration _configuration;
    private OrbitTokenResponse? _cachedToken;
    private DateTime _tokenExpiry = DateTime.MinValue;

    /// <summary>
    /// Initializes a new instance of the <see cref="IntegrationAdapter"/> class.
    /// </summary>
    /// <param name="httpClient">Configured HttpClient with base address pointing to ORBIT TRUST API.</param>
    /// <param name="configuration">Configuration for ORBIT TRUST connection settings.</param>
    public IntegrationAdapter(System.Net.Http.HttpClient httpClient, IConfiguration configuration)
    {
        _configuration = configuration;
        var baseAddress = new Uri(_configuration["OrbitTrust:ApiBaseUrl"] ?? "http://localhost:8080");
        _apiClient = new OrbitTrustApiClient(httpClient) { BaseAddress = baseAddress };
        _consentClient = new SdkConsentClient(_apiClient);
    }

    /// <summary>
    /// Gets or sets the cached OAuth access token, refreshing if required.
    /// </summary>
    public async Task<OrbitTokenResponse> GetAccessTokenAsync()
    {
        // Check if we have a valid cached token
        if (_cachedToken != null && _cachedToken.ExpiresAt > DateTime.UtcNow.AddMinutes(5))
        {
            return _cachedToken;
        }

        // Obtain new token using client credentials grant
        var clientId = _configuration["OrbitTrust:ClientId"] ?? "orbit-insta-service";
        var clientSecret = _configuration["OrbitTrust:ClientSecret"];

        var form = new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = clientId,
        };

        if (!string.IsNullOrEmpty(clientSecret))
        {
            form["client_secret"] = clientSecret;
        }

        var response = await _apiClient.HttpClient.PostAsync(
            "/connect/token",
            new FormUrlEncodedContent(form));

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(
                $"Failed to obtain ORBIT TRUST access token: {response.StatusCode} - {errorBody}");
        }

        var tokenJson = await response.Content.ReadAsStringAsync();
        _cachedToken = OrbitTokenResponse.Deserialize(tokenJson);
        _tokenExpiry = _cachedToken.ExpiresAt ?? DateTime.UtcNow.AddHours(2);

        return _cachedToken;
    }

    /// <summary>
    /// Submits a consent record via the ORBIT TRUST API.
    /// </summary>
    public async Task<ConsentRecordResponse> SubmitConsentAsync(
        string userId,
        string productCode,
        string purpose,
        string consentText)
    {
        await GetAccessTokenAsync(); // Ensure we have a valid token

        var request = new CreateConsentRequest
        {
            UserId = userId,
            ProductCode = productCode,
            Purpose = purpose,
            ConsentText = consentText,
            ConsentGiven = true,
            ConsentVersion = _cachedToken?.ConsentNoticeVersion ?? "2026-12-04-v1"
        };

        return await _consentClient.CreateConsentAsync(request);
    }

    /// <summary>
    /// Retrieves consent records for a user and product.
    /// </summary>
    public async Task<ConsentRecordListResponse> GetConsentsAsync(
        string userId,
        string productCode)
    {
        await GetAccessTokenAsync(); // Ensure we have a valid token

        return await _consentClient.GetConsentsAsync(userId, productCode);
    }

    /// <summary>
    /// Withdraws a consent record.
    /// </summary>
    public async Task<WithdrawConsentResponse> WithdrawConsentAsync(
        string userId,
        string productCode,
        string consentId)
    {
        await GetAccessTokenAsync(); // Ensure we have a valid token

        return await _consentClient.WithdrawConsentAsync(userId, productCode, consentId);
    }

    /// <summary>
    /// Submits a privacy request via the ORBIT TRUST API.
    /// </summary>
    public async Task<PrivacyRequestSubmitResponse> SubmitPrivacyRequestAsync(
        string userId,
        string productCode,
        string requestType,
        string details)
    {
        await GetAccessTokenAsync(); // Ensure we have a valid token

        var request = new CreatePrivacyRequest
        {
            UserId = userId,
            ProductCode = productCode,
            RequestType = requestType,
            RequestDetails = details,
            RequestedAt = DateTime.UtcNow,
            RequesterEmail = _configuration["OrbitTrust:RequesterEmail"] ?? "orbit-insta@example.com"
        };

        // Use the API client directly for privacy request submission
        var form = new Dictionary<string, string>
        {
            ["user_id"] = userId,
            ["product_code"] = productCode,
            ["request_type"] = requestType,
            ["request_details"] = details,
        };

        var apiResponse = await _apiClient.HttpClient.PostAsync(
            "/api/privacy-requests",
            new FormUrlEncodedContent(form));

        if (!apiResponse.IsSuccessStatusCode)
        {
            var errorBody = await apiResponse.Content.ReadAsStringAsync();
            throw new InvalidOperationException(
                $"Failed to submit privacy request: {apiResponse.StatusCode} - {errorBody}");
        }

        var responseJson = await apiResponse.Content.ReadAsStringAsync();
        return PrivacyRequestSubmitResponse.Deserialize(responseJson);
    }

    /// <summary>
    /// Retrieves the status of a privacy request.
    /// </summary>
    public async Task<PrivacyRequestStatusResponse> GetPrivacyRequestStatusAsync(
        string referenceCode)
    {
        await GetAccessTokenAsync(); // Ensure we have a valid token

        var form = new Dictionary<string, string>
        {
            ["reference_code"] = referenceCode,
        };

        var apiResponse = await _apiClient.HttpClient.PostAsync(
            "/api/privacy-requests/status",
            new FormUrlEncodedContent(form));

        if (!apiResponse.IsSuccessStatusCode)
        {
            var errorBody = await apiResponse.Content.ReadAsStringAsync();
            throw new InvalidOperationException(
                $"Failed to retrieve privacy request status: {apiResponse.StatusCode} - {errorBody}");
        }

        var responseJson = await apiResponse.Content.ReadAsStringAsync();
        return PrivacyRequestStatusResponse.Deserialize(responseJson);
    }

    /// <summary>
    /// Checks whether the ORBIT TRUST feature flag is enabled.
    /// When false, existing ORBIT INSTA behavior continues unchanged.
    /// When true, controlled test traffic can use the new service.
    /// </summary>
    public bool IsOrbitTrustEnabled()
    {
        return bool.Parse(
            _configuration["ORBIT_TRUST_ENABLED"] ?? "false");
    }

    /// <summary>
    /// Logs a correlation ID without sensitive payloads.
    /// </summary>
    public void LogCorrelationId(string correlationId)
    {
        // Log only the correlation ID - no PII or sensitive data
        // In production, this would be integrated with the application's
        // structured logging framework, redacting any sensitive fields.
    }
}