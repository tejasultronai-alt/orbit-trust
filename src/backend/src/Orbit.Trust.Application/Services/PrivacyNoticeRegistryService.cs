using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Orbit.Trust.Domain;
using Orbit.Trust.Infrastructure;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service implementation for PrivacyNoticeRegistry operations.
/// </summary>
public class PrivacyNoticeRegistryService : BaseService<PrivacyNoticeRegistry, Guid>, IPrivacyNoticeRegistryService
{
    public PrivacyNoticeRegistryService(OrbitTrustDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<PrivacyNoticeRegistry>> GetByProductAsync(Guid productId)
    {
        return await _dbSet
            .Where(pn => pn.ProductId == productId)
            .OrderByDescending(pn => pn.EffectiveDate)
            .ToListAsync();
    }

    public async Task<PrivacyNoticeRegistry?> GetActiveVersionAsync(Guid productId, string language = "en")
    {
        return await _dbSet
            .Where(pn => pn.ProductId == productId && pn.Language == language && pn.IsActive)
            .OrderByDescending(pn => pn.EffectiveDate)
            .FirstOrDefaultAsync();
    }

    public async Task<PrivacyNoticeRegistry?> GetByVersionAsync(Guid productId, string version, string language = "en")
    {
        return await _dbSet
            .FirstOrDefaultAsync(pn => pn.ProductId == productId && pn.Version == version && pn.Language == language);
    }

    public async Task<IEnumerable<PrivacyNoticeRegistry>> GetPublishedAsync(Guid productId)
    {
        return await _dbSet
            .Where(pn => pn.ProductId == productId && pn.IsPublished)
            .OrderByDescending(pn => pn.PublishedAt)
            .ToListAsync();
    }

    public async Task<PrivacyNoticeRegistry> PublishAsync(Guid id)
    {
        var notice = await GetByIdAsync(id);
        if (notice == null)
        {
            throw new InvalidOperationException($"Privacy notice with ID {id} not found.");
        }

        // Deactivate other versions for same product/language
        var otherVersions = await _dbSet
            .Where(pn => pn.ProductId == notice.ProductId && pn.Language == notice.Language && pn.Id != id && pn.IsActive)
            .ToListAsync();

        foreach (var other in otherVersions)
        {
            other.IsActive = false;
            other.ExpiryDate = DateTime.UtcNow;
            other.UpdatedAt = DateTime.UtcNow;
        }

        notice.IsActive = true;
        notice.IsPublished = true;
        notice.PublishedAt = DateTime.UtcNow;
        notice.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return notice;
    }

    public async Task<PrivacyNoticeRegistry> DeprecateAsync(Guid id)
    {
        var notice = await GetByIdAsync(id);
        if (notice == null)
        {
            throw new InvalidOperationException($"Privacy notice with ID {id} not found.");
        }

        notice.IsActive = false;
        notice.ExpiryDate = DateTime.UtcNow;
        notice.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return notice;
    }

    public override async Task<PrivacyNoticeRegistry> CreateAsync(PrivacyNoticeRegistry entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;
        return await base.CreateAsync(entity);
    }

    public override async Task<PrivacyNoticeRegistry?> UpdateAsync(Guid id, PrivacyNoticeRegistry entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        return await base.UpdateAsync(id, entity);
    }
}