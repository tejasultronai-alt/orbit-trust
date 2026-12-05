using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Orbit.Trust.Domain;
using Orbit.Trust.Infrastructure;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service implementation for OperatorProfile operations.
/// </summary>
public class OperatorProfileService : BaseService<OperatorProfile, Guid>, IOperatorProfileService
{
    private static readonly Guid DefaultOperatorId = Guid.Parse("C8A8E4F1-B234-4A7D-9C1D-5F8E2A6B9C0D");

    public OperatorProfileService(OrbitTrustDbContext context) : base(context)
    {
    }

    public async Task<OperatorProfile?> GetDefaultAsync()
    {
        return await _dbSet
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(op => op.Id == DefaultOperatorId);
    }

    public async Task<OperatorProfile> CreateOrUpdateDefaultAsync(OperatorProfile profile)
    {
        profile.Id = DefaultOperatorId;
        profile.CreatedAt = DateTime.UtcNow;
        profile.UpdatedAt = DateTime.UtcNow;

        var existing = await GetDefaultAsync();
        if (existing != null)
        {
            _context.Entry(existing).CurrentValues.SetValues(profile);
            await _context.SaveChangesAsync();
            return existing;
        }

        _dbSet.Add(profile);
        await _context.SaveChangesAsync();
        return profile;
    }
}