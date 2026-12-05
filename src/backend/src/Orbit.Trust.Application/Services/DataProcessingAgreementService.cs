using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Orbit.Trust.Domain;
using Orbit.Trust.Infrastructure;

namespace Orbit.Trust.Application.Services;

/// <summary>
/// Service implementation for DataProcessingAgreement operations.
/// </summary>
public class DataProcessingAgreementService : BaseService<DataProcessingAgreement, Guid>, IDataProcessingAgreementService
{
    public DataProcessingAgreementService(OrbitTrustDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<DataProcessingAgreement>> GetByCustomerAsync(Guid customerId)
    {
        return await _dbSet
            .Where(dpa => dpa.CustomerId == customerId)
            .OrderByDescending(dpa => dpa.EffectiveDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<DataProcessingAgreement>> GetByProductAsync(Guid productId)
    {
        return await _dbSet
            .Where(dpa => dpa.ProductId == productId)
            .OrderByDescending(dpa => dpa.EffectiveDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<DataProcessingAgreement>> GetByStatusAsync(string status)
    {
        return await _dbSet
            .Where(dpa => dpa.Status == status)
            .OrderByDescending(dpa => dpa.EffectiveDate)
            .ToListAsync();
    }

    public async Task<DataProcessingAgreement?> GetByAgreementIdAsync(string agreementId)
    {
        return await _dbSet
            .FirstOrDefaultAsync(dpa => dpa.AgreementId == agreementId);
    }

    public async Task<DataProcessingAgreement> CreateAgreementAsync(DataProcessingAgreement agreement)
    {
        agreement.Id = Guid.NewGuid();
        agreement.AgreementId = GenerateAgreementId();
        agreement.Status = "ACTIVE";
        agreement.CreatedAt = DateTime.UtcNow;
        agreement.UpdatedAt = DateTime.UtcNow;

        _dbSet.Add(agreement);
        await _context.SaveChangesAsync();
        return agreement;
    }

    public async Task<DataProcessingAgreement> UpdateStatusAsync(Guid id, string status)
    {
        var agreement = await GetByIdAsync(id);
        if (agreement == null)
        {
            throw new InvalidOperationException($"DPA with ID {id} not found.");
        }

        agreement.Status = status;
        agreement.UpdatedAt = DateTime.UtcNow;

        if (status == "TERMINATED" || status == "EXPIRED")
        {
            agreement.ExpiryDate = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return agreement;
    }

    public async Task<DataProcessingAgreement> AddSubprocessorAsync(Guid dpaId, SubprocessorRegistry subprocessor)
    {
        var agreement = await GetByIdAsync(dpaId);
        if (agreement == null)
        {
            throw new InvalidOperationException($"DPA with ID {dpaId} not found.");
        }

        subprocessor.Id = Guid.NewGuid();
        subprocessor.DataProcessingAgreementId = dpaId;
        subprocessor.Status = "ACTIVE";
        subprocessor.EngagedDate = DateTime.UtcNow;
        subprocessor.CreatedAt = DateTime.UtcNow;
        subprocessor.UpdatedAt = DateTime.UtcNow;

        _context.SubprocessorRegistry.Add(subprocessor);
        await _context.SaveChangesAsync();

        return agreement;
    }

    public async Task<IEnumerable<SubprocessorRegistry>> GetSubprocessorsAsync(Guid dpaId)
    {
        return await _context.SubprocessorRegistry
            .Where(sr => sr.DataProcessingAgreementId == dpaId)
            .OrderBy(sr => sr.Name)
            .ToListAsync();
    }

    public override async Task<DataProcessingAgreement> CreateAsync(DataProcessingAgreement entity)
    {
        return await CreateAgreementAsync(entity);
    }

    public override async Task<DataProcessingAgreement?> UpdateAsync(Guid id, DataProcessingAgreement entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        return await base.UpdateAsync(id, entity);
    }

    private static string GenerateAgreementId()
    {
        return $"DPA-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
    }
}