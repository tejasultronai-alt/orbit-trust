using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Orbit.Trust.Domain;
using Orbit.Trust.Infrastructure;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service implementation for SubprocessorRegistry operations.
/// </summary>
public class SubprocessorRegistryService : BaseService<SubprocessorRegistry, Guid>, ISubprocessorRegistryService
{
    public SubprocessorRegistryService(OrbitTrustDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<SubprocessorRegistry>> GetByDpaAsync(Guid dpaId)
    {
        return await _dbSet
            .Where(sr => sr.DataProcessingAgreementId == dpaId)
            .OrderBy(sr => sr.Name)
            .ToListAsync();
    }

    public async Task<SubprocessorRegistry?> GetByNameAsync(Guid dpaId, string name)
    {
        return await _dbSet
            .FirstOrDefaultAsync(sr => sr.DataProcessingAgreementId == dpaId && sr.Name == name);
    }

    public async Task<SubprocessorRegistry> RegisterSubprocessorAsync(SubprocessorRegistry subprocessor)
    {
        subprocessor.Id = Guid.NewGuid();
        subprocessor.Status = "ACTIVE";
        subprocessor.EngagedDate = DateTime.UtcNow;
        subprocessor.CreatedAt = DateTime.UtcNow;
        subprocessor.UpdatedAt = DateTime.UtcNow;

        _dbSet.Add(subprocessor);
        await _context.SaveChangesAsync();
        return subprocessor;
    }

    public async Task<SubprocessorRegistry> UpdateStatusAsync(Guid id, string status)
    {
        var subprocessor = await GetByIdAsync(id);
        if (subprocessor == null)
        {
            throw new InvalidOperationException($"Subprocessor with ID {id} not found.");
        }

        subprocessor.Status = status;
        subprocessor.UpdatedAt = DateTime.UtcNow;

        if (status == "TERMINATED")
        {
            subprocessor.ExpiryDate = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return subprocessor;
    }

    public async Task<SubprocessorRegistry> MarkDpaSignedAsync(Guid id, DateTime signedDate)
    {
        var subprocessor = await GetByIdAsync(id);
        if (subprocessor == null)
        {
            throw new InvalidOperationException($"Subprocessor with ID {id} not found.");
        }

        subprocessor.DpaSigned = true;
        subprocessor.DpaSignedDate = signedDate;
        subprocessor.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return subprocessor;
    }

    public async Task<SubprocessorRegistry> NotifyDataPrincipalsAsync(Guid id)
    {
        var subprocessor = await GetByIdAsync(id);
        if (subprocessor == null)
        {
            throw new InvalidOperationException($"Subprocessor with ID {id} not found.");
        }

        subprocessor.DataPrincipalNotified = true;
        subprocessor.NotificationDate = DateTime.UtcNow;
        subprocessor.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return subprocessor;
    }

    public override async Task<SubprocessorRegistry> CreateAsync(SubprocessorRegistry entity)
    {
        return await RegisterSubprocessorAsync(entity);
    }

    public override async Task<SubprocessorRegistry?> UpdateAsync(Guid id, SubprocessorRegistry entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        return await base.UpdateAsync(id, entity);
    }
}