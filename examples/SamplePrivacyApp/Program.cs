using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Orbit.Trust.Sdk;
using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace SamplePrivacyApp;

/// <summary>
/// SamplePrivacyApp - A complete independent developer demonstration of ORBIT TRUST.
/// 
/// This application demonstrates all core ORBIT TRUST features:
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
public class Program
{
    public static async Task<int> Main(string[] args)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║           SamplePrivacyApp - ORBIT TRUST Demo                  ║");
        Console.WriteLine("║         Independent Developer Demonstration                    ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝");
        Console.WriteLine();

        // Check for test mode
        if (args.Length > 0 && args[0].Equals("test", StringComparison.OrdinalIgnoreCase))
        {
            return await RunTestModeAsync(args[1..]);
        }

        // Build host
        var host = CreateHostBuilder(args).Build();

        var logger = host.Services.GetRequiredService<ILogger<Program>>();
        var config = host.Services.GetRequiredService<IConfiguration>();

        // Get configuration
        var orbitConfig = config.GetSection("OrbitTrust").Get<OrbitTrustConfig>() 
            ?? throw new InvalidOperationException("OrbitTrust configuration is missing");

        logger.LogInformation("Starting SamplePrivacyApp with configuration:");
        logger.LogInformation("  API Base URL: {ApiBaseUrl}", orbitConfig.ApiBaseUrl);
        logger.LogInformation("  Client ID: {ClientId}", orbitConfig.ClientId);
        logger.LogInformation("  Product Code: {ProductCode}", orbitConfig.ProductCode);

        try
        {
            // Create HTTP client for ORBIT TRUST API
            var httpClient = CreateHttpClient(orbitConfig);
            
            // Initialize SDK
            var sdk = new OrbitTrustSdk(httpClient);
            
            // Run demonstration
            var demo = new SamplePrivacyAppDemo(sdk, logger, orbitConfig);
            await demo.RunAsync();

            logger.LogInformation("SamplePrivacyApp completed successfully!");
            return 0;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "SamplePrivacyApp failed with exception");
            return 1;
        }
    }

    private static async Task<int> RunTestModeAsync(string[] testArgs)
    {
        // Build minimal host for test mode
        var host = Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration((context, config) =>
            {
                config.SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development"}.json", optional: true, reloadOnChange: true)
                    .AddEnvironmentVariables()
                    .AddCommandLine(testArgs);
            })
            .ConfigureServices((context, services) =>
            {
                services.AddLogging(builder =>
                {
                    builder.AddConsole();
                    builder.SetMinimumLevel(LogLevel.Information);
                });
            })
            .Build();

        var logger = host.Services.GetRequiredService<ILogger<Program>>();
        var config = host.Services.GetRequiredService<IConfiguration>();

        var orbitConfig = config.GetSection("OrbitTrust").Get<OrbitTrustConfig>() 
            ?? throw new InvalidOperationException("OrbitTrust configuration is missing");

        // Override with environment variables if present
        orbitConfig.ApiBaseUrl = Environment.GetEnvironmentVariable("ORBIT_API_URL") ?? orbitConfig.ApiBaseUrl;
        orbitConfig.ClientId = Environment.GetEnvironmentVariable("ORBIT_CLIENT_ID") ?? orbitConfig.ClientId;
        orbitConfig.ClientSecret = Environment.GetEnvironmentVariable("ORBIT_CLIENT_SECRET") ?? orbitConfig.ClientSecret;
        if (Guid.TryParse(Environment.GetEnvironmentVariable("ORBIT_ORG_ID"), out var orgId))
            orbitConfig.OrganizationId = orgId;

        var httpClient = CreateHttpClient(orbitConfig);
        var testMode = new TestMode(httpClient, logger, orbitConfig);

        try
        {
            await testMode.RunAsync(testArgs);
            return 0;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Test mode failed");
            return 1;
        }
    }

    static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration((context, config) =>
            {
                config.SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development"}.json", optional: true, reloadOnChange: true)
                    .AddEnvironmentVariables()
                    .AddCommandLine(args);
            })
            .ConfigureServices((context, services) =>
            {
                services.AddLogging(builder =>
                {
                    builder.AddConsole();
                    builder.AddDebug();
                    builder.SetMinimumLevel(LogLevel.Debug);
                });
            });

    static HttpClient CreateHttpClient(OrbitTrustConfig config)
    {
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true // For dev only
        };

        var client = new HttpClient(handler)
        {
            BaseAddress = new Uri(config.ApiBaseUrl),
            Timeout = TimeSpan.FromSeconds(30)
        };

        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        client.DefaultRequestHeaders.Add("X-Correlation-Id", Guid.NewGuid().ToString());

        return client;
    }
}

/// <summary>
/// ORBIT TRUST configuration
/// </summary>
public class OrbitTrustConfig
{
    public string ApiBaseUrl { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public Guid OrganizationId { get; set; } = Guid.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public Guid TenantId { get; set; } = Guid.Empty;
}