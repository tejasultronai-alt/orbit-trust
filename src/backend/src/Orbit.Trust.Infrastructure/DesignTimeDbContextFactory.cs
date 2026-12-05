using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Orbit.Trust.Infrastructure;

/// <summary>
/// Design-time DbContext factory for EF Core migrations.
/// Reads connection string from appsettings.json or environment variables.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<OrbitTrustDbContext>
{
    public OrbitTrustDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=orbit_trust;Username=postgres;Password=postgres";

        var optionsBuilder = new DbContextOptionsBuilder<OrbitTrustDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        return new OrbitTrustDbContext(optionsBuilder.Options);
    }
}